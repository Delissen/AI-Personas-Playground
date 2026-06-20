using Arcadiuz.AI.Personas.Models;
using Arcadiuz.AI.Personas.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Arcadiuz.AI.Personas.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(245, 247, 250);
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                btnLogin.Enabled = false;

                lblStatus.Text = "Logging in...";

                AuthenticationService authService =
                    new AuthenticationService(
                        ConfigurationService.Settings);

                UserSession session =
                    await authService.LoginAsync();

                lblStatus.Text =  
                    $"Welcome {session.UserName}";

                await Task.Delay(2000);

                PersonaSelectionForm form =
                    new PersonaSelectionForm(session);

                form.Show();
                form.BringToFront();
                form.Activate();

                this.Hide();
            }
            catch (Exception ex)
            {
                lblStatus.Text = 
                    $"Login failed: {ex.Message}";
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
