using Chatbot.Core.Services;

namespace Chatbot.WinForms;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        IChatService chatService = new OllamaChatService(
            modelName: "llama3.2:1b",
            systemPrompt: "");
        Application.Run(new MainForm(chatService));
    }    
}