const answers = {
  "OOP kavramlarını özetle": "Kapsülleme, kalıtım, çok biçimlilik ve soyutlama nesne yönelimli tasarımın dört temel taşıdır. Kapsülleme veriyi ve davranışı aynı sınıfta korur; kalıtım ortak davranışı yeniden kullanır; çok biçimlilik aynı arayüzün farklı sınıflarca uygulanmasını sağlar; soyutlama ise gereksiz ayrıntıları gizler. Bu projede ChatServisi, Ollama iletişim ayrıntılarını arayüzden kapsüller.",
  "ChatServisi nasıl çalışır?": "ChatServisi konuşma geçmişini bir koleksiyonda tutar. Kullanıcı mesajı geldiğinde sistem talimatını ve son mesajları JSON gövdesine dönüştürüp Ollama'nın /api/chat endpoint'ine gönderir. Dönen yanıt tekrar geçmişe eklenir. Ağ hatası, timeout veya boş yanıt oluşursa kullanıcıya anlaşılır bir hata gösterilir.",
  "Bir proje fikri ver": "Ders notlarını analiz eden bir çalışma asistanı geliştirebilirsin. Kullanıcı PDF veya metin yükler; uygulama konuları özetler, kavramlar arası bağlantıları çıkarır, C# örnekleri üretir ve mini quiz hazırlar. İlk sürümde yalnızca metin girişi ve üç sabit komutla başlayıp daha sonra dosya yüklemeyi eklemek mantıklı olur."
};

const isLocal = ["localhost", "127.0.0.1"].includes(window.location.hostname);
const apiBase = (isLocal ? "" : (window.LUMEN_API_BASE || "")).replace(/\/$/, "");
const history = [];
const input = document.querySelector("#input");
const messages = document.querySelector("#messages");

