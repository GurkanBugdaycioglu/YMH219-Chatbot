#nullable enable

namespace Chatbot.WinForms;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;
    private Label lblModelInfo = null!;
    private Label lblStatus = null!;
    private RichTextBox rtbChatHistory = null!;
    private TextBox txtMessage = null!;
    private Button btnSend = null!;
    private Button btnClearChat = null!;
    private ProgressBar prgLoading = null!;
    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        lblModelInfo = new Label();
        lblStatus = new Label();
        rtbChatHistory = new RichTextBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        btnClearChat = new Button();
        prgLoading = new ProgressBar();

        SuspendLayout();

        Text = "Sohbet Botu";
        ClientSize = new Size(760, 560);
        MinimumSize = new Size(640, 480);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Regular);

        lblModelInfo.AutoSize = true;
        lblModelInfo.Location = new Point(24, 16);
        lblModelInfo.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
        lblModelInfo.ForeColor = Color.FromArgb(40, 60, 90);
        lblModelInfo.Text = "Model: -";

        btnClearChat.Location = new Point(586, 12);
        btnClearChat.Size = new Size(150, 30);
        btnClearChat.Text = "Sohbeti Temizle";
        btnClearChat.UseVisualStyleBackColor = true;
        btnClearChat.Click += BtnClearChat_Click;

        rtbChatHistory.Location = new Point(24, 50);
        rtbChatHistory.Size = new Size(712, 350);
        rtbChatHistory.ReadOnly = true;
        rtbChatHistory.BackColor = SystemColors.Window;
        rtbChatHistory.BorderStyle = BorderStyle.FixedSingle;
        rtbChatHistory.ScrollBars = RichTextBoxScrollBars.Vertical;

        txtMessage.Location = new Point(24, 414);
        txtMessage.Size = new Size(580, 68);
        txtMessage.Multiline = true;
        txtMessage.ScrollBars = ScrollBars.Vertical;
        txtMessage.PlaceholderText = "Mesajınızı yazın... (Göndermek için Enter, yeni satır için Shift+Enter)";
        txtMessage.KeyDown += TxtMessage_KeyDown;

        btnSend.Location = new Point(618, 414);
        btnSend.Size = new Size(118, 68);
        btnSend.Text = "Gönder";
        btnSend.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += BtnSend_Click;

        prgLoading.Location = new Point(24, 496);
        prgLoading.Size = new Size(712, 16);
        prgLoading.Style = ProgressBarStyle.Marquee;
        prgLoading.Visible = false;

        lblStatus.AutoSize = false;
        lblStatus.Location = new Point(24, 520);
        lblStatus.Size = new Size(712, 26);
        lblStatus.ForeColor = Color.DimGray;
        lblStatus.Text = "Hazır.";

        Controls.Add(lblModelInfo);
        Controls.Add(btnClearChat);
        Controls.Add(rtbChatHistory);
        Controls.Add(txtMessage);
        Controls.Add(btnSend);
        Controls.Add(prgLoading);
        Controls.Add(lblStatus);

        ResumeLayout(false);
        PerformLayout();
    }
}
