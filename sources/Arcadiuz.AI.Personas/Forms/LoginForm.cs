using Arcadiuz.AI.Personas.Models;
using Arcadiuz.AI.Personas.Services;
using System;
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
    /// Login form responsible for:
    /// - Microsoft Entra ID authentication
    /// - Microsoft Graph user retrieval
    /// - User session initialization
    /// - Application entry point
    ///
    /// After successful authentication the user
    /// is redirected to the Persona Selection screen.
    ///
    /// Created as part of the Arcadiuz AI Personas Playground.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(245, 247, 250);
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await LoginAsync();
        }



        /// <summary>
        /// Authenticates the user and enriches the
        /// session with Microsoft Graph profile data.
        /// </summary>
        private async Task<UserSession>
            AuthenticateUserAsync()
        {
            AuthenticationService authService =
                new AuthenticationService(
                    ConfigurationService.Settings);

            UserSession session =
                await authService.LoginAsync();

            GraphService graphService =
                new GraphService(session);

            session =
                await graphService.GetCurrentUserAsync();

            return session;
        }

        /// <summary>
        /// Opens the persona selection screen.
        /// </summary>
        private void OpenPersonaSelection(
            UserSession session)
        {
            PersonaSelectionForm form =
                new PersonaSelectionForm(session);

            form.Show();
            form.BringToFront();
            form.Activate();
            Hide();
        }

        /// <summary>
        /// Performs Microsoft Entra ID authentication
        /// and loads the current user profile.
        /// </summary>
        private async Task LoginAsync()
        {
            try
            {
                btnLogin.Enabled = false;

                lblStatus.Text =
                    "Signing in to Microsoft 365...";

                UserSession session =
                    await AuthenticateUserAsync();

                lblStatus.Text =
                    $"Welcome {session.FirstName}";

                await Task.Delay(2000);

                OpenPersonaSelection(session);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);

                lblStatus.Text =
                    "Login failed.";

                MessageBox.Show(
                    ex.Message,
                    "Authentication Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

    }
}