function escapeHtml(value) {
  return value.replace(/[&<>\'"]/g, (character) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", "'": "&#39;", '"': "&quot;" })[character]);
}

function setConnection(online) {
  document.querySelector("#connection-title").textContent = online ? "Gerçek model" : "Demo modu";
  document.querySelector("#connection-subtitle").textContent = online ? "Gemini · gerçek yanıt" : "Tarayıcı önizlemesi";
  document.querySelector("#disclaimer").textContent = online ? "Gemini backend'i · Yanıtlar canlı olarak üretilir." : "Tarayıcı önizlemesi · Örnek yanıtlar yerel olarak çalışır.";
}

function renderMarkdown(value) {
  const safe = escapeHtml(value.replace(/\r/g, ""));
  const codeBlocks = [];
  const source = safe.replace(/```(?:[a-zA-Z0-9#+-]+)?\n?([\s\S]*?)```/g, (_, code) => {
    const token = `\u0000CODE${codeBlocks.length}\u0000`;
    codeBlocks.push(`<pre><code>${code.trim()}</code></pre>`);
    return token;
  });
  const inline = (text) => text.replace(/\*\*(.+?)\*\*/g, "<strong>$1</strong>").replace(/`([^`]+)`/g, "<code>$1</code>");
  const lines = source.split("\n");
  let html = "";
  let paragraph = [];
  const flushParagraph = () => {
    if (paragraph.length) {
      html += `<p>${paragraph.map(inline).join("<br>")}</p>`;
      paragraph = [];
    }
  };
  for (let index = 0; index < lines.length; index += 1) {
    const line = lines[index];
    if (!line.trim()) { flushParagraph(); continue; }
    if (/^\u0000CODE\d+\u0000$/.test(line)) { flushParagraph(); html += line; continue; }
    const heading = line.match(/^(#{1,6})\s+(.+)$/);
    if (heading) { flushParagraph(); const level = heading[1].length; html += `<h${level}>${inline(heading[2])}</h${level}>`; continue; }
    if (/^(---+|\*\*\*+|___+)$/.test(line.trim())) { flushParagraph(); html += "<hr>"; continue; }
    const list = line.match(/^([-*+] |\d+\. )(.+)$/);
    if (list) {
      flushParagraph();
      const ordered = /^\d+\./.test(list[1]);
      const items = [];
      while (index < lines.length) {
        const item = lines[index].match(ordered ? /^\d+\. (.+)$/ : /^[-*+] (.+)$/);
        if (!item) break;
        items.push(`<li>${inline(item[1])}</li>`);
        index += 1;
      }
      index -= 1;
      html += `<${ordered ? "ol" : "ul"}>${items.join("")}</${ordered ? "ol" : "ul"}>`;
      continue;
    }
    paragraph.push(line);
  }
  flushParagraph();
  codeBlocks.forEach((block, index) => { html = html.replace(`\u0000CODE${index}\u0000`, block); });
  return `<div class="markdown">${html}</div>`;
}

function add(text, who = "assistant") {
  const box = document.createElement("div");
  box.className = `bubble ${who}`;
  const safe = escapeHtml(text);
  box.innerHTML = who === "assistant"
    ? `<div class="avatar">L</div><div class="message-content"><div class="meta">Lumen <span>şimdi</span></div>${renderMarkdown(text)}</div>`
    : `<div>${safe}</div>`;
  messages.appendChild(box);
  box.scrollIntoView({ behavior: "smooth", block: "nearest" });
}

async function requestModel(text) {
  const response = await fetch(`${apiBase}/api/chat`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ messages: [...history, { role: "user", content: text }] })
  });
  if (!response.ok) throw new Error("Backend yanıt vermedi.");
  const result = await response.json();
  return result.message;
}

function addTyping() {
  const typing = document.createElement("div");
  typing.className = "bubble assistant typing";
  typing.innerHTML = `<div class="avatar">L</div><div class="message-content"><div class="meta">Lumen <span>yazıyor...</span></div><div>•••</div></div>`;
  messages.appendChild(typing);
  typing.scrollIntoView({ behavior: "smooth", block: "nearest" });
  return typing;
}

async function sendMessage() {
  const text = input.value.trim();
  if (!text) return;
  add(text, "user");
  input.value = "";
  const typing = addTyping();
  try {
    let answer;
    if (apiBase) {
      answer = await requestModel(text);
      setConnection(true);
    } else {
      await new Promise((resolve) => setTimeout(resolve, 450));
      answer = answers[text] || "Bu GitHub Pages demosu hazır örnek yanıtlarla çalışıyor. Gerçek Ollama bağlantısı için backend'i başlatıp http://localhost:8787 adresini açın.";
    }
    history.push({ role: "user", content: text }, { role: "assistant", content: answer });
    typing.remove();
    add(answer);
  } catch (error) {
    typing.remove();
    add(`Bağlantı kurulamadı: ${error.message} Backend'in ve Ollama'nın çalıştığından emin olun.`);
    setConnection(false);
  }
}

function useSuggestion(element) {
  input.value = element.textContent.replace("↗", "").trim();
  sendMessage();
}

function resetChat() {
  history.length = 0;
  messages.innerHTML = `<div class="welcome"><span class="welcome-mark">L</span><h1>Bugün ne üzerinde<br>çalışalım?</h1><p>YMH219 projen için sade, net ve faydalı cevaplar.</p></div><div class="bubble assistant"><div class="avatar">L</div><div class="message-content"><div class="meta">Lumen <span>şimdi</span></div><div>Yeni bir sohbet başlattık. Bugün ne öğrenmek istersin?</div></div></div><div class="suggestions"><button onclick="useSuggestion(this)">OOP kavramlarını özetle <span>↗</span></button><button onclick="useSuggestion(this)">ChatServisi nasıl çalışır? <span>↗</span></button><button onclick="useSuggestion(this)">Bir proje fikri ver <span>↗</span></button></div>`;
}

input.addEventListener("keydown", (event) => {
  if (event.key === "Enter" && !event.shiftKey) {
    event.preventDefault();
    sendMessage();
  }
});

window.sendMessage = sendMessage;
window.useSuggestion = useSuggestion;
window.resetChat = resetChat;

setConnection(Boolean(apiBase));
