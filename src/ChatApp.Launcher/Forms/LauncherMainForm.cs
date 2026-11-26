using System;
using System.Drawing;
using System.Windows.Forms;
using ChatApp.Client.Forms;
using ChatApp.Server.Forms;

namespace ChatApp.Launcher.Forms
{
    public partial class LauncherMainForm : Form
    {
        public LauncherMainForm()
        {
            InitializeComponent();
        }

        private void btnOpenServer_Click(object sender, EventArgs e)
        {
            var serverForm = new ServerMainForm();
            serverForm.Show();
            statusLabel.Text = "Sunucu yönetim paneli açıldı.";
        }

        private void btnOpenClient_Click(object sender, EventArgs e)
        {
            var clientForm = new ClientMainForm();
            clientForm.Show();
            statusLabel.Text = "Yeni istemci sohbet penceresi açıldı.";
        }

        private void btnQuickDemo_Click(object sender, EventArgs e)
        {
            // 1 Sunucu ve 2 İstemciyi ekran düzeninde konumlandırarak açar
            var serverForm = new ServerMainForm();
            serverForm.StartPosition = FormStartPosition.Manual;
            serverForm.Location = new Point(50, 50);
            serverForm.Size = new Size(820, 520);
            serverForm.Show();

            var client1 = new ClientMainForm();
            client1.StartPosition = FormStartPosition.Manual;
            client1.Location = new Point(880, 50);
            client1.Size = new Size(720, 480);
            client1.Text = "ChatApp İstemci — Kullanici_A";
            client1.Show();

            var client2 = new ClientMainForm();
            client2.StartPosition = FormStartPosition.Manual;
            client2.Location = new Point(880, 540);
            client2.Size = new Size(720, 480);
            client2.Text = "ChatApp İstemci — Kullanici_B";
            client2.Show();

            statusLabel.Text = "Hızlı Demo Modu: 1 Sunucu ve 2 İstemci penceresi başlatıldı.";
        }
    }
}
