using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace EfeAcer.TelemetryPanel
{
    public partial class Form1 : Form
    {
        // Donanım Haberleşme
        private SerialPort serialPort;

        // UI Elemanları
        private ComboBox cmbPorts;
        private Button btnConnect;
        private Label lblStatus;
        private Label lblTempValue;
        private ProgressBar pbHumidity;
        private Label lblHumidityValue;
        private ProgressBar pbDistance;
        private Label lblDistanceValue;

        public Form1()
        {
            InitializeCustomUI();
            InitializeSerialPort();
        }

        private void InitializeSerialPort()
        {
            serialPort = new SerialPort();
            serialPort.BaudRate = 9600;
            serialPort.DataReceived += SerialPort_DataReceived;

            // Bilgisayara bağlı portları listele
            string[] ports = SerialPort.GetPortNames();
            cmbPorts.Items.AddRange(ports);
            if (ports.Length > 0) cmbPorts.SelectedIndex = 0;
        }

        // Asenkron Veri Yakalama (Embedded Systems -> Yüksek Seviye Yazılım)
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = serialPort.ReadLine().Trim();

                // Arayüz (UI) thread'ine güvenli erişim (Cross-thread operation)
                this.Invoke(new Action(() => ParseAndDisplayData(data)));
            }
            catch (Exception ex)
            {
                // Okuma hatalarını yoksay
            }
        }

        private void ParseAndDisplayData(string data)
        {
            // Örnek Gelen Veri: "ISI:24.5|NEM:45.0|MESAFE:120"
            string[] sensors = data.Split('|');

            foreach (string sensor in sensors)
            {
                string[] parts = sensor.Split(':');
                if (parts.Length == 2)
                {
                    string key = parts[0];
                    string value = parts[1];

                    // Virgül/Nokta formatını düzeltip sayıya çevirme
                    double numValue;
                    double.TryParse(value.Replace('.', ','), out numValue);

                    switch (key)
                    {
                        case "ISI":
                            lblTempValue.Text = $"{numValue:F1} °C";
                            break;
                        case "NEM":
                            lblHumidityValue.Text = $"% {numValue:F0}";
                            pbHumidity.Value = Math.Min((int)numValue, 100);
                            break;
                        case "MESAFE":
                            lblDistanceValue.Text = $"{numValue:F0} cm";
                            pbDistance.Value = Math.Min((int)numValue, 400); // Ultrasonik genelde max 400cm
                            break;
                    }
                }
            }
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (!serialPort.IsOpen)
            {
                if (cmbPorts.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir COM portu seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                serialPort.PortName = cmbPorts.SelectedItem.ToString();
                try
                {
                    serialPort.Open();
                    btnConnect.Text = "BAĞLANTIYI KES";
                    btnConnect.BackColor = Color.FromArgb(220, 53, 69); // Kırmızı
                    lblStatus.Text = "Durum: Bağlı (" + serialPort.PortName + ")";
                    lblStatus.ForeColor = Color.FromArgb(40, 167, 69);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı Hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                serialPort.Close();
                btnConnect.Text = "BAĞLAN";
                btnConnect.BackColor = Color.FromArgb(0, 122, 204); // Mavi
                lblStatus.Text = "Durum: Bekleniyor...";
                lblStatus.ForeColor = Color.Gray;
            }
        }

        // Kapatırken portu temizle
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
                serialPort.Close();
            base.OnFormClosing(e);
        }

        // Profesyonel ve Hizalı Tasarım Kodları (Dark Theme)
        private void InitializeCustomUI()
        {
            this.Text = "Donanım-Yazılım Entegrasyonu | Telemetri Paneli";
            this.Size = new Size(600, 400);
            this.BackColor = Color.FromArgb(30, 30, 30); // Koyu arka plan
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            Font headerFont = new Font("Segoe UI Semibold", 12F);
            Font valueFont = new Font("Segoe UI", 24F, FontStyle.Bold);
            Font defaultFont = new Font("Segoe UI", 10F);

            // Üst Kontrol Paneli (Bağlantı)
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(45, 45, 48) };

            cmbPorts = new ComboBox { Location = new Point(20, 18), Size = new Size(100, 30), Font = defaultFont, DropDownStyle = ComboBoxStyle.DropDownList };
            btnConnect = new Button { Location = new Point(130, 15), Size = new Size(150, 30), Text = "BAĞLAN", Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.FromArgb(0, 122, 204), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.Click += BtnConnect_Click;
            lblStatus = new Label { Location = new Point(290, 20), AutoSize = true, Text = "Durum: Bekleniyor...", ForeColor = Color.Gray, Font = defaultFont };

            pnlTop.Controls.Add(cmbPorts);
            pnlTop.Controls.Add(btnConnect);
            pnlTop.Controls.Add(lblStatus);
            this.Controls.Add(pnlTop);

            // --- KART 1: SICAKLIK ---
            Panel pnlTemp = CreateCard(20, 80, 170, 250, "Sıcaklık");
            lblTempValue = new Label { Text = "00.0 °C", Font = valueFont, ForeColor = Color.FromArgb(255, 152, 0), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            pnlTemp.Controls.Add(lblTempValue);
            this.Controls.Add(pnlTemp);

            // --- KART 2: NEM ---
            Panel pnlHum = CreateCard(205, 80, 170, 250, "Nem Oranı");
            lblHumidityValue = new Label { Text = "% 0", Font = valueFont, ForeColor = Color.FromArgb(3, 169, 244), Dock = DockStyle.Top, Height = 100, TextAlign = ContentAlignment.BottomCenter };
            pbHumidity = new ProgressBar { Location = new Point(20, 150), Size = new Size(130, 20), Maximum = 100, Style = ProgressBarStyle.Continuous };
            pnlHum.Controls.Add(lblHumidityValue);
            pnlHum.Controls.Add(pbHumidity);
            this.Controls.Add(pnlHum);

            // --- KART 3: MESAFE ---
            Panel pnlDist = CreateCard(390, 80, 170, 250, "Mesafe (Radar)");
            lblDistanceValue = new Label { Text = "0 cm", Font = valueFont, ForeColor = Color.FromArgb(76, 175, 80), Dock = DockStyle.Top, Height = 100, TextAlign = ContentAlignment.BottomCenter };
            pbDistance = new ProgressBar { Location = new Point(20, 150), Size = new Size(130, 20), Maximum = 400, Style = ProgressBarStyle.Continuous };
            pnlDist.Controls.Add(lblDistanceValue);
            pnlDist.Controls.Add(pbDistance);
            this.Controls.Add(pnlDist);
        }

        // Tasarım tekrarını önleyen yardımcı metod (Kart Tasarımı)
        private Panel CreateCard(int x, int y, int width, int height, string title)
        {
            Panel card = new Panel { Location = new Point(x, y), Size = new Size(width, height), BackColor = Color.FromArgb(45, 45, 48) };
            Label lblTitle = new Label { Text = title, Font = new Font("Segoe UI Semibold", 12F), ForeColor = Color.LightGray, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 40 };
            card.Controls.Add(lblTitle);
            return card;
        }
    }
}