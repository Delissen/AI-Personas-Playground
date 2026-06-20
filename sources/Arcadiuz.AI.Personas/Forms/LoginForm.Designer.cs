namespace Arcadiuz.AI.Personas.Forms
{
    partial class LoginForm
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
            groupBoxMain = new GroupBox();
            lblStatus = new Label();
            btnLogin = new Button();
            lblDescription = new Label();
            lblTitle = new Label();
            pictureBoxLogo = new PictureBox();
            groupBoxMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // groupBoxMain
            // 
            groupBoxMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxMain.Controls.Add(lblStatus);
            groupBoxMain.Controls.Add(btnLogin);
            groupBoxMain.Controls.Add(lblDescription);
            groupBoxMain.Controls.Add(lblTitle);
            groupBoxMain.Controls.Add(pictureBoxLogo);
            groupBoxMain.Location = new Point(4, 8);
            groupBoxMain.Name = "groupBoxMain";
            groupBoxMain.Size = new Size(666, 433);
            groupBoxMain.TabIndex = 0;
            groupBoxMain.TabStop = false;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(125, 363);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(400, 20);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Ready to login";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(258, 282);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(130, 59);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Sign in with Microsoft";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(182, 217);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(308, 40);
            lblDescription.TabIndex = 2;
            lblDescription.Text = "Explore AI characters powered by SharePoint,\nMicrosoft Graph and Azure OpenAI.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(125, 23);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(401, 46);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "AI Personas Playground";
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = SystemColors.ActiveCaptionText;
            pictureBoxLogo.Image = Properties.Resources.ArcadiuzLogo;
            pictureBoxLogo.Location = new Point(258, 88);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(130, 108);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxLogo.TabIndex = 0;
            pictureBoxLogo.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(682, 453);
            Controls.Add(groupBoxMain);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Please Login";
            groupBoxMain.ResumeLayout(false);
            groupBoxMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxMain;
        private PictureBox pictureBoxLogo;
        private Label lblDescription;
        private Label lblTitle;
        private Label lblStatus;
        private Button btnLogin;
    }
}