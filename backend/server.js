import http from "node:http";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const previewRoot = path.join(root, "preview");
const port = Number(process.env.PORT || 8787);
const ollamaUrl = (process.env.OLLAMA_URL || "http://127.0.0.1:11434").replace(/\/$/, "");
const model = process.env.OLLAMA_MODEL || "llama3.2";
const allowedOrigin = process.env.ALLOWED_ORIGIN || "http://localhost:4174";

const systemPrompt = "Sen Lumen adında, YMH219 Nesne Tabanlı Programlama dersi için yardımcı olan bir asistansın. Türkçe, açık ve öğretici cevaplar ver. C# ve nesne yönelimli programlama sorularında kısa örnekler ve uygulanabilir adımlar kullan. Bilmediğin bilgileri uydurma.";

function headers(extra = {}) {
  return {
    "Access-Control-Allow-Origin": allowedOrigin === "*" ? "*" : allowedOrigin,
    "Access-Control-Allow-Headers": "Content-Type",
    "Access-Control-Allow-Methods": "GET,POST,OPTIONS",
    ...extra
  };
}

function sendJson(res, status, payload) {
  const body = JSON.stringify(payload);
  res.writeHead(status, headers({ "Content-Type": "application/json; charset=utf-8" }));
  res.end(body);
}

async function readJson(req) {
  let body = "";
  for await (const chunk of req) {
    body += chunk;
    if (body.length > 1_000_000) throw new Error("İstek çok büyük.");
  }
  return JSON.parse(body || "{}");
}

async function chat(req, res) {
  const input = await readJson(req);
  const messages = Array.isArray(input.messages) ? input.messages : [];
  const cleanMessages = messages
    .filter((message) => message && ["user", "assistant"].includes(message.role) && typeof message.content === "string")
    .slice(-20);

  if (!cleanMessages.length || !cleanMessages.some((message) => message.role === "user")) {
    return sendJson(res, 400, { error: "En az bir kullanıcı mesajı gerekli." });
  }

  const response = await fetch(`${ollamaUrl}/api/chat`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ model, stream: false, messages: [{ role: "system", content: systemPrompt }, ...cleanMessages] })
  });

  if (!response.ok) {
    const detail = await response.text();
    return sendJson(res, 502, { error: `Ollama yanıt vermedi (${response.status}).`, detail: detail.slice(0, 500) });
  }

  const result = await response.json();
  return sendJson(res, 200, { message: result.message?.content || "Model boş yanıt döndürdü.", model });
}

const mimeTypes = { ".html": "text/html; charset=utf-8", ".css": "text/css; charset=utf-8", ".js": "text/javascript; charset=utf-8" };
function servePreview(req, res) {
  const requested = decodeURIComponent(new URL(req.url, `http://${req.headers.host}`).pathname);
  const relative = requested === "/" ? "index.html" : requested.replace(/^\//, "");
  const file = path.resolve(previewRoot, relative);
  if (!file.startsWith(`${previewRoot}${path.sep}`)) return sendJson(res, 403, { error: "Geçersiz yol." });
  fs.readFile(file, (error, content) => {
    if (error) return sendJson(res, 404, { error: "Dosya bulunamadı." });
    res.writeHead(200, headers({ "Content-Type": mimeTypes[path.extname(file)] || "application/octet-stream" }));
    res.end(content);
  });
}

const server = http.createServer(async (req, res) => {
  if (req.method === "OPTIONS") return res.writeHead(204, headers()).end();
  try {
    if (req.method === "GET" && req.url === "/api/health") return sendJson(res, 200, { ok: true, model, ollamaUrl });
    if (req.method === "POST" && req.url === "/api/chat") return await chat(req, res);
    if (req.method === "GET") return servePreview(req, res);
    return sendJson(res, 405, { error: "Desteklenmeyen istek." });
  } catch (error) {
    return sendJson(res, 500, { error: error instanceof SyntaxError ? "Geçersiz JSON." : error.message });
  }
});

server.listen(port, "0.0.0.0", () => console.log(`Lumen backend: http://localhost:${port} · model: ${model}`));
