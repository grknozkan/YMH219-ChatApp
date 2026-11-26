using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ChatApp.Common.Models;
using ChatApp.Server.Network;

namespace ChatApp.Server.Forms
{
    public partial class ServerMainForm : Form
    {
        private readonly ChatServer _server;

        public ServerMainForm()
        {
            InitializeComponent();
            _server = new ChatServer();

            // Sunucu olaylarını dinleme
            _server.OnLog += Server_OnLog;
            _server.OnClientConnected += Server_OnClientConnected;
            _server.OnClientDisconnected += Server_OnClientDisconnected;
            _server.OnServerStateChanged += Server_OnServerStateChanged;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            int port = (int)numPort.Value;
            try
            {
                btnStart.Enabled = false;
                await _server.StartAsync(port);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Sunucu başlatılamadı!\n\nHata: {ex.Message}\n\nLütfen port numarasını ({port}) başka bir uygulamanın kullanmadığından emin olun.",
                    "Sunucu Başlatma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnStart.Enabled = true;
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                _server.Stop();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu durdurulurken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Server_OnServerStateChanged(bool isRunning)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<bool>(Server_OnServerStateChanged), isRunning);
                return;
            }

            btnStart.Enabled = !isRunning;
            btnStop.Enabled = isRunning;
            numPort.Enabled = !isRunning;
            btnBroadcast.Enabled = isRunning;

            if (isRunning)
            {
                lblStatusBadge.Text = "● ÇALIŞIYOR";
                lblStatusBadge.ForeColor = Color.ForestGreen;
                lblStatusBadge.BackColor = Color.FromArgb(235, 250, 235);

                statusLabel.Text = "Durum: Dinleniyor";
                statusServerInfo.Text = $"Yerel Uç Nokta: 0.0.0.0:{_server.Port}";
            }
            else
            {
                lblStatusBadge.Text = "● DURDURULDU";
                lblStatusBadge.ForeColor = Color.Crimson;
                lblStatusBadge.BackColor = Color.FromArgb(255, 235, 235);

                statusLabel.Text = "Durum: Kapalı";
                statusClientsCount.Text = "Bağlı İstemci Sayısı: 0";
                lvClients.Items.Clear();
                grpClients.Text = "Bağlı İstemciler (0)";
                btnKick.Enabled = false;
            }
        }

        private void Server_OnClientConnected(ClientInfo client)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<ClientInfo>(Server_OnClientConnected), client);
                return;
            }

            var item = new ListViewItem(client.Username) { Tag = client };
            item.SubItems.Add(client.IpAddress);
            item.SubItems.Add(client.Port.ToString());
            item.SubItems.Add(client.ConnectedAt.ToString("HH:mm:ss"));

            lvClients.Items.Add(item);
            UpdateClientCountUI();
        }

        private void Server_OnClientDisconnected(ClientInfo client)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<ClientInfo>(Server_OnClientDisconnected), client);
                return;
            }

            for (int i = lvClients.Items.Count - 1; i >= 0; i--)
            {
                if (lvClients.Items[i].Tag is ClientInfo info &&
                    string.Equals(info.Username, client.Username, StringComparison.OrdinalIgnoreCase))
                {
                    lvClients.Items.RemoveAt(i);
                    break;
                }
            }

            UpdateClientCountUI();
            btnKick.Enabled = lvClients.SelectedItems.Count > 0;
        }

        private void UpdateClientCountUI()
        {
            int count = lvClients.Items.Count;
            grpClients.Text = $"Bağlı İstemciler ({count})";
            statusClientsCount.Text = $"Bağlı İstemci Sayısı: {count}";
        }

        private void Server_OnLog(string formattedLog, string level)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string, string>(Server_OnLog), formattedLog, level);
                return;
            }

            Color logColor = level switch
            {
                "ERROR" => Color.FromArgb(255, 100, 100),
                "WARN" => Color.FromArgb(255, 185, 80),
                "CONNECT" => Color.FromArgb(80, 220, 120),
                "DISCONNECT" => Color.FromArgb(255, 120, 120),
                "MSG" => Color.FromArgb(100, 190, 255),
                "WHISPER" => Color.FromArgb(215, 130, 255),
                "NOTICE" => Color.FromArgb(255, 215, 0),
                _ => Color.FromArgb(210, 220, 230)
            };

            rtbLogs.SelectionStart = rtbLogs.TextLength;
            rtbLogs.SelectionLength = 0;
            rtbLogs.SelectionColor = logColor;
            rtbLogs.AppendText(formattedLog + Environment.NewLine);
            rtbLogs.SelectionColor = rtbLogs.ForeColor;
            rtbLogs.ScrollToCaret();
        }

        private async void btnKick_Click(object sender, EventArgs e)
        {
            if (lvClients.SelectedItems.Count == 0) return;

            var selectedItem = lvClients.SelectedItems[0];
            string username = selectedItem.Text;

            var result = MessageBox.Show(
                $"'{username}' kullanıcısının sunucu bağlantısını kesmek istediğinize emin misiniz?",
                "İstemciyi At (Kick)",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool kicked = await _server.KickClientAsync(username);
                if (!kicked)
                {
                    MessageBox.Show("İstemci bulunamadı veya zaten ayrıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private async void btnBroadcast_Click(object sender, EventArgs e)
        {
            string notice = txtBroadcast.Text.Trim();
            if (string.IsNullOrEmpty(notice)) return;

            await _server.BroadcastServerNoticeAsync(notice);
            txtBroadcast.Clear();
        }

        private void txtBroadcast_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBroadcast.PerformClick();
            }
        }

        private void btnClearLogs_Click(object sender, EventArgs e)
        {
            rtbLogs.Clear();
        }

        private void lvClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnKick.Enabled = _server.IsRunning && lvClients.SelectedItems.Count > 0;
        }

        private void ServerMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_server.IsRunning)
            {
                _server.Stop();
            }
        }
    }
}
