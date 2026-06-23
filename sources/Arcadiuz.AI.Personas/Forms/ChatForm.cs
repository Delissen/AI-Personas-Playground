using Arcadiuz.AI.Personas.Helpers;
using Arcadiuz.AI.Personas.Models;
using Arcadiuz.AI.Personas.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Arcadiuz.AI.Personas.Forms
{
    /// <summary>
    /// Arcadiuz AI Personas Playground
    ///
    /// Author: Maarten Delissen
    /// Senior Microsoft 365 Consultant
    ///
    /// Chat window responsible for:
    /// - Displaying persona information
    /// - Hosting the conversation UI
    /// - Sending prompts to Azure OpenAI
    /// - Rendering user and assistant messages
    ///
    /// This form represents the main AI interaction
    /// experience of the application.
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public partial class ChatForm : Form
    {
        private readonly Persona _persona;
        private readonly UserSession _session;
        private readonly SharePointService _sharePointService;
        private readonly OpenAIService _openAIService;

        /// <summary>
        /// Creates a new chat session for the selected persona.
        /// </summary>
        /// <param name="session">
        /// Authenticated Microsoft 365 user.
        /// </param>
        /// <param name="persona">
        /// Selected AI persona.
        /// </param>
        public ChatForm(UserSession session, Persona persona)
        {
            InitializeComponent();
            _session = session;
            _persona = persona
                ?? throw new ArgumentNullException(nameof(persona));

            _sharePointService =
                new SharePointService(
                    ConfigurationService.Settings,
                    session);

            _openAIService =
                new OpenAIService(
                    ConfigurationService.Settings.OpenAI.Endpoint,
                    ConfigurationService.Settings.OpenAI.ApiKey,
                    ConfigurationService.Settings.OpenAI.DeploymentName);
        }

        #region Form Lifecycle
        private async void ChatForm_Load(object sender, EventArgs e)
        {
            lblLanguageSelect.Text = GetLanguageDisplay(_persona.Language);
            
            await LoadPersonaAsync();
            await LoadWelcomeMessageAsync();

            SetInputFocus();

        }

        private async Task LoadPersonaAsync()
        {
            lblName.Text = _persona.Name;
            lblRole.Text = _persona.Role;


            picPersona.Image =
                await _sharePointService
                    .GetPersonaImageAsync(
                        _persona.ImageFile);
        }

        private async Task LoadWelcomeMessageAsync()
        {
            string welcomeMessage =
                await _openAIService.AskAsync(
                    PromptBuilder.BuildSystemPrompt(
                        _persona,
                        _session),
                    "Introduce yourself briefly and welcome the user.");

            AddAssistantMessage(welcomeMessage);
        }

        #endregion

        #region Chat Actions
        private async Task SendMessageAsync()
        {
            btnSend.Enabled = false;

            string userMessage =
                txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(userMessage))
                return;

            AddUserMessage(userMessage);

            txtMessage.Clear();

            try
            {
                string systemPrompt =
                    PromptBuilder.BuildSystemPrompt(
                        _persona,
                        _session);

                string response =
                    await _openAIService.AskAsync(
                    systemPrompt,
                    userMessage);

                AddAssistantMessage(response);
            }
            catch (Exception ex)
            {
                AddAssistantMessage(
                    $"Error during chat: {ex.Message}");
            }
            finally
            { 
                btnSend.Enabled = true;
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        #endregion

        #region Chat Rendering
        private void AddUserMessage(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm");

            rtbChat.SelectionColor = Color.DodgerBlue;
            rtbChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            rtbChat.AppendText($"👤 {_session.DisplayName}");

            rtbChat.SelectionColor = Color.Gray;
            rtbChat.SelectionFont = new Font("Segoe UI", 8);
            rtbChat.AppendText($"  [{timestamp}]");

            rtbChat.AppendText(Environment.NewLine);

            rtbChat.SelectionColor = Color.DimGray;
            rtbChat.SelectionFont = new Font("Segoe UI", 10);
            rtbChat.AppendText(message);

            rtbChat.AppendText(Environment.NewLine + Environment.NewLine);

            rtbChat.ScrollToCaret();
            SetInputFocus();
        }

        private void AddAssistantMessage(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm");

            rtbChat.SelectionColor = Color.SeaGreen;
            rtbChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
            rtbChat.AppendText($"🤖 {_persona.Name}");

            rtbChat.SelectionColor = Color.Gray;
            rtbChat.SelectionFont = new Font("Segoe UI", 8);
            rtbChat.AppendText($"  [{timestamp}]");

            rtbChat.AppendText(Environment.NewLine);

            rtbChat.SelectionColor = Color.DimGray;
            rtbChat.SelectionFont = new Font("Segoe UI", 10);
            rtbChat.AppendText(message);

            rtbChat.AppendText(Environment.NewLine + Environment.NewLine);

            rtbChat.ScrollToCaret();
            SetInputFocus();
        }

        #endregion

        #region Chat Helpers
        private string GetLanguageDisplay(string language)
        {
            return language switch
            {
                "nl-NL" => "🇳🇱 Nederlands",
                "nl-BE" => "🇧🇪 Vlaams",
                "en-GB" => "🇬🇧 English (UK)",
                "en-US" => "🇺🇸 English (US)",
                "de-DE" => "🇩🇪 Deutsch",
                "fr-FR" => "🇫🇷 Français",
                "es-ES" => "🇪🇸 Español",

                _ => $"🌍 {language}"
            };
        }

        private void SetInputFocus()
        {
            txtMessage.Focus();
        }

        #endregion


    }




}
