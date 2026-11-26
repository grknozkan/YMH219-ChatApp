using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ChatApp.Client.Network;
using ChatApp.Common.Enums;
using ChatApp.Common.Models;

namespace ChatApp.Client.Forms
{
    public partial class ClientMainForm : Form
    {
        private readonly ChatClient _client;
        private const string EveryoneOption = "Herkes (Genel Oda)";
        private int _totalMessageCount = 0;

        public ClientMainForm()
        {
            InitializeComponent();
            _client = new ChatClient();

            // Ağ olaylarını dinleme
            _client.OnMessageReceived += Client_OnMessageReceived;
            _client.OnUserListUpdated += Client_OnUserListUpdated;
            _client.OnConnectionStateChanged += Client_OnConnectionStateChanged;
            _client.OnErrorOccurred += Client_OnErrorOccurred;
            _client.OnKicked += Client_OnKicked;

            // Başlangıç alıcı listesi
            cmbRecipient.Items.Add(EveryoneOption);
            cmbRecipient.SelectedIndex = 0;

            // Rastgele varsayılan kullanıcı adı önerisi (örn: Ogrenci_42)
            txtUsername.Text = $"Kullanici_{new Random().Next(100, 999)}";
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string ip = txtServerIp.Text.Trim();
            int port = (int)numPort.Value;
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrWhiteSpace(ip))
            {
                MessageBox.Show("Lütfen geçerli bir sunucu IP adresi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtServerIp.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username) || username.Length < 2)
            {
                MessageBox.Show("Kullanıcı adı en az 2 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            btnConnect.Enabled = false;
            statusLabel.Text = "Durum: Sunucuya bağlanılıyor...";

            bool success = await _client.ConnectAsync(ip, port, username);
            if (!success)
            {
                btnConnect.Enabled = true;
            }
        }

        private async void btnDisconnect_Click(object sender, EventArgs e)
        {
            btnDisconnect.Enabled = false;
            await _client.DisconnectAsync();
        }

        private void Client_OnConnectionStateChanged(bool isConnected, string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<bool, string>(Client_OnConnectionStateChanged), isConnected, message);
                return;
            }

            btnConnect.Enabled = !isConnected;
            btnDisconnect.Enabled = isConnected;
            txtServerIp.Enabled = !isConnected;
            numPort.Enabled = !isConnected;
            txtUsername.Enabled = !isConnected;

            txtMessage.Enabled = isConnected;
            btnSend.Enabled = isConnected;
            cmbRecipient.Enabled = isConnected;

            if (isConnected)
            {
                lblStatusBadge.Text = "● BAĞLI";
                lblStatusBadge.ForeColor = Color.ForestGreen;
                lblStatusBadge.BackColor = Color.FromArgb(235, 250, 235);
                statusLabel.Text = $"Durum: Bağlandı ({_client.Username} @ {_client.ServerIp}:{_client.ServerPort})";

                AppendFormattedMessage(new ChatMessage("SİSTEM", message, MessageType.System));
                txtMessage.Focus();
            }
            else
            {
                lblStatusBadge.Text = "● ÇEVRİMDIŞI";
                lblStatusBadge.ForeColor = Color.Crimson;
                lblStatusBadge.BackColor = Color.FromArgb(255, 235, 235);
                statusLabel.Text = "Durum: Bağlantı kesildi.";

                lbUsers.Items.Clear();
                grpUsers.Text = "Çevrimiçi Kullanıcılar (0)";
                statusUsersCount.Text = "Çevrimiçi Kullanıcı: 0";

                cmbRecipient.Items.Clear();
                cmbRecipient.Items.Add(EveryoneOption);
                cmbRecipient.SelectedIndex = 0;

                AppendFormattedMessage(new ChatMessage("SİSTEM", message, MessageType.System));
            }
        }

        private void Client_OnUserListUpdated(List<string> users)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<List<string>>(Client_OnUserListUpdated), users);
                return;
            }

            string previousRecipient = cmbRecipient.SelectedItem?.ToString() ?? EveryoneOption;

            lbUsers.BeginUpdate();
            lbUsers.Items.Clear();

            cmbRecipient.BeginUpdate();
            cmbRecipient.Items.Clear();
            cmbRecipient.Items.Add(EveryoneOption);

            foreach (var user in users)
            {
                string display = string.Equals(user, _client.Username, StringComparison.OrdinalIgnoreCase)
                    ? $"{user} (Sen)"
                    : user;

                lbUsers.Items.Add(display);

                // Kendimizi alıcı listesine eklemeyelim
                if (!string.Equals(user, _client.Username, StringComparison.OrdinalIgnoreCase))
                {
                    cmbRecipient.Items.Add(user);
                }
            }

            lbUsers.EndUpdate();
            cmbRecipient.EndUpdate();

            // Önceki seçimi koru veya varsayılana dön
            int selectedIdx = cmbRecipient.Items.IndexOf(previousRecipient);
            cmbRecipient.SelectedIndex = selectedIdx >= 0 ? selectedIdx : 0;

