import http from "node:http";
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const previewRoot = path.join(root, "preview");
const port = Number(process.env.PORT || 8787);
const provider = process.env.AI_PROVIDER || (process.env.GEMINI_API_KEY ? "gemini" : "ollama");
const geminiKey = process.env.GEMINI_API_KEY || "";
const geminiModel = process.env.GEMINI_MODEL || "gemini-3.5-flash-lite";
const ollamaUrl = (process.env.OLLAMA_URL || "http://127.0.0.1:11434").replace(/\/$/, "");
const ollamaModel = process.env.OLLAMA_MODEL || "llama3.2";
const allowedOrigin = process.env.ALLOWED_ORIGIN || "http://localhost:4174";

const systemPrompt = "Sen Lumen adında, YMH219 Nesne Tabanlı Programlama dersi için yardımcı olan bir asistansın. Türkçe, açık ve öğretici cevaplar ver. C# ve nesne yönelimli programlama sorularında kısa örnekler ve uygulanabilir adımlar kullan. Kullanıcının seviyesine göre önce kavramı açıkla, ardından gerekirse örnek kod ver. Cevapları okunabilir Markdown ile düzenle; başlık, madde listesi ve kod bloklarını gerektiğinde kullan. Bilmediğin bilgileri uydurma.";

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

function cleanMessages(input) {
  const messages = Array.isArray(input.messages) ? input.messages : [];
  return messages
    .filter((message) => message && ["user", "assistant"].includes(message.role) && typeof message.content === "string")
    .slice(-20);
}

async function askGemini(messages) {
  if (!geminiKey) throw new Error("GEMINI_API_KEY Render ortamında tanımlı değil.");
  const response = await fetch(`https://generativelanguage.googleapis.com/v1beta/models/${geminiModel}:generateContent?key=${encodeURIComponent(geminiKey)}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({
      systemInstruction: { parts: [{ text: systemPrompt }] },
      contents: messages.map((message) => ({ role: message.role === "assistant" ? "model" : "user", parts: [{ text: message.content }] })),
      generationConfig: { temperature: 0.55, maxOutputTokens: 1200 }
    })
  });
  if (!response.ok) {
    const detail = await response.text();
    throw new Error(`Gemini yanıt vermedi (${response.status}): ${detail.slice(0, 300)}`);
  }
  const result = await response.json();
  const answer = result.candidates?.[0]?.content?.parts?.map((part) => part.text || "").join("").trim();
  return answer || "Model boş yanıt döndürdü.";
}

async function askOllama(messages) {
  const response = await fetch(`${ollamaUrl}/api/chat`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ model: ollamaModel, stream: false, messages: [{ role: "system", content: systemPrompt }, ...messages] })
  });
  if (!response.ok) throw new Error(`Ollama yanıt vermedi (${response.status}).`);
  const result = await response.json();
  return result.message?.content || "Model boş yanıt döndürdü.";
}

async function chat(req, res) {
  const messages = cleanMessages(await readJson(req));
  if (!messages.length || !messages.some((message) => message.role === "user")) {
    return sendJson(res, 400, { error: "En az bir kullanıcı mesajı gerekli." });
  }
  const message = provider === "gemini" ? await askGemini(messages) : await askOllama(messages);
  return sendJson(res, 200, { message, provider, model: provider === "gemini" ? geminiModel : ollamaModel });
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
    if (req.method === "GET" && req.url === "/api/health") return sendJson(res, 200, { ok: true, provider, model: provider === "gemini" ? geminiModel : ollamaModel });
    if (req.method === "POST" && req.url === "/api/chat") return await chat(req, res);
    if (req.method === "GET") return servePreview(req, res);
    return sendJson(res, 405, { error: "Desteklenmeyen istek." });
  } catch (error) {
    return sendJson(res, error.message.includes("yanıt vermedi") ? 502 : 500, { error: error instanceof SyntaxError ? "Geçersiz JSON." : error.message });
  }
});

server.listen(port, "0.0.0.0", () => console.log(`Lumen backend: http://localhost:${port} · provider: ${provider}`));
