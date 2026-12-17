using Chatbot.Core.Exceptions;
using Chatbot.Core.Models;
using Chatbot.Core.Services;

namespace Chatbot.WinForms;

public partial class MainForm : Form
{
    private readonly IChatService _chatService;

    public MainForm(IChatService chatService)
    {
        _chatService = chatService ?? throw new ArgumentNullException(nameof(chatService));
        InitializeComponent();

        lblModelInfo.Text = $"Model: {_chatService.ModelName} (Ollama Yerel Servis)";
        AppendSystemInfo("Sohbete başlamak için aşağıya bir mesaj yazıp Gönder butonuna basın.");
    }

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        await SendCurrentMessageAsync();
    }

    private async void TxtMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await SendCurrentMessageAsync();
        }
    }

    private async Task SendCurrentMessageAsync()
    {
        string message = txtMessage.Text.Trim();
        if (string.IsNullOrWhiteSpace(message))
        {
            SetStatus("Lütfen göndermek için bir mesaj yazın.", isError: true);
            txtMessage.Focus();
            return;
        }

        txtMessage.Clear();
        AppendMessage("Siz", message, Color.FromArgb(20, 80, 160));
        SetBusyState(true, "Model düşünüyor, lütfen bekleyin...");

        try
        {
            ChatMessage reply = await _chatService.SendMessageAsync(message);
            AppendMessage("Bot", reply.Content, Color.FromArgb(25, 110, 60));
            SetStatus($"Yanıt alındı ({reply.Timestamp:HH:mm:ss}).", isError: false);
        }
        catch (ChatServiceException ex)
        {
            AppendSystemInfo($"[Hata] {ex.Message}");
            SetStatus(ex.Message, isError: true);
            MessageBox.Show(ex.Message, "Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            string fallback = $"Beklenmeyen bir hata oluştu: {ex.Message}";
            AppendSystemInfo($"[Hata] {fallback}");
            SetStatus(fallback, isError: true);
            MessageBox.Show(fallback, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
            txtMessage.Focus();
        }
    }

    private void BtnClearChat_Click(object? sender, EventArgs e)
    {
        _chatService.ClearHistory();
        rtbChatHistory.Clear();
        AppendSystemInfo("Sohbet geçmişi ve bağlam temizlendi.");
        SetStatus("Sohbet temizlendi.", isError: false);
        txtMessage.Focus();
    }

    private void AppendMessage(string senderName, string content, Color headerColor)
    {
        rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
        rtbChatHistory.SelectionLength = 0;

        rtbChatHistory.SelectionColor = headerColor;
        rtbChatHistory.SelectionFont = new System.Drawing.Font(rtbChatHistory.Font, FontStyle.Bold);
        rtbChatHistory.AppendText($"{senderName} [{DateTime.Now:HH:mm}]:\n");

        rtbChatHistory.SelectionColor = Color.Black;
        rtbChatHistory.SelectionFont = new System.Drawing.Font(rtbChatHistory.Font, FontStyle.Regular);
        rtbChatHistory.AppendText($"{content}\n\n");

        rtbChatHistory.ScrollToCaret();
    }

    private void AppendSystemInfo(string text)
    {
        rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
        rtbChatHistory.SelectionLength = 0;

        rtbChatHistory.SelectionColor = Color.DimGray;
        rtbChatHistory.SelectionFont = new System.Drawing.Font(rtbChatHistory.Font, FontStyle.Italic);
        rtbChatHistory.AppendText($"{text}\n\n");

        rtbChatHistory.ScrollToCaret();
    }

    private void SetBusyState(bool isBusy, string? statusMessage = null)
    {
        btnSend.Enabled = !isBusy;
        btnClearChat.Enabled = !isBusy;
        txtMessage.Enabled = !isBusy;
        prgLoading.Visible = isBusy;

        if (!string.IsNullOrWhiteSpace(statusMessage))
            SetStatus(statusMessage, isError: false);
    }

    private void SetStatus(string message, bool isError)
    {
        lblStatus.ForeColor = isError ? Color.Firebrick : Color.DarkGreen;
        lblStatus.Text = message;
    }
}