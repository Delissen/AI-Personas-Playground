using Arcadiuz.AI.Personas.Models;
using Arcadiuz.AI.Personas.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    /// Persona selection screen responsible for:
    /// - Loading personas from SharePoint
    /// - Displaying persona cards
    /// - Loading persona images
    /// - Starting chat sessions
    ///
    /// This screen acts as the central hub between
    /// authentication and the AI chat experience.
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public partial class PersonaSelectionForm : Form
    {
        private readonly UserSession _session;
        private readonly SharePointService _sharePointService;

        /// <summary>
        /// Initializes the persona selection screen
        /// for the authenticated user.
        /// </summary>
        /// <param name="session">
        /// Current authenticated user session.
        /// </param>
        public PersonaSelectionForm(UserSession session)
        {
            InitializeComponent();

            this.BackColor = 
                Color.FromArgb(
                          245,
                          247,
                          250);

            _session = session;

            lblUser.Text =
                $"Connected as {_session.UserName}";

            _sharePointService =
                new SharePointService(
                    ConfigurationService.Settings,
                    session);
        }

        /// <summary>
        /// Triggered when the form is shown.
        /// Loads all available personas.
        /// </summary>
        private async void PersonaSelectionForm_Load(object sender, EventArgs e)
        {
            await LoadPersonasAsync();
        }


        /// <summary>
        /// Loads all personas from SharePoint and
        /// displays them on the screen.
        /// </summary>
        private async Task LoadPersonasAsync()
        {
            try
            {
                lblStatus.Text = "Loading personas...";

                List<Persona> personas =
                    await _sharePointService.GetPersonasAsync();
                
                Debug.WriteLine(
                    $"Loading {personas.Count} personas.");
                
                foreach (Persona persona in personas)
                {
                    await CreatePersonaCardAsync(persona);
                }

                lblStatus.Text =
                    $"{personas.Count} personas loaded from SharePoint";

               
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    $"Error loading personas: {ex.Message}";
            }
        }


        /// <summary>
        /// Creates a visual card for a persona and adds it to the
        /// FlowLayoutPanel on the screen.
        /// </summary>
        /// <param name="persona">
        /// The persona to display.
        /// </param>
        private async Task CreatePersonaCardAsync(Persona persona)
        {
            Panel panel = new Panel
            {
                Width = 220,
                Height = 360,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            Label lblName = new Label
            {
                Text = persona.Name,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = false,
                Width = 200,
                Height = 35,
                Top = 10,
                Left = 10,
                TextAlign = ContentAlignment.MiddleCenter
            };

            PictureBox picPersona = new PictureBox
            {
                Width = 180,
                Height = 180,
                Top = 50,
                Left = 20,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            try
            {

                picPersona.Image =
                    await _sharePointService
                        .GetPersonaImageAsync(
                            persona.ImageFile);
            }
            catch (Exception ex)
            {
                // Optional placeholder image
                Debug.WriteLine($"Failed to load image for {persona.Name} from SharePoint. Using placeholder. " + ex.Message);
            }

            Label lblRole = new Label
            {
                Text = persona.Role,
                Font = new Font("Segoe UI", 9),
                AutoSize = false,
                Width = 200,
                Height = 25,
                Top = 240,
                Left = 10,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnChat = new Button
            {
                Text = "Chat",
                Width = 100,
                Height = 35,
                Top = 285,
                Left = 55,
                Tag = persona,
                BackColor = Color.FromArgb(0, 120, 212),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnChat.FlatAppearance.BorderSize = 0;
            btnChat.Cursor = Cursors.Hand;
            btnChat.Click += BtnChat_Click;

            panel.Controls.Add(lblName);
            panel.Controls.Add(picPersona);
            panel.Controls.Add(lblRole);
            panel.Controls.Add(btnChat);

            flpPersonas.Controls.Add(panel);
        }

        /// <summary>
        /// Opens the ChatForm for the selected persona when the "Chat" button is clicked and
        /// displays them on the screen.
        /// </summary>
        private void BtnChat_Click(object? sender, EventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not Persona persona)
                return;

            ChatForm chatForm =
                new ChatForm(
                    _session,
                    persona);

            chatForm.ShowDialog();
        }


        /// <summary>
        /// Loads all personas from SharePoint and
        /// displays them on the screen.
        /// </summary>
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                btnRefresh.Enabled = false;
                flpPersonas.Controls.Clear();

                await LoadPersonasAsync();
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    $"Error refreshing personas: {ex.Message}";
            }
            finally
            { 
                btnRefresh.Enabled = true;
            }
        }

        /// <summary>
        /// Closes the application.
        /// </summary>
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
