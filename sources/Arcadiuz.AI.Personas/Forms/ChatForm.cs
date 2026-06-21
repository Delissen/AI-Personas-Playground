using Arcadiuz.AI.Personas.Models;
using Arcadiuz.AI.Personas.Services;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.CallRecords;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Arcadiuz.AI.Personas.Forms
{
    public partial class ChatForm : Form
    {
        private readonly Persona _persona;
        private readonly UserSession _session;
        private readonly SharePointService _sharePointService;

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
        }

        private async void ChatForm_Load(object sender, EventArgs e)
        {
            await LoadPersonaAsync();
        }

        private async Task LoadPersonaAsync()
        {
            lblName.Text = _persona.Name;
            lblRole.Text = _persona.Role;

            txtDescription.Text =
                _persona.PersonalInstructions;

            picPersona.Image =
                await _sharePointService
                    .GetPersonaImageAsync(
                        _persona.ImageFile);
        }


        #region Chat Helpers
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
        }

        #endregion


    }




}
