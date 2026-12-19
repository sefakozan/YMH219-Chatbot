using Ymh219Chatbot.Services;
using System.Text;

namespace Ymh219Chatbot.UI;

public sealed class MainForm : Form
{
    private readonly ChatServisi _chatServisi = new();
    private readonly FlowLayoutPanel _messages = new();
    private readonly TextBox _input = new();
    private readonly Button _send = new();
    private readonly Label _status = new();
    private static readonly Color Background = Color.FromArgb(251, 251, 249);
    private static readonly Color Panel = Color.FromArgb(242, 241, 237);
    private static readonly Color Card = Color.White;
    private static readonly Color Accent = Color.FromArgb(36, 36, 33);

    public MainForm()
    {
        AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96F, 96F);
        Text = "Lumen • YMH219 Chatbot"; MinimumSize = new Size(940, 640); Size = new Size(1180, 760);
        BackColor = Background; ForeColor = Color.FromArgb(36, 36, 33); Font = new Font("Segoe UI", 10); BuildLayout();
        SeedChat();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Background };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270)); root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); Controls.Add(root);
        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = Panel, Padding = new Padding(18, 22, 18, 18) }; root.Controls.Add(sidebar, 0, 0);
        var brand = new Panel { Dock = DockStyle.Top, Height = 36 };
        brand.Controls.Add(new Label { Text = "L", Location = new Point(0, 2), Size = new Size(28, 28), TextAlign = ContentAlignment.MiddleCenter, BackColor = Accent, ForeColor = Color.White, Font = new Font("Georgia", 14, FontStyle.Bold) });
        brand.Controls.Add(new Label { Text = "Lumen", Location = new Point(38, 2), AutoSize = true, Font = new Font("Georgia", 16), ForeColor = Color.FromArgb(36, 36, 33) });
        var newChat = MakeButton("＋  Yeni sohbet", Card); newChat.Dock = DockStyle.Top; newChat.Height = 42; newChat.Margin = new Padding(0, 18, 0, 22); newChat.FlatAppearance.BorderSize = 1; newChat.FlatAppearance.BorderColor = Color.FromArgb(213, 211, 205); newChat.Click += (_, _) => ResetChat();
        var recentTitle = new Label { Text = "SON SOHBETLER", Dock = DockStyle.Top, Height = 30, Padding = new Padding(4, 4, 0, 0), ForeColor = Color.FromArgb(153, 151, 143), Font = new Font("Segoe UI Semibold", 8) };
        var item = MakeButton("•  Chatbot projesi", Color.FromArgb(228, 226, 219)); item.Dock = DockStyle.Top; item.Height = 42;
        sidebar.Controls.Add(item); sidebar.Controls.Add(recentTitle); sidebar.Controls.Add(newChat); sidebar.Controls.Add(brand);
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 140 }; bottom.Controls.Add(new Label { Text = "●  Lumen hazır\n    Çevrimiçi", Dock = DockStyle.Top, Height = 46, ForeColor = Color.FromArgb(95, 126, 105), Padding = new Padding(2, 6, 0, 0) });
        var clear = MakeButton("⌫  Geçmişi temizle", Color.Transparent); clear.Dock = DockStyle.Bottom; clear.Height = 40; clear.Click += (_, _) => ResetChat(); bottom.Controls.Add(clear); sidebar.Controls.Add(bottom);

        var main = new Panel { Dock = DockStyle.Fill, BackColor = Background, Padding = new Padding(44, 22, 44, 30) }; root.Controls.Add(main, 1, 0);
        var header = new Panel { Dock = DockStyle.Top, Height = 58 }; var title = new Label { Text = "Lumen  ⌄", Dock = DockStyle.Top, Height = 30, Font = new Font("Georgia", 15), ForeColor = Color.FromArgb(36, 36, 33) };
        _status.Text = "●  Lumen hazır"; _status.Dock = DockStyle.Top; _status.Height = 25; _status.ForeColor = Color.FromArgb(95, 126, 105); header.Controls.Add(_status); header.Controls.Add(title); main.Controls.Add(header);
        _messages.Dock = DockStyle.Fill; _messages.FlowDirection = FlowDirection.TopDown; _messages.WrapContents = false; _messages.AutoScroll = true; _messages.HorizontalScroll.Enabled = false; _messages.Padding = new Padding(30, 30, 30, 12); _messages.BackColor = Background; main.Controls.Add(_messages);
        var composer = new Panel { Dock = DockStyle.Bottom, Height = 82, Padding = new Padding(0, 12, 0, 0) };
        _input.Multiline = true; _input.AcceptsReturn = true; _input.BackColor = Card; _input.ForeColor = Color.FromArgb(36, 36, 33); _input.BorderStyle = BorderStyle.FixedSingle; _input.Font = new Font("Segoe UI", 11); _input.PlaceholderText = "Lumen'e mesaj yaz..."; _input.Dock = DockStyle.Fill; _input.Padding = new Padding(12, 10, 12, 10); _input.KeyDown += InputKeyDown; composer.Controls.Add(_input);
        _send.Text = "Gönder  ›"; _send.BackColor = Accent; _send.ForeColor = Color.White; _send.FlatStyle = FlatStyle.Flat; _send.FlatAppearance.BorderSize = 0; _send.Width = 112; _send.Dock = DockStyle.Right; _send.Click += async (_, _) => await SendAsync(); composer.Controls.Add(_send); main.Controls.Add(composer);
    }

    private Button MakeButton(string text, Color color) => new() { Text = text, BackColor = color, ForeColor = Color.FromArgb(70, 69, 64), FlatStyle = FlatStyle.Flat, FlatAppearance = { BorderSize = 0 }, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(13, 0, 0, 0), Font = new Font("Segoe UI Semibold", 9.5f), Cursor = Cursors.Hand };
    private void InputKeyDown(object? s, KeyEventArgs e) { if (e.KeyCode == Keys.Enter && !e.Shift) { e.SuppressKeyPress = true; _ = SendAsync(); } }
    private async Task SendAsync()
    {
        var text = _input.Text.Trim(); if (text.Length == 0) return; _input.Clear(); AddUserMessage(text); ToggleBusy(true);
        try { AddAssistantMessage(await _chatServisi.MesajGonderAsync(text)); } catch (Exception ex) { AddErrorMessage(ex.Message); } finally { ToggleBusy(false); }
    }
    private void ToggleBusy(bool busy) { _send.Enabled = !busy; _input.Enabled = !busy; _status.Text = busy ? "◌  Lumen düşünüyor..." : "●  Lumen hazır"; _status.ForeColor = busy ? Color.FromArgb(170, 130, 70) : Color.FromArgb(95, 126, 105); }
    private void SeedChat()
    {
        AddWelcome();
        AddAssistantMessage("Merhaba. Ben Lumen, YMH219 ders asistanın. C#, nesne yönelimli programlama veya proje akışı hakkında nasıl yardımcı olabilirim?");
        AddSuggestions();
    }

    private void AddWelcome()
    {
        var welcome = new Panel { Width = 680, Height = 150, Margin = new Padding(0, 8, 0, 30) };
        welcome.Controls.Add(new Label { Text = "L", Location = new Point(0, 0), Size = new Size(38, 38), TextAlign = ContentAlignment.MiddleCenter, BackColor = Accent, ForeColor = Color.White, Font = new Font("Georgia", 19, FontStyle.Bold) });
        welcome.Controls.Add(new Label { Text = "Bugün ne üzerinde\nçalışalım?", Location = new Point(0, 52), AutoSize = true, Font = new Font("Georgia", 25), ForeColor = Color.FromArgb(37, 37, 33) });
        welcome.Controls.Add(new Label { Text = "YMH219 projen için sade, net ve faydalı cevaplar.", Location = new Point(2, 121), AutoSize = true, ForeColor = Color.FromArgb(154, 152, 145), Font = new Font("Segoe UI", 9.5f) });
        _messages.Controls.Add(welcome);
    }

    private void AddSuggestions()
    {
        var suggestions = new FlowLayoutPanel { Width = 680, Height = 48, Margin = new Padding(0, -8, 0, 24), WrapContents = false, BackColor = Background };
        foreach (var text in new[] { "OOP kavramlarını özetle", "ChatServisi nasıl çalışır?", "Bir proje fikri ver" })
        {
            var button = MakeButton(text + "  ↗", Card); button.AutoSize = false; button.Size = new Size(205, 38); button.Margin = new Padding(0, 0, 8, 0); button.FlatAppearance.BorderSize = 1; button.FlatAppearance.BorderColor = Color.FromArgb(223, 221, 215); button.Click += async (_, _) => { _input.Text = text; await SendAsync(); }; suggestions.Controls.Add(button);
        }
        _messages.Controls.Add(suggestions);
    }

    private void ResetChat() { _chatServisi.Temizle(); _messages.Controls.Clear(); SeedChat(); }
    private void AddUserMessage(string text) => AddBubble(text, true, Color.FromArgb(241, 240, 236));
    private void AddAssistantMessage(string text) => AddBubble(text, false, Card);
    private void AddErrorMessage(string text) => AddBubble("⚠  " + text, false, Color.FromArgb(247, 233, 228));
    private void AddBubble(string text, bool user, Color color)
    {
        var font = new Font("Segoe UI", 10.5f);
        var displayText = user ? text : FormatAssistantText(text);
        var textWidth = Math.Min(680, Math.Max(260, _messages.ClientSize.Width - (user ? 194 : 68)));
        var measured = TextRenderer.MeasureText(displayText, font, new Size(textWidth, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        var label = new Label
        {
            Text = displayText, AutoSize = false, Width = textWidth, Height = measured.Height + 4,
            ForeColor = Color.FromArgb(53, 53, 49), Font = font
        };
        var card = new Panel
        {
            BackColor = color, AutoSize = false, Width = textWidth + 32, Height = label.Height + 24,
            Padding = new Padding(16, 12, 16, 12), Margin = new Padding(user ? 150 : 0, 8, user ? 0 : 24, 8)
        };
        card.Controls.Add(label); _messages.Controls.Add(card); _messages.ScrollControlIntoView(card);
    }

    private static string FormatAssistantText(string text)
    {
        var builder = new StringBuilder();
        var inCodeBlock = false;
        foreach (var rawLine in text.Replace("\r", string.Empty).Split('\n'))
        {
            var line = rawLine.TrimEnd();
            if (line.TrimStart().StartsWith("```", StringComparison.Ordinal))
            {
                inCodeBlock = !inCodeBlock;
                continue;
            }

            if (!inCodeBlock)
            {
                line = line.TrimStart();
                while (line.StartsWith("#", StringComparison.Ordinal)) line = line[1..].TrimStart();
                line = line.Replace("**", string.Empty).Replace("__", string.Empty);
                if (line.StartsWith("- ", StringComparison.Ordinal) || line.StartsWith("* ", StringComparison.Ordinal)) line = "• " + line[2..];
                if (line.Trim() == "---") line = string.Empty;
            }

            builder.AppendLine(line);
        }

        return builder.ToString().Trim();
    }
    protected override void Dispose(bool disposing) { if (disposing) _chatServisi.Dispose(); base.Dispose(disposing); }
}
