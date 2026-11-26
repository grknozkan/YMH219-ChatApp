namespace ChatApp.Launcher.Forms
{
    partial class LauncherMainForm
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
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            panelContent = new Panel();
            btnQuickDemo = new Button();
            btnOpenClient = new Button();
            btnOpenServer = new Button();
            grpInfo = new GroupBox();
            lblInfo = new Label();
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            panelHeader.SuspendLayout();
            panelContent.SuspendLayout();
            grpInfo.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(41, 128, 185);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(20);
            panelHeader.Size = new Size(620, 95);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(236, 240, 241);
            lblSubtitle.Location = new Point(22, 54);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(415, 17);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "YMH 219 Nesne Tabanlı Programlama · 5. Ödev İstemci-Sunucu Sistemi";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(307, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "YMH219 ChatApp Başlatıcı";
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(248, 249, 250);
            panelContent.Controls.Add(btnQuickDemo);
            panelContent.Controls.Add(btnOpenClient);
            panelContent.Controls.Add(btnOpenServer);
            panelContent.Controls.Add(grpInfo);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 95);
            panelContent.Name = "panelContent";
            panelContent.Padding = new Padding(25);
            panelContent.Size = new Size(620, 310);
            panelContent.TabIndex = 1;
            // 
            // btnQuickDemo
            // 
            btnQuickDemo.BackColor = Color.FromArgb(142, 68, 173);
            btnQuickDemo.FlatAppearance.BorderSize = 0;
            btnQuickDemo.FlatStyle = FlatStyle.Flat;
            btnQuickDemo.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnQuickDemo.ForeColor = Color.White;
            btnQuickDemo.Location = new Point(25, 127);
            btnQuickDemo.Name = "btnQuickDemo";
            btnQuickDemo.Size = new Size(570, 44);
            btnQuickDemo.TabIndex = 2;
            btnQuickDemo.Text = "⚡ Hızlı Test Modu (1 Sunucu + 2 İstemci Başlat)";
            btnQuickDemo.UseVisualStyleBackColor = false;
            btnQuickDemo.Click += btnQuickDemo_Click;
            // 
            // btnOpenClient
            // 
            btnOpenClient.BackColor = Color.FromArgb(39, 174, 96);
            btnOpenClient.FlatAppearance.BorderSize = 0;
            btnOpenClient.FlatStyle = FlatStyle.Flat;
            btnOpenClient.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnOpenClient.ForeColor = Color.White;
            btnOpenClient.Location = new Point(315, 68);
            btnOpenClient.Name = "btnOpenClient";
            btnOpenClient.Size = new Size(280, 45);
            btnOpenClient.TabIndex = 1;
            btnOpenClient.Text = "👤 Yeni İstemci Aç";
            btnOpenClient.UseVisualStyleBackColor = false;
            btnOpenClient.Click += btnOpenClient_Click;
            // 
            // btnOpenServer
            // 
            btnOpenServer.BackColor = Color.FromArgb(52, 152, 219);
            btnOpenServer.FlatAppearance.BorderSize = 0;
            btnOpenServer.FlatStyle = FlatStyle.Flat;
            btnOpenServer.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnOpenServer.ForeColor = Color.White;
            btnOpenServer.Location = new Point(25, 68);
            btnOpenServer.Name = "btnOpenServer";
            btnOpenServer.Size = new Size(280, 45);
            btnOpenServer.TabIndex = 0;
            btnOpenServer.Text = "🖥 Sunucu Panelini Aç";
            btnOpenServer.UseVisualStyleBackColor = false;
            btnOpenServer.Click += btnOpenServer_Click;
            // 
            // grpInfo
            // 
            grpInfo.Controls.Add(lblInfo);
            grpInfo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            grpInfo.Location = new Point(25, 185);
            grpInfo.Name = "grpInfo";
            grpInfo.Padding = new Padding(12);
            grpInfo.Size = new Size(570, 100);
            grpInfo.TabIndex = 3;
            grpInfo.TabStop = false;
            grpInfo.Text = "Ödev Özellikleri ve Test İpuçları";
            // 
            // lblInfo
            // 
            lblInfo.Dock = DockStyle.Fill;
            lblInfo.Font = new Font("Segoe UI", 8.5F);
            lblInfo.ForeColor = Color.FromArgb(60, 64, 70);
            lblInfo.Location = new Point(12, 28);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(546, 60);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "• TCP/IP üzerinden asenkron (async/await) soket haberleşmesi\r\n• Çoklu istemci desteği, genel oda sohbeti ve özel fısıltı (/msg <kişi> <metin>)\r\n• Sunucudan istemci yönetimi (Kick) ve yönetici genel duyuruları\r\n• Sohbet geçmişini .txt dosyası olarak dışa aktarma";
            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
            statusStrip.Location = new Point(0, 405);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(620, 22);
            statusStrip.TabIndex = 2;
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(330, 17);
            statusLabel.Text = "Durum: Hazır · ChatApp.Server ve ChatApp.Client bağımsız çalışabilir.";
            // 
            // LauncherMainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(620, 427);
            Controls.Add(panelContent);
            Controls.Add(statusStrip);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "LauncherMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 ChatApp — Başlatıcı Paneli";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContent.ResumeLayout(false);
            grpInfo.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel panelContent;
        private Button btnOpenServer;
        private Button btnOpenClient;
        private Button btnQuickDemo;
        private GroupBox grpInfo;
        private Label lblInfo;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
    }
}
