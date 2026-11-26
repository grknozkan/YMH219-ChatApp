namespace ChatApp.Client.Forms
{
    partial class ClientMainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblStatusBadge = new Label();
            btnDisconnect = new Button();
            btnConnect = new Button();
            txtUsername = new TextBox();
            lblUsername = new Label();
            numPort = new NumericUpDown();
            lblPort = new Label();
            txtServerIp = new TextBox();
            lblServerIp = new Label();
            splitContainer = new SplitContainer();
            grpChat = new GroupBox();
            rtbChat = new RichTextBox();
            panelChatActions = new Panel();
            btnClearChat = new Button();
            btnSaveChat = new Button();
            grpUsers = new GroupBox();
            lbUsers = new ListBox();
            panelUserTip = new Panel();
            btnWhisper = new Button();
            lblWhisperTip = new Label();
            panelBottom = new Panel();
            btnSend = new Button();
            txtMessage = new TextBox();
            cmbRecipient = new ComboBox();
            lblTo = new Label();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusUsersCount = new ToolStripStatusLabel();
            statusMessageCount = new ToolStripStatusLabel();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            grpChat.SuspendLayout();
            panelChatActions.SuspendLayout();
            grpUsers.SuspendLayout();
            panelUserTip.SuspendLayout();
            panelBottom.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(240, 244, 248);
            panelTop.Controls.Add(lblStatusBadge);
            panelTop.Controls.Add(btnDisconnect);
            panelTop.Controls.Add(btnConnect);
            panelTop.Controls.Add(txtUsername);
            panelTop.Controls.Add(lblUsername);
            panelTop.Controls.Add(numPort);
            panelTop.Controls.Add(lblPort);
            panelTop.Controls.Add(txtServerIp);
            panelTop.Controls.Add(lblServerIp);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(12);
            panelTop.Size = new Size(960, 58);
            panelTop.TabIndex = 0;
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusBadge.BackColor = Color.FromArgb(255, 235, 235);
            lblStatusBadge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.Crimson;
            lblStatusBadge.Location = new Point(802, 13);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(146, 32);
            lblStatusBadge.TabIndex = 8;
            lblStatusBadge.Text = "● ÇEVRİMDIŞI";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnDisconnect
            // 
            btnDisconnect.BackColor = Color.IndianRed;
            btnDisconnect.Enabled = false;
            btnDisconnect.FlatAppearance.BorderSize = 0;
            btnDisconnect.FlatStyle = FlatStyle.Flat;
            btnDisconnect.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnDisconnect.ForeColor = Color.White;
            btnDisconnect.Location = new Point(660, 13);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(116, 32);
            btnDisconnect.TabIndex = 7;
            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.UseVisualStyleBackColor = false;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.SeaGreen;
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(555, 13);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(99, 32);
            btnConnect.TabIndex = 6;
            btnConnect.Text = "Bağlan";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += btnConnect_Click;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 9.5F);
            txtUsername.Location = new Point(410, 17);
            txtUsername.MaxLength = 20;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Kullanıcı Adı";
            txtUsername.Size = new Size(130, 24);
            txtUsername.TabIndex = 5;
            txtUsername.Text = "Kullanici1";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUsername.Location = new Point(332, 21);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(74, 15);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Kullanıcı Adı:";
            // 
            // numPort
            // 
            numPort.Font = new Font("Segoe UI", 9.5F);
            numPort.Location = new Point(236, 17);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(80, 24);
            numPort.TabIndex = 3;
            numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPort.Location = new Point(198, 21);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(32, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port:";
            // 
            // txtServerIp
            // 
            txtServerIp.Font = new Font("Segoe UI", 9.5F);
            txtServerIp.Location = new Point(78, 17);
            txtServerIp.Name = "txtServerIp";
            txtServerIp.Size = new Size(105, 24);
            txtServerIp.TabIndex = 1;
            txtServerIp.Text = "127.0.0.1";
            // 
            // lblServerIp
            // 
            lblServerIp.AutoSize = true;
            lblServerIp.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblServerIp.Location = new Point(12, 21);
            lblServerIp.Name = "lblServerIp";
            lblServerIp.Size = new Size(60, 15);
            lblServerIp.TabIndex = 0;
            lblServerIp.Text = "Sunucu IP:";
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 58);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(grpChat);
            splitContainer.Panel1.Padding = new Padding(10, 8, 5, 5);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(grpUsers);
            splitContainer.Panel2.Padding = new Padding(5, 8, 10, 5);
            splitContainer.Size = new Size(960, 506);
            splitContainer.SplitterDistance = 690;
            splitContainer.TabIndex = 1;
            // 
            // grpChat
            // 
            grpChat.Controls.Add(rtbChat);
            grpChat.Controls.Add(panelChatActions);
            grpChat.Dock = DockStyle.Fill;
            grpChat.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpChat.Location = new Point(10, 8);
            grpChat.Name = "grpChat";
            grpChat.Padding = new Padding(8);
            grpChat.Size = new Size(675, 493);
            grpChat.TabIndex = 0;
            grpChat.TabStop = false;
            grpChat.Text = "Sohbet Akışı";
            // 
            // rtbChat
            // 
            rtbChat.BackColor = Color.White;
            rtbChat.BorderStyle = BorderStyle.None;
            rtbChat.Dock = DockStyle.Fill;
            rtbChat.Font = new Font("Segoe UI", 10F);
            rtbChat.Location = new Point(8, 24);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(659, 427);
            rtbChat.TabIndex = 0;
            rtbChat.Text = "";
            // 
            // panelChatActions
            // 
            panelChatActions.Controls.Add(btnClearChat);
            panelChatActions.Controls.Add(btnSaveChat);
            panelChatActions.Dock = DockStyle.Bottom;
            panelChatActions.Location = new Point(8, 451);
            panelChatActions.Name = "panelChatActions";
            panelChatActions.Size = new Size(659, 34);
            panelChatActions.TabIndex = 1;
            // 
            // btnClearChat
            // 
            btnClearChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearChat.BackColor = Color.FromArgb(240, 242, 245);
            btnClearChat.FlatAppearance.BorderSize = 0;
            btnClearChat.FlatStyle = FlatStyle.Flat;
            btnClearChat.Font = new Font("Segoe UI", 8.5F);
            btnClearChat.Location = new Point(544, 4);
            btnClearChat.Name = "btnClearChat";
            btnClearChat.Size = new Size(112, 26);
            btnClearChat.TabIndex = 1;
            btnClearChat.Text = "🗑 Sohbeti Temizle";
            btnClearChat.UseVisualStyleBackColor = false;
            btnClearChat.Click += btnClearChat_Click;
            // 
            // btnSaveChat
            // 
            btnSaveChat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveChat.BackColor = Color.FromArgb(240, 242, 245);
            btnSaveChat.FlatAppearance.BorderSize = 0;
            btnSaveChat.FlatStyle = FlatStyle.Flat;
            btnSaveChat.Font = new Font("Segoe UI", 8.5F);
            btnSaveChat.Location = new Point(386, 4);
            btnSaveChat.Name = "btnSaveChat";
            btnSaveChat.Size = new Size(152, 26);
            btnSaveChat.TabIndex = 0;
            btnSaveChat.Text = "💾 Sohbeti Kaydet (.txt)";
            btnSaveChat.UseVisualStyleBackColor = false;
            btnSaveChat.Click += btnSaveChat_Click;
            // 
            // grpUsers
            // 
            grpUsers.Controls.Add(lbUsers);
            grpUsers.Controls.Add(panelUserTip);
            grpUsers.Dock = DockStyle.Fill;
            grpUsers.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpUsers.Location = new Point(5, 8);
            grpUsers.Name = "grpUsers";
            grpUsers.Padding = new Padding(8);
            grpUsers.Size = new Size(251, 493);
            grpUsers.TabIndex = 0;
            grpUsers.TabStop = false;
            grpUsers.Text = "Çevrimiçi Kullanıcılar (0)";
            // 
            // lbUsers
            // 
            lbUsers.Dock = DockStyle.Fill;
            lbUsers.Font = new Font("Segoe UI", 9.5F);
            lbUsers.FormattingEnabled = true;
            lbUsers.ItemHeight = 17;
            lbUsers.Location = new Point(8, 24);
            lbUsers.Name = "lbUsers";
            lbUsers.Size = new Size(235, 397);
            lbUsers.TabIndex = 0;
            lbUsers.DoubleClick += lbUsers_DoubleClick;
            // 
            // panelUserTip
            // 
            panelUserTip.Controls.Add(btnWhisper);
            panelUserTip.Controls.Add(lblWhisperTip);
            panelUserTip.Dock = DockStyle.Bottom;
            panelUserTip.Location = new Point(8, 421);
            panelUserTip.Name = "panelUserTip";
            panelUserTip.Size = new Size(235, 64);
            panelUserTip.TabIndex = 1;
            // 
            // btnWhisper
            // 
            btnWhisper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnWhisper.BackColor = Color.FromArgb(108, 92, 231);
            btnWhisper.FlatAppearance.BorderSize = 0;
            btnWhisper.FlatStyle = FlatStyle.Flat;
            btnWhisper.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnWhisper.ForeColor = Color.White;
            btnWhisper.Location = new Point(3, 4);
            btnWhisper.Name = "btnWhisper";
            btnWhisper.Size = new Size(229, 27);
            btnWhisper.TabIndex = 1;
            btnWhisper.Text = "✉ Seçiliye Özel Mesaj Yaz";
            btnWhisper.UseVisualStyleBackColor = false;
            btnWhisper.Click += btnWhisper_Click;
            // 
            // lblWhisperTip
            // 
            lblWhisperTip.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblWhisperTip.Font = new Font("Segoe UI", 7.5F);
            lblWhisperTip.ForeColor = Color.DimGray;
            lblWhisperTip.Location = new Point(3, 34);
            lblWhisperTip.Name = "lblWhisperTip";
            lblWhisperTip.Size = new Size(229, 26);
            lblWhisperTip.TabIndex = 0;
            lblWhisperTip.Text = "💡 Listeden bir kullanıcıya çift tıklayarak hızlıca özel mesaj yazabilirsiniz.";
            lblWhisperTip.TextAlign = ContentAlignment.TopCenter;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.FromArgb(245, 247, 250);
            panelBottom.Controls.Add(btnSend);
            panelBottom.Controls.Add(txtMessage);
            panelBottom.Controls.Add(cmbRecipient);
            panelBottom.Controls.Add(lblTo);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 564);
            panelBottom.Name = "panelBottom";
            panelBottom.Padding = new Padding(12, 10, 12, 10);
            panelBottom.Size = new Size(960, 52);
            panelBottom.TabIndex = 2;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSend.BackColor = Color.FromArgb(0, 122, 255);
            btnSend.Enabled = false;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(845, 10);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(103, 32);
            btnSend.TabIndex = 3;
            btnSend.Text = "Gönder ➢";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // txtMessage
            // 
            txtMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMessage.Enabled = false;
            txtMessage.Font = new Font("Segoe UI", 10F);
            txtMessage.Location = new Point(236, 14);
            txtMessage.Name = "txtMessage";
            txtMessage.PlaceholderText = "Mesajınızı yazın... (Enter ile gönderilir, örn: /msg Ahmet Merhaba)";
            txtMessage.Size = new Size(597, 25);
            txtMessage.TabIndex = 2;
            txtMessage.KeyDown += txtMessage_KeyDown;
            // 
            // cmbRecipient
            // 
            cmbRecipient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecipient.Font = new Font("Segoe UI", 9.5F);
            cmbRecipient.FormattingEnabled = true;
            cmbRecipient.Location = new Point(56, 14);
            cmbRecipient.Name = "cmbRecipient";
            cmbRecipient.Size = new Size(170, 25);
            cmbRecipient.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblTo.Location = new Point(14, 18);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(39, 15);
            lblTo.TabIndex = 0;
            lblTo.Text = "Kime:";
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, statusUsersCount, statusMessageCount });
            statusStrip.Location = new Point(0, 616);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(960, 24);
            statusStrip.TabIndex = 3;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(130, 19);
            statusLabel.Text = "Durum: Bağlantı kesildi";
            // 
            // statusUsersCount
            // 
            statusUsersCount.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Right;
            statusUsersCount.Name = "statusUsersCount";
            statusUsersCount.Size = new Size(125, 19);
            statusUsersCount.Text = "Çevrimiçi Kullanıcı: 0";
            // 
            // statusMessageCount
            // 
            statusMessageCount.Name = "statusMessageCount";
            statusMessageCount.Size = new Size(90, 19);
            statusMessageCount.Text = "Mesaj Sayısı: 0";
            // 
            // ClientMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 640);
            Controls.Add(splitContainer);
            Controls.Add(panelBottom);
            Controls.Add(statusStrip);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(820, 500);
            Name = "ClientMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 ChatApp — İstemci Sohbet Uygulaması";
            FormClosing += ClientMainForm_FormClosing;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            grpChat.ResumeLayout(false);
            panelChatActions.ResumeLayout(false);
            grpUsers.ResumeLayout(false);
            panelUserTip.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelTop;
        private Label lblServerIp;
        private TextBox txtServerIp;
        private Label lblPort;
        private NumericUpDown numPort;
        private Label lblUsername;
        private TextBox txtUsername;
        private Button btnConnect;
        private Button btnDisconnect;
        private Label lblStatusBadge;
        private SplitContainer splitContainer;
        private GroupBox grpChat;
        private RichTextBox rtbChat;
        private Panel panelChatActions;
        private Button btnSaveChat;
        private Button btnClearChat;
        private GroupBox grpUsers;
        private ListBox lbUsers;
        private Panel panelUserTip;
        private Button btnWhisper;
        private Label lblWhisperTip;
        private Panel panelBottom;
        private Label lblTo;
        private ComboBox cmbRecipient;
        private TextBox txtMessage;
        private Button btnSend;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel statusUsersCount;
        private ToolStripStatusLabel statusMessageCount;
    }
}
