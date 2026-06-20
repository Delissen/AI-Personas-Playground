namespace Arcadiuz.AI.Personas.Forms
{
    partial class PersonaSelectionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUser = new Label();
            pnlHeader = new Panel();
            lblTitle = new Label();
            flpPersonas = new FlowLayoutPanel();
            pnlFooter = new Panel();
            lblStatus = new Label();
            btnRefresh = new Button();
            btnLogout = new Button();
            pnlHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.ForeColor = SystemColors.GrayText;
            lblUser.Location = new Point(24, 65);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(55, 20);
            lblUser.TabIndex = 0;
            lblUser.Text = "lblUser";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1282, 100);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(16, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(418, 41);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Who do you want to talk to?";
            // 
            // flpPersonas
            // 
            flpPersonas.AutoScroll = true;
            flpPersonas.Dock = DockStyle.Fill;
            flpPersonas.Location = new Point(0, 100);
            flpPersonas.Name = "flpPersonas";
            flpPersonas.Size = new Size(1282, 803);
            flpPersonas.TabIndex = 2;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(lblStatus);
            pnlFooter.Controls.Add(btnRefresh);
            pnlFooter.Controls.Add(btnLogout);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 853);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1282, 50);
            pnlFooter.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.ForeColor = SystemColors.GrayText;
            lblStatus.Location = new Point(24, 13);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(591, 28);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "lblStatus";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRefresh.Location = new Point(1075, 13);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(95, 29);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnLogout.Location = new Point(1176, 13);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(94, 29);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // PersonaSelectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1282, 903);
            Controls.Add(pnlFooter);
            Controls.Add(flpPersonas);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1200, 900);
            Name = "PersonaSelectionForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AI Personas Playground";
            Load += PersonaSelectionForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblUser;
        private Panel pnlHeader;
        private Label lblTitle;
        private FlowLayoutPanel flpPersonas;
        private Panel pnlFooter;
        private Button btnRefresh;
        private Label lblStatus;
        private Button btnLogout;
    }
}