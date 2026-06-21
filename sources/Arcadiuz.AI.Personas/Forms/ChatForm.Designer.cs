namespace Arcadiuz.AI.Personas.Forms
{
    partial class ChatForm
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
            splitContainerChat = new SplitContainer();
            pnlPersona = new Panel();
            txtDescription = new TextBox();
            lblRole = new Label();
            lblName = new Label();
            picPersona = new PictureBox();
            pnlInput = new Panel();
            btnSend = new Button();
            txtMessage = new TextBox();
            rtbChat = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainerChat).BeginInit();
            splitContainerChat.Panel1.SuspendLayout();
            splitContainerChat.Panel2.SuspendLayout();
            splitContainerChat.SuspendLayout();
            pnlPersona.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPersona).BeginInit();
            pnlInput.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainerChat
            // 
            splitContainerChat.Dock = DockStyle.Fill;
            splitContainerChat.Location = new Point(0, 0);
            splitContainerChat.Name = "splitContainerChat";
            // 
            // splitContainerChat.Panel1
            // 
            splitContainerChat.Panel1.Controls.Add(pnlPersona);
            splitContainerChat.Panel1MinSize = 300;
            // 
            // splitContainerChat.Panel2
            // 
            splitContainerChat.Panel2.Controls.Add(pnlInput);
            splitContainerChat.Panel2.Controls.Add(rtbChat);
            splitContainerChat.Size = new Size(1282, 903);
            splitContainerChat.SplitterDistance = 320;
            splitContainerChat.TabIndex = 0;
            // 
            // pnlPersona
            // 
            pnlPersona.BackColor = Color.White;
            pnlPersona.BorderStyle = BorderStyle.FixedSingle;
            pnlPersona.Controls.Add(txtDescription);
            pnlPersona.Controls.Add(lblRole);
            pnlPersona.Controls.Add(lblName);
            pnlPersona.Controls.Add(picPersona);
            pnlPersona.Dock = DockStyle.Fill;
            pnlPersona.Location = new Point(0, 0);
            pnlPersona.Name = "pnlPersona";
            pnlPersona.Padding = new Padding(10);
            pnlPersona.Size = new Size(320, 903);
            pnlPersona.TabIndex = 0;
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.White;
            txtDescription.BorderStyle = BorderStyle.None;
            txtDescription.Location = new Point(13, 381);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(247, 245);
            txtDescription.TabIndex = 3;
            // 
            // lblRole
            // 
            lblRole.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRole.ForeColor = SystemColors.GrayText;
            lblRole.Location = new Point(10, 337);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(280, 32);
            lblRole.TabIndex = 2;
            lblRole.Text = "lblRole";
            lblRole.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.Location = new Point(12, 292);
            lblName.Name = "lblName";
            lblName.Size = new Size(280, 32);
            lblName.TabIndex = 1;
            lblName.Text = "lblName";
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picPersona
            // 
            picPersona.Location = new Point(10, 20);
            picPersona.Name = "picPersona";
            picPersona.Size = new Size(250, 250);
            picPersona.SizeMode = PictureBoxSizeMode.Zoom;
            picPersona.TabIndex = 0;
            picPersona.TabStop = false;
            // 
            // pnlInput
            // 
            pnlInput.Controls.Add(btnSend);
            pnlInput.Controls.Add(txtMessage);
            pnlInput.Dock = DockStyle.Bottom;
            pnlInput.Location = new Point(0, 823);
            pnlInput.Name = "pnlInput";
            pnlInput.Size = new Size(958, 80);
            pnlInput.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.Location = new Point(826, 14);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(120, 50);
            btnSend.TabIndex = 1;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Location = new Point(13, 14);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(790, 50);
            txtMessage.TabIndex = 0;
            // 
            // rtbChat
            // 
            rtbChat.BackColor = Color.White;
            rtbChat.BorderStyle = BorderStyle.FixedSingle;
            rtbChat.Dock = DockStyle.Fill;
            rtbChat.Font = new Font("Segoe UI", 10F);
            rtbChat.Location = new Point(0, 0);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(958, 903);
            rtbChat.TabIndex = 0;
            rtbChat.Text = "";
            // 
            // ChatForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1282, 903);
            Controls.Add(splitContainerChat);
            MinimumSize = new Size(1200, 900);
            Name = "ChatForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ChatForm";
            splitContainerChat.Panel1.ResumeLayout(false);
            splitContainerChat.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerChat).EndInit();
            splitContainerChat.ResumeLayout(false);
            pnlPersona.ResumeLayout(false);
            pnlPersona.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPersona).EndInit();
            pnlInput.ResumeLayout(false);
            pnlInput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainerChat;
        private Panel pnlPersona;
        private Label lblName;
        private PictureBox picPersona;
        private TextBox txtDescription;
        private Label lblRole;
        private Panel pnlInput;
        private RichTextBox rtbChat;
        private Button btnSend;
        private TextBox txtMessage;
    }
}