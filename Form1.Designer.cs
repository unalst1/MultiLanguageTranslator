namespace MultiLanguageTranslator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Ana kontroller
        private System.Windows.Forms.ComboBox comboBoxSourceLang;
        private System.Windows.Forms.ComboBox comboBoxTargetLang;
        private System.Windows.Forms.TextBox textBoxSource;
        private System.Windows.Forms.TextBox textBoxTranslated;
        private System.Windows.Forms.Button btnTranslate;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSpeakSource;
        private System.Windows.Forms.Button btnSpeakTranslated;
        private System.Windows.Forms.Button btnSettings;

        // Labels
        private System.Windows.Forms.Label labelAppLanguage;
        private System.Windows.Forms.Label labelSourceLang;
        private System.Windows.Forms.Label labelTargetLang;
        private System.Windows.Forms.Label labelSourceText;
        private System.Windows.Forms.Label labelTranslatedText;

        // Uygulama dili
        private System.Windows.Forms.ComboBox comboBoxAppLanguage;

        // Panel ve diğer kontroller
        private System.Windows.Forms.Panel panelHistory;
        private System.Windows.Forms.DataGridView dataGridViewHistory;
        private System.Windows.Forms.Button btnCloseHistory;
        private System.Windows.Forms.Button btnClearHistory;

        private System.Windows.Forms.Panel panelSettings;
        private System.Windows.Forms.CheckBox checkBoxSaveHistory;
        private System.Windows.Forms.CheckBox checkBoxEnableSpeech;
        private System.Windows.Forms.CheckBox checkBoxAutoTranslate;
        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.Button btnCloseSettings;
        private System.Windows.Forms.Label labelSettings;
        private System.Windows.Forms.Label labelMaxHistory;
        private System.Windows.Forms.NumericUpDown numericUpDownMaxHistory;

        // Status bar
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;

        // Timer
        private System.Windows.Forms.Timer timerAutoTranslate;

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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            // Ana kontrolleri oluştur
            this.comboBoxAppLanguage = new System.Windows.Forms.ComboBox();
            this.labelAppLanguage = new System.Windows.Forms.Label();
            this.labelSourceLang = new System.Windows.Forms.Label();
            this.comboBoxSourceLang = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.labelTargetLang = new System.Windows.Forms.Label();
            this.comboBoxTargetLang = new System.Windows.Forms.ComboBox();
            this.labelSourceText = new System.Windows.Forms.Label();
            this.textBoxSource = new System.Windows.Forms.TextBox();
            this.btnTranslate = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSpeakSource = new System.Windows.Forms.Button();
            this.labelTranslatedText = new System.Windows.Forms.Label();
            this.textBoxTranslated = new System.Windows.Forms.TextBox();
            this.btnSpeakTranslated = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
            this.timerAutoTranslate = new System.Windows.Forms.Timer(this.components);
            this.panelHistory = new System.Windows.Forms.Panel();
            this.dataGridViewHistory = new System.Windows.Forms.DataGridView();
            this.btnCloseHistory = new System.Windows.Forms.Button();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.panelSettings = new System.Windows.Forms.Panel();
            this.numericUpDownMaxHistory = new System.Windows.Forms.NumericUpDown();
            this.labelMaxHistory = new System.Windows.Forms.Label();
            this.btnCloseSettings = new System.Windows.Forms.Button();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.checkBoxAutoTranslate = new System.Windows.Forms.CheckBox();
            this.checkBoxEnableSpeech = new System.Windows.Forms.CheckBox();
            this.checkBoxSaveHistory = new System.Windows.Forms.CheckBox();
            this.labelSettings = new System.Windows.Forms.Label();

            // Form özellikleri
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Text = "Çoklu Dil Çevirisi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(600, 500);

            // Uygulama Dili Combobox
            this.comboBoxAppLanguage.Location = new System.Drawing.Point(120, 20);
            this.comboBoxAppLanguage.Size = new System.Drawing.Size(150, 25);
            this.comboBoxAppLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Uygulama Dili Label
            this.labelAppLanguage.Location = new System.Drawing.Point(20, 20);
            this.labelAppLanguage.Size = new System.Drawing.Size(100, 25);
            this.labelAppLanguage.Text = "Uygulama Dili:";

            // Kaynak Dil Combobox
            this.comboBoxSourceLang.Location = new System.Drawing.Point(120, 60);
            this.comboBoxSourceLang.Size = new System.Drawing.Size(200, 25);
            this.comboBoxSourceLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Kaynak Dil Label
            this.labelSourceLang.Location = new System.Drawing.Point(20, 60);
            this.labelSourceLang.Size = new System.Drawing.Size(100, 25);
            this.labelSourceLang.Text = "Kaynak Dil:";

            // Swap Butonu
            this.btnSwap.Location = new System.Drawing.Point(330, 60);
            this.btnSwap.Size = new System.Drawing.Size(40, 25);
            this.btnSwap.Text = "↔";
            this.btnSwap.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.btnSwap.BackColor = System.Drawing.Color.LightBlue;

            // Hedef Dil Label
            this.labelTargetLang.Location = new System.Drawing.Point(380, 60);
            this.labelTargetLang.Size = new System.Drawing.Size(100, 25);
            this.labelTargetLang.Text = "Hedef Dil:";

            // Hedef Dil Combobox
            this.comboBoxTargetLang.Location = new System.Drawing.Point(480, 60);
            this.comboBoxTargetLang.Size = new System.Drawing.Size(200, 25);
            this.comboBoxTargetLang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Kaynak Metin Label
            this.labelSourceText.Location = new System.Drawing.Point(20, 100);
            this.labelSourceText.Size = new System.Drawing.Size(150, 25);
            this.labelSourceText.Text = "Çevrilecek Metin:";

            // Kaynak Metin Textbox
            this.textBoxSource.Location = new System.Drawing.Point(20, 130);
            this.textBoxSource.Size = new System.Drawing.Size(760, 150);
            this.textBoxSource.Multiline = true;
            this.textBoxSource.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxSource.Font = new System.Drawing.Font("Arial", 10);

            // Konuşma Butonları
            this.btnSpeakSource.Location = new System.Drawing.Point(690, 100);
            this.btnSpeakSource.Size = new System.Drawing.Size(90, 25);
            this.btnSpeakSource.Text = "▶";
            this.btnSpeakSource.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.btnSpeakSource.BackColor = System.Drawing.Color.LightGreen;

            // Çeviri Butonu
            this.btnTranslate.Location = new System.Drawing.Point(300, 290);
            this.btnTranslate.Size = new System.Drawing.Size(100, 40);
            this.btnTranslate.Text = "Çevir";
            this.btnTranslate.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.btnTranslate.BackColor = System.Drawing.Color.SkyBlue;

            // Geçmiş Butonu
            this.btnHistory.Location = new System.Drawing.Point(410, 290);
            this.btnHistory.Size = new System.Drawing.Size(100, 40);
            this.btnHistory.Text = "Geçmiş";
            this.btnHistory.Font = new System.Drawing.Font("Arial", 10);
            this.btnHistory.BackColor = System.Drawing.Color.LightYellow;

            // Temizle Butonu
            this.btnClear.Location = new System.Drawing.Point(520, 290);
            this.btnClear.Size = new System.Drawing.Size(100, 40);
            this.btnClear.Text = "Temizle";
            this.btnClear.Font = new System.Drawing.Font("Arial", 10);
            this.btnClear.BackColor = System.Drawing.Color.LightCoral;

            // Çevrilen Metin Label
            this.labelTranslatedText.Location = new System.Drawing.Point(20, 340);
            this.labelTranslatedText.Size = new System.Drawing.Size(150, 25);
            this.labelTranslatedText.Text = "Çevrilen Metin:";

            // Çevrilen Metin Textbox
            this.textBoxTranslated.Location = new System.Drawing.Point(20, 370);
            this.textBoxTranslated.Size = new System.Drawing.Size(760, 150);
            this.textBoxTranslated.Multiline = true;
            this.textBoxTranslated.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxTranslated.Font = new System.Drawing.Font("Arial", 10);
            this.textBoxTranslated.ReadOnly = true;
            this.textBoxTranslated.BackColor = System.Drawing.Color.WhiteSmoke;

            // Çevrilen Metin Konuşma Butonu
            this.btnSpeakTranslated.Location = new System.Drawing.Point(690, 340);
            this.btnSpeakTranslated.Size = new System.Drawing.Size(90, 25);
            this.btnSpeakTranslated.Text = "▶";
            this.btnSpeakTranslated.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            this.btnSpeakTranslated.BackColor = System.Drawing.Color.LightGreen;

            // Ayarlar Butonu
            this.btnSettings.Location = new System.Drawing.Point(690, 20);
            this.btnSettings.Size = new System.Drawing.Size(90, 25);
            this.btnSettings.Text = "⚙";
            this.btnSettings.Font = new System.Drawing.Font("Arial", 12);

            // Status Strip
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripStatusLabel1,
                this.toolStripProgressBar1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Size = new System.Drawing.Size(800, 22);

            this.toolStripStatusLabel1.Text = "Hazır";
            this.toolStripProgressBar1.Visible = false;
            this.toolStripProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee;

            // Tüm kontrolleri forma ekle
            this.Controls.Add(this.labelAppLanguage);
            this.Controls.Add(this.comboBoxAppLanguage);
            this.Controls.Add(this.labelSourceLang);
            this.Controls.Add(this.comboBoxSourceLang);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.labelTargetLang);
            this.Controls.Add(this.comboBoxTargetLang);
            this.Controls.Add(this.labelSourceText);
            this.Controls.Add(this.textBoxSource);
            this.Controls.Add(this.btnSpeakSource);
            this.Controls.Add(this.btnTranslate);
            this.Controls.Add(this.btnHistory);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.labelTranslatedText);
            this.Controls.Add(this.textBoxTranslated);
            this.Controls.Add(this.btnSpeakTranslated);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.statusStrip1);

            // Timer
            this.timerAutoTranslate.Interval = 1000;

            // Geçmiş Paneli (başlangıçta gizli)
            this.InitializeHistoryPanel();
            this.InitializeSettingsPanel();
        }

        private void InitializeHistoryPanel()
        {
            this.panelHistory = new System.Windows.Forms.Panel();
            this.panelHistory.Location = new System.Drawing.Point(100, 50);
            this.panelHistory.Size = new System.Drawing.Size(600, 400);
            this.panelHistory.BackColor = System.Drawing.Color.White;
            this.panelHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelHistory.Visible = false;

            this.dataGridViewHistory = new System.Windows.Forms.DataGridView();
            this.dataGridViewHistory.Location = new System.Drawing.Point(10, 40);
            this.dataGridViewHistory.Size = new System.Drawing.Size(580, 310);
            this.dataGridViewHistory.ReadOnly = true;
            this.dataGridViewHistory.AllowUserToAddRows = false;
            this.dataGridViewHistory.AllowUserToDeleteRows = false;
            this.dataGridViewHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            // Sütunları oluştur
            var colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFrom.HeaderText = "Kaynak";
            colFrom.Name = "colFrom";
            colFrom.FillWeight = 15;

            var colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTo.HeaderText = "Hedef";
            colTo.Name = "colTo";
            colTo.FillWeight = 15;

            var colOriginal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colOriginal.HeaderText = "Orijinal Metin";
            colOriginal.Name = "colOriginal";
            colOriginal.FillWeight = 30;

            var colTranslated = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colTranslated.HeaderText = "Çeviri";
            colTranslated.Name = "colTranslated";
            colTranslated.FillWeight = 30;

            var colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colDate.HeaderText = "Tarih";
            colDate.Name = "colDate";
            colDate.FillWeight = 20;

            var colDelete = new System.Windows.Forms.DataGridViewButtonColumn();
            colDelete.HeaderText = "Sil";
            colDelete.Name = "colDelete";
            colDelete.Text = "X";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.FillWeight = 5;

            this.dataGridViewHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                colFrom, colTo, colOriginal, colTranslated, colDate, colDelete});

            this.btnCloseHistory = new System.Windows.Forms.Button();
            this.btnCloseHistory.Location = new System.Drawing.Point(510, 360);
            this.btnCloseHistory.Size = new System.Drawing.Size(80, 30);
            this.btnCloseHistory.Text = "Kapat";

            this.btnClearHistory = new System.Windows.Forms.Button();
            this.btnClearHistory.Location = new System.Drawing.Point(420, 360);
            this.btnClearHistory.Size = new System.Drawing.Size(80, 30);
            this.btnClearHistory.Text = "Tümünü Temizle";
            this.btnClearHistory.BackColor = System.Drawing.Color.LightCoral;

            var lblHistoryTitle = new System.Windows.Forms.Label();
            lblHistoryTitle.Location = new System.Drawing.Point(10, 10);
            lblHistoryTitle.Size = new System.Drawing.Size(200, 25);
            lblHistoryTitle.Text = "Çeviri Geçmişi";
            lblHistoryTitle.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);

            this.panelHistory.Controls.Add(lblHistoryTitle);
            this.panelHistory.Controls.Add(this.dataGridViewHistory);
            this.panelHistory.Controls.Add(this.btnCloseHistory);
            this.panelHistory.Controls.Add(this.btnClearHistory);
            this.Controls.Add(this.panelHistory);
        }

        private void InitializeSettingsPanel()
        {
            this.panelSettings = new System.Windows.Forms.Panel();
            this.panelSettings.Location = new System.Drawing.Point(150, 100);
            this.panelSettings.Size = new System.Drawing.Size(500, 300);
            this.panelSettings.BackColor = System.Drawing.Color.White;
            this.panelSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSettings.Visible = false;

            this.labelSettings = new System.Windows.Forms.Label();
            this.labelSettings.Location = new System.Drawing.Point(20, 20);
            this.labelSettings.Size = new System.Drawing.Size(200, 30);
            this.labelSettings.Text = "Ayarlar";
            this.labelSettings.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);

            this.checkBoxSaveHistory = new System.Windows.Forms.CheckBox();
            this.checkBoxSaveHistory.Location = new System.Drawing.Point(40, 70);
            this.checkBoxSaveHistory.Size = new System.Drawing.Size(200, 25);
            this.checkBoxSaveHistory.Text = "Geçmişi Kaydet:";

            this.checkBoxEnableSpeech = new System.Windows.Forms.CheckBox();
            this.checkBoxEnableSpeech.Location = new System.Drawing.Point(40, 110);
            this.checkBoxEnableSpeech.Size = new System.Drawing.Size(200, 25);
            this.checkBoxEnableSpeech.Text = "Seslendirme:";

            this.checkBoxAutoTranslate = new System.Windows.Forms.CheckBox();
            this.checkBoxAutoTranslate.Location = new System.Drawing.Point(40, 150);
            this.checkBoxAutoTranslate.Size = new System.Drawing.Size(200, 25);
            this.checkBoxAutoTranslate.Text = "Otomatik Çeviri:";

            this.labelMaxHistory = new System.Windows.Forms.Label();
            this.labelMaxHistory.Location = new System.Drawing.Point(40, 190);
            this.labelMaxHistory.Size = new System.Drawing.Size(150, 25);
            this.labelMaxHistory.Text = "Maks. Geçmiş Kaydı:";

            this.numericUpDownMaxHistory = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownMaxHistory.Location = new System.Drawing.Point(200, 190);
            this.numericUpDownMaxHistory.Size = new System.Drawing.Size(80, 25);
            this.numericUpDownMaxHistory.Minimum = 10;
            this.numericUpDownMaxHistory.Maximum = 500;
            this.numericUpDownMaxHistory.Value = 50;

            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.btnSaveSettings.Location = new System.Drawing.Point(280, 240);
            this.btnSaveSettings.Size = new System.Drawing.Size(100, 40);
            this.btnSaveSettings.Text = "Kaydet";
            this.btnSaveSettings.BackColor = System.Drawing.Color.LightGreen;

            this.btnCloseSettings = new System.Windows.Forms.Button();
            this.btnCloseSettings.Location = new System.Drawing.Point(390, 240);
            this.btnCloseSettings.Size = new System.Drawing.Size(100, 40);
            this.btnCloseSettings.Text = "Kapat";

            this.panelSettings.Controls.Add(this.labelSettings);
            this.panelSettings.Controls.Add(this.checkBoxSaveHistory);
            this.panelSettings.Controls.Add(this.checkBoxEnableSpeech);
            this.panelSettings.Controls.Add(this.checkBoxAutoTranslate);
            this.panelSettings.Controls.Add(this.labelMaxHistory);
            this.panelSettings.Controls.Add((System.Windows.Forms.Control)this.numericUpDownMaxHistory);
            this.panelSettings.Controls.Add(this.btnSaveSettings);
            this.panelSettings.Controls.Add(this.btnCloseSettings);

            this.Controls.Add(this.panelSettings);
        }
    }
}