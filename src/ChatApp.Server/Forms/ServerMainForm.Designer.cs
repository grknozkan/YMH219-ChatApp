namespace ChatApp.Server.Forms
{
    partial class ServerMainForm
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
            btnStop = new Button();
            btnStart = new Button();
            numPort = new NumericUpDown();
            lblPort = new Label();
            splitContainer = new SplitContainer();
            grpClients = new GroupBox();
            lvClients = new ListView();
            colUsername = new ColumnHeader();
            colIp = new ColumnHeader();
            colPort = new ColumnHeader();
            colTime = new ColumnHeader();
            panelClientActions = new Panel();
            btnKick = new Button();
            grpLogs = new GroupBox();
            rtbLogs = new RichTextBox();
            panelLogActions = new Panel();
            btnClearLogs = new Button();
            panelBottom = new Panel();
            btnBroadcast = new Button();
            txtBroadcast = new TextBox();
            lblBroadcast = new Label();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusClientsCount = new ToolStripStatusLabel();
            statusServerInfo = new ToolStripStatusLabel();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            grpClients.SuspendLayout();
            panelClientActions.SuspendLayout();
            grpLogs.SuspendLayout();
            panelLogActions.SuspendLayout();
            panelBottom.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(240, 244, 248);
            panelTop.Controls.Add(lblStatusBadge);
            panelTop.Controls.Add(btnStop);
            panelTop.Controls.Add(btnStart);
            panelTop.Controls.Add(numPort);
            panelTop.Controls.Add(lblPort);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(12);
            panelTop.Size = new Size(980, 56);
            panelTop.TabIndex = 0;
            // 
            // lblStatusBadge
            // 
            lblStatusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatusBadge.BackColor = Color.FromArgb(255, 235, 235);
            lblStatusBadge.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblStatusBadge.ForeColor = Color.Crimson;
            lblStatusBadge.Location = new Point(810, 12);
            lblStatusBadge.Name = "lblStatusBadge";
            lblStatusBadge.Size = new Size(158, 32);
            lblStatusBadge.TabIndex = 4;
            lblStatusBadge.Text = "● DURDURULDU";
            lblStatusBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.IndianRed;
            btnStop.Enabled = false;
            btnStop.FlatAppearance.BorderSize = 0;
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnStop.ForeColor = Color.White;
            btnStop.Location = new Point(326, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(140, 32);
            btnStop.TabIndex = 3;
            btnStop.Text = "■ Sunucuyu Durdur";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.SeaGreen;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(176, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(140, 32);
            btnStart.TabIndex = 2;
            btnStart.Text = "▶ Sunucuyu Başlat";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // numPort
            // 
            numPort.Font = new Font("Segoe UI", 10F);
            numPort.Location = new Point(60, 15);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1024, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(100, 25);
            numPort.TabIndex = 1;
            numPort.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPort.Location = new Point(16, 19);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(37, 17);
            lblPort.TabIndex = 0;
            lblPort.Text = "Port:";
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 56);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(grpClients);
            splitContainer.Panel1.Padding = new Padding(10, 8, 5, 5);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(grpLogs);
            splitContainer.Panel2.Padding = new Padding(5, 8, 10, 5);
            splitContainer.Size = new Size(980, 520);
            splitContainer.SplitterDistance = 440;
            splitContainer.TabIndex = 1;
            // 
            // grpClients
            // 
            grpClients.Controls.Add(lvClients);
            grpClients.Controls.Add(panelClientActions);
            grpClients.Dock = DockStyle.Fill;
            grpClients.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpClients.Location = new Point(10, 8);
            grpClients.Name = "grpClients";
            grpClients.Padding = new Padding(8);
            grpClients.Size = new Size(425, 507);
            grpClients.TabIndex = 0;
            grpClients.TabStop = false;
            grpClients.Text = "Bağlı İstemciler (0)";
            // 
            // lvClients
            // 
            lvClients.Columns.AddRange(new ColumnHeader[] { colUsername, colIp, colPort, colTime });
            lvClients.Dock = DockStyle.Fill;
            lvClients.Font = new Font("Segoe UI", 9F);
            lvClients.FullRowSelect = true;
            lvClients.GridLines = true;
            lvClients.Location = new Point(8, 24);
            lvClients.MultiSelect = false;
            lvClients.Name = "lvClients";
            lvClients.Size = new Size(409, 437);
            lvClients.TabIndex = 0;
            lvClients.UseCompatibleStateImageBehavior = false;
            lvClients.View = View.Details;
            lvClients.SelectedIndexChanged += lvClients_SelectedIndexChanged;
            // 
            // colUsername
            // 
            colUsername.Text = "Kullanıcı Adı";
            colUsername.Width = 120;
            // 
            // colIp
            // 
            colIp.Text = "IP Adresi";
            colIp.Width = 110;
            // 
            // colPort
            // 
            colPort.Text = "Port";
            colPort.Width = 65;
            // 
            // colTime
            // 
            colTime.Text = "Giriş Saati";
            colTime.Width = 90;
            // 
            // panelClientActions
            // 
            panelClientActions.Controls.Add(btnKick);
            panelClientActions.Dock = DockStyle.Bottom;
            panelClientActions.Location = new Point(8, 461);
            panelClientActions.Name = "panelClientActions";
            panelClientActions.Size = new Size(409, 38);
            panelClientActions.TabIndex = 1;
            // 
            // btnKick
            // 
            btnKick.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKick.BackColor = Color.FromArgb(220, 53, 69);
            btnKick.Enabled = false;
            btnKick.FlatAppearance.BorderSize = 0;
            btnKick.FlatStyle = FlatStyle.Flat;
            btnKick.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnKick.ForeColor = Color.White;
            btnKick.Location = new Point(234, 5);
            btnKick.Name = "btnKick";
            btnKick.Size = new Size(172, 28);
            btnKick.TabIndex = 0;
            btnKick.Text = "⚠ Seçili İstemciyi At (Kick)";
            btnKick.UseVisualStyleBackColor = false;
            btnKick.Click += btnKick_Click;
            // 
            // grpLogs
            // 
            grpLogs.Controls.Add(rtbLogs);
            grpLogs.Controls.Add(panelLogActions);
            grpLogs.Dock = DockStyle.Fill;
            grpLogs.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpLogs.Location = new Point(5, 8);
            grpLogs.Name = "grpLogs";
            grpLogs.Padding = new Padding(8);
            grpLogs.Size = new Size(521, 507);
            grpLogs.TabIndex = 0;
            grpLogs.TabStop = false;
            grpLogs.Text = "Sunucu Olay & Sohbet Logları";
            // 
            // rtbLogs
            // 
            rtbLogs.BackColor = Color.FromArgb(24, 28, 36);
            rtbLogs.BorderStyle = BorderStyle.None;
            rtbLogs.Dock = DockStyle.Fill;
            rtbLogs.Font = new Font("Consolas", 9.5F);
            rtbLogs.ForeColor = Color.FromArgb(220, 225, 235);
            rtbLogs.Location = new Point(8, 24);
            rtbLogs.Name = "rtbLogs";
            rtbLogs.ReadOnly = true;
            rtbLogs.Size = new Size(505, 437);
            rtbLogs.TabIndex = 0;
            rtbLogs.Text = "";
            // 
            // panelLogActions
            // 
            panelLogActions.Controls.Add(btnClearLogs);
            panelLogActions.Dock = DockStyle.Bottom;
            panelLogActions.Location = new Point(8, 461);
            panelLogActions.Name = "panelLogActions";
            panelLogActions.Size = new Size(505, 38);
            panelLogActions.TabIndex = 1;
            // 
            // btnClearLogs
            // 
            btnClearLogs.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearLogs.BackColor = Color.FromArgb(235, 240, 245);
            btnClearLogs.FlatAppearance.BorderSize = 0;
            btnClearLogs.FlatStyle = FlatStyle.Flat;
            btnClearLogs.Font = new Font("Segoe UI", 8.5F);
            btnClearLogs.Location = new Point(385, 5);
            btnClearLogs.Name = "btnClearLogs";
            btnClearLogs.Size = new Size(117, 28);
            btnClearLogs.TabIndex = 0;
            btnClearLogs.Text = "🗑 Logları Temizle";
            btnClearLogs.UseVisualStyleBackColor = false;
            btnClearLogs.Click += btnClearLogs_Click;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.FromArgb(245, 247, 250);
            panelBottom.Controls.Add(btnBroadcast);
            panelBottom.Controls.Add(txtBroadcast);
            panelBottom.Controls.Add(lblBroadcast);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 576);
            panelBottom.Name = "panelBottom";
            panelBottom.Padding = new Padding(12, 8, 12, 8);
            panelBottom.Size = new Size(980, 48);
            panelBottom.TabIndex = 2;
            // 
            // btnBroadcast
            // 
            btnBroadcast.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBroadcast.BackColor = Color.FromArgb(0, 122, 255);
            btnBroadcast.Enabled = false;
            btnBroadcast.FlatAppearance.BorderSize = 0;
            btnBroadcast.FlatStyle = FlatStyle.Flat;
            btnBroadcast.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnBroadcast.ForeColor = Color.White;
            btnBroadcast.Location = new Point(845, 8);
            btnBroadcast.Name = "btnBroadcast";
            btnBroadcast.Size = new Size(123, 30);
            btnBroadcast.TabIndex = 2;
            btnBroadcast.Text = "📢 Duyuru Gönder";
            btnBroadcast.UseVisualStyleBackColor = false;
            btnBroadcast.Click += btnBroadcast_Click;
            // 
            // txtBroadcast
            // 
            txtBroadcast.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBroadcast.Font = new Font("Segoe UI", 9.5F);
            txtBroadcast.Location = new Point(148, 11);
            txtBroadcast.Name = "txtBroadcast";
            txtBroadcast.PlaceholderText = "Tüm bağlı istemcilere sunucu yöneticisi duyurusu göndermek için yazın...";
            txtBroadcast.Size = new Size(688, 24);
            txtBroadcast.TabIndex = 1;
            txtBroadcast.KeyDown += txtBroadcast_KeyDown;
            // 
            // lblBroadcast
            // 
            lblBroadcast.AutoSize = true;
            lblBroadcast.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblBroadcast.Location = new Point(14, 15);
            lblBroadcast.Name = "lblBroadcast";
            lblBroadcast.Size = new Size(122, 15);
            lblBroadcast.TabIndex = 0;
            lblBroadcast.Text = "Yönetici Genel Bildirimi:";
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel, statusClientsCount, statusServerInfo });
            statusStrip.Location = new Point(0, 624);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(980, 24);
            statusStrip.TabIndex = 3;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(82, 19);
            statusLabel.Text = "Durum: Kapalı";
            // 
            // statusClientsCount
            // 
            statusClientsCount.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Right;
            statusClientsCount.Name = "statusClientsCount";
            statusClientsCount.Size = new Size(116, 19);
            statusClientsCount.Text = "Bağlı İstemci Sayısı: 0";
            // 
            // statusServerInfo
            // 
            statusServerInfo.Name = "statusServerInfo";
            statusServerInfo.Size = new Size(140, 19);
            statusServerInfo.Text = "Yerel Uç Nokta: 0.0.0.0:5000";
            // 
            // ServerMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 648);
            Controls.Add(splitContainer);
            Controls.Add(panelBottom);
            Controls.Add(statusStrip);
            Controls.Add(panelTop);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(800, 500);
            Name = "ServerMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 ChatApp — Sunucu Yönetim Paneli";
            FormClosing += ServerMainForm_FormClosing;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            grpClients.ResumeLayout(false);
            panelClientActions.ResumeLayout(false);
            grpLogs.ResumeLayout(false);
            panelLogActions.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelTop;
        private Label lblPort;
        private NumericUpDown numPort;
        private Button btnStart;
        private Button btnStop;
        private Label lblStatusBadge;
        private SplitContainer splitContainer;
        private GroupBox grpClients;
        private ListView lvClients;
        private ColumnHeader colUsername;
        private ColumnHeader colIp;
        private ColumnHeader colPort;
        private ColumnHeader colTime;
        private Panel panelClientActions;
        private Button btnKick;
        private GroupBox grpLogs;
        private RichTextBox rtbLogs;
        private Panel panelLogActions;
        private Button btnClearLogs;
        private Panel panelBottom;
        private Label lblBroadcast;
        private TextBox txtBroadcast;
        private Button btnBroadcast;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel statusClientsCount;
        private ToolStripStatusLabel statusServerInfo;
    }
}