            int count = users.Count;
            grpUsers.Text = $"Çevrimiçi Kullanıcılar ({count})";
            statusUsersCount.Text = $"Çevrimiçi Kullanıcı: {count}";
        }

        private void Client_OnMessageReceived(ChatMessage message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<ChatMessage>(Client_OnMessageReceived), message);
                return;
            }

            AppendFormattedMessage(message);
        }

        private void AppendFormattedMessage(ChatMessage msg)
        {
            _totalMessageCount++;
            statusMessageCount.Text = $"Mesaj Sayısı: {_totalMessageCount}";

            string time = msg.Timestamp.ToString("HH:mm:ss");

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;

            // Zaman damgası (Gri)
            rtbChat.SelectionColor = Color.FromArgb(120, 130, 140);
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
            rtbChat.AppendText($"[{time}] ");

            switch (msg.Type)
            {
                case MessageType.Whisper:
                    // Özel mesaj mor/eflatun
                    rtbChat.SelectionColor = Color.FromArgb(142, 68, 173);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"[ÖZEL] {msg.Sender} -> {msg.Receiver}: ");

                    rtbChat.SelectionColor = Color.FromArgb(108, 92, 231);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Italic);
                    rtbChat.AppendText(msg.Content + Environment.NewLine);
                    break;

                case MessageType.System:
                    // Sistem mesajı koyu yeşil
                    rtbChat.SelectionColor = Color.FromArgb(46, 125, 50);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"[SİSTEM] {msg.Content}" + Environment.NewLine);
                    break;

                case MessageType.Info:
                    // Bilgi/Duyuru turuncu/altın
                    rtbChat.SelectionColor = Color.FromArgb(230, 126, 34);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"{msg.Sender}: {msg.Content}" + Environment.NewLine);
                    break;

                case MessageType.Error:
                    // Hata mesajı kırmızı
                    rtbChat.SelectionColor = Color.Crimson;
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"[HATA] {msg.Content}" + Environment.NewLine);
                    break;

                default:
                    // Normal oda mesajı
                    bool isSelf = string.Equals(msg.Sender, _client.Username, StringComparison.OrdinalIgnoreCase);
                    rtbChat.SelectionColor = isSelf ? Color.FromArgb(0, 102, 204) : Color.FromArgb(33, 37, 41);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
                    rtbChat.AppendText($"{msg.Sender}: ");

                    rtbChat.SelectionColor = Color.FromArgb(33, 37, 41);
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
                    rtbChat.AppendText(msg.Content + Environment.NewLine);
                    break;
            }

            rtbChat.SelectionColor = rtbChat.ForeColor;
            rtbChat.ScrollToCaret();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string rawText = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(rawText) || !_client.IsConnected) return;

            // Komut desteği: /msg <kullanici> <mesaj> veya /w <kullanici> <mesaj>
            if (rawText.StartsWith("/msg ", StringComparison.OrdinalIgnoreCase) ||
                rawText.StartsWith("/w ", StringComparison.OrdinalIgnoreCase))
            {
                string[] parts = rawText.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 3)
                {
                    string target = parts[1];
                    string message = parts[2];
                    await _client.SendPrivateMessageAsync(target, message);
                    txtMessage.Clear();
                    return;
                }
            }

            // Arayüzdeki seçim kontrolü
            string selectedRecipient = cmbRecipient.SelectedItem?.ToString() ?? EveryoneOption;

            if (selectedRecipient == EveryoneOption)
            {
                // Herkese açık mesaj
                await _client.SendBroadcastMessageAsync(rawText);
            }
            else
            {
                // Seçili kullanıcıya özel mesaj
                await _client.SendPrivateMessageAsync(selectedRecipient, rawText);
            }

            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }

        private void Client_OnErrorOccurred(string error)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Client_OnErrorOccurred), error);
                return;
            }

            MessageBox.Show(error, "Bağlantı / Ağ Bildirimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            AppendFormattedMessage(new ChatMessage("SİSTEM", error, MessageType.Error));
        }

        private void Client_OnKicked(string reason)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(Client_OnKicked), reason);
                return;
            }

            MessageBox.Show(
                $"Sunucu yöneticisi tarafından sohbetten atıldınız.\n\nSebep: {reason}",
                "Bağlantı Sonlandırıldı (Kick)",
                MessageBoxButtons.OK,
                MessageBoxIcon.Stop);
        }

        private void lbUsers_DoubleClick(object sender, EventArgs e)
        {
            SelectUserForWhisper();
        }

        private void btnWhisper_Click(object sender, EventArgs e)
        {
            SelectUserForWhisper();
        }

        private void SelectUserForWhisper()
        {
            if (lbUsers.SelectedItem == null) return;

            string selected = lbUsers.SelectedItem.ToString()!;
            // "(Sen)" ekini temizle
            selected = selected.Replace(" (Sen)", "").Trim();

            if (string.Equals(selected, _client.Username, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Kendinize özel mesaj gönderemezsiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int idx = cmbRecipient.Items.IndexOf(selected);
            if (idx >= 0)
            {
                cmbRecipient.SelectedIndex = idx;
                txtMessage.Focus();
            }
        }

        private void btnSaveChat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbChat.Text))
            {
                MessageBox.Show("Kaydedilecek mesaj geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Sohbet Geçmişini Metin Dosyası Olarak Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"SohbetGecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(sfd.FileName, rtbChat.Text, System.Text.Encoding.UTF8);
                    MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi:\n" + sfd.FileName, "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearChat_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
            _totalMessageCount = 0;
            statusMessageCount.Text = "Mesaj Sayısı: 0";
        }

        private async void ClientMainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_client.IsConnected)
            {
                await _client.DisconnectAsync();
            }
        }
    }
}
