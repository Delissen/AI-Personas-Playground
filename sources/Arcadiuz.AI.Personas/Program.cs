using Arcadiuz.AI.Personas.Forms;
using Arcadiuz.AI.Personas.Services;

namespace Arcadiuz.AI.Personas
{
    internal static class Program
    {

        /// <summary>
        /// Arcadiuz AI Personas
        /// Author: Maarten Delissen
        /// Version: 1.0
        /// Created: 19-06-2026
        ///
        /// Demonstrates:
        /// - Entra ID Authentication
        /// - Microsoft Graph
        /// - SharePoint Online
        /// - Azure OpenAI
        /// - WinForms (.NET 8)
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            ConfigurationService.Load(); 
            Application.Run(new LoginForm());
        }
    }
}