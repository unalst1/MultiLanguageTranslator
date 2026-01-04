using Newtonsoft.Json;          // Newtonsoft.Json paketini NuGet'ten yükleyin
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Speech.Synthesis;  // System.Speech referansını ekleyin
using System.Windows.Forms;

namespace MultiLanguageTranslator
{
    public partial class Form1 : Form
    {
        // JSON sınıfları
        public class AppSettings
        {
            public bool SaveHistory { get; set; }
            public bool EnableSpeech { get; set; }
            public bool AutoTranslate { get; set; }
            public string LastSourceLanguage { get; set; }
            public string LastTargetLanguage { get; set; }
            public string LastAppLanguage { get; set; }
            public int MaxHistoryItems { get; set; }
        }

        public class LanguageFile
        {
            public string AppTitle { get; set; }
            public string AppLanguage { get; set; }
            public string SourceLanguage { get; set; }
            public string TargetLanguage { get; set; }
            public string TextToTranslate { get; set; }
            public string TranslatedText { get; set; }
            public string TranslateButton { get; set; }
            public string SwapButton { get; set; }
            public string HistoryButton { get; set; }
            public string ClearButton { get; set; }
            public string SpeakButton { get; set; }
            public string HistoryTitle { get; set; }
            public string From { get; set; }
            public string To { get; set; }
            public string OriginalText { get; set; }
            public string Translated { get; set; }
            public string DateTime { get; set; }
            public string Delete { get; set; }
            public string Close { get; set; }
            public string NoHistory { get; set; }
            public string ClearAll { get; set; }
            public string Settings { get; set; }
            public string SaveHistory { get; set; }
            public string EnableSpeech { get; set; }
            public string AutoTranslate { get; set; }
            public string Save { get; set; }
            public string Warning { get; set; }
            public string Info { get; set; }
            public string Error { get; set; }
            public string EnterTextWarning { get; set; }
            public string SameLanguageWarning { get; set; }
            public string TranslationNotFound { get; set; }
            public string HistoryCleared { get; set; }
            public string SettingsSaved { get; set; }
            public Dictionary<string, string> Languages { get; set; }
        }

        public class TranslationHistoryItem
        {
            public string SourceLanguage { get; set; }
            public string TargetLanguage { get; set; }
            public string OriginalText { get; set; }
            public string TranslatedText { get; set; }
            public DateTime TranslationDate { get; set; }
        }

        // Değişkenler
        private AppSettings settings;
        private LanguageFile currentLanguage;
        private List<TranslationHistoryItem> translationHistory;
        private SpeechSynthesizer speechSynthesizer;
        private Dictionary<string, string> languageCodes;
        private Dictionary<string, Dictionary<string, string>> translationDatabase;
        private string appLanguageCode = "tr";

        // Dosya yolları
        private readonly string appSettingsPath = "appsettings.json";
        private readonly string historyPath = "History/history.json";
        private readonly string languagesFolder = "Languages/";

        public Form1()
        {
            InitializeComponent();

            // Klasörleri oluştur
            Directory.CreateDirectory("Languages");
            Directory.CreateDirectory("History");

            // Değişkenleri başlat
            translationHistory = new List<TranslationHistoryItem>();
            speechSynthesizer = new SpeechSynthesizer();

            // Dil kodlarını başlat
            InitializeLanguageCodes();

            // Çeviri veritabanını başlat
            InitializeTranslationDatabase();

            // Ayarları yükle
            LoadSettings();

            // Dilleri combobox'lara yükle
            LoadLanguages();

            // Uygulama dilini ayarla
            LoadAppLanguage();

            // Geçmişi yükle
            LoadHistory();

            // Olay dinleyicilerini ekle
            InitializeEventHandlers();

            // Timer'ı başlat
            timerAutoTranslate.Tick += TimerAutoTranslate_Tick;

            // AutoTranslate ayarına göre timer'ı ayarla
            if (settings.AutoTranslate)
                timerAutoTranslate.Start();
        }

        private void InitializeLanguageCodes()
        {
            languageCodes = new Dictionary<string, string>
            {
                {"Turkish", "tr-TR"},
                {"English", "en-US"},
                {"German", "de-DE"},
                {"French", "fr-FR"},
                {"Spanish", "es-ES"},
                {"Arabic", "ar-SA"},
                {"Russian", "ru-RU"},
                {"Japanese", "ja-JP"},
                {"Chinese", "zh-CN"},
                {"Korean", "ko-KR"}
            };
        }

        private void InitializeTranslationDatabase()
        {
            translationDatabase = new Dictionary<string, Dictionary<string, string>>();

            // Türkçe -> Diğer diller
            var turkishTranslations = new Dictionary<string, string>
            {
                {"merhaba", "hello|hallo|bonjour|hola|مرحبا|привет|こんにちは|你好|안녕하세요"},
                {"teşekkürler", "thank you|danke|merci|gracias|شكرا|спасибо|ありがとう|谢谢|감사합니다"},
                {"evet", "yes|ja|oui|sí|نعم|да|はい|是|네"},
                {"hayır", "no|nein|non|no|لا|нет|いいえ|不|아니요"},
                {"günaydın", "good morning|guten morgen|bonjour|buenos días|صباح الخير|доброе утро|おはよう|早上好|안녕하세요"},
                {"akşam", "evening|abend|soir|tarde|مساء|вечер|夕方|晚上|저녁"},
                {"nasılsın", "how are you|wie geht es dir|comment allez-vous|cómo estás|كيف حالك|как дела|お元気ですか|你好吗|어떻게 지내세요"},
                {"iyiyim", "I'm fine|mir geht es gut|je vais bien|estoy bien|أنا بخير|я в порядке|元気です|我很好|저는 괜찮아요"},
                {"lütfen", "please|bitte|s'il vous plaît|por favor|من فضلك|пожалуйста|お願いします|请|부탁합니다"},
                {"hoşçakal", "goodbye|auf wiedersehen|au revoir|adiós|مع السلامة|до свидания|さようなら|再见|안녕히 가세요"}
            };

            // İngilizce -> Diğer diller
            var englishTranslations = new Dictionary<string, string>
            {
                {"hello", "merhaba|hallo|bonjour|hola|مرحبا|привет|こんにちは|你好|안녕하세요"},
                {"thank you", "teşekkürler|danke|merci|gracias|شكرا|спасибо|ありがとう|谢谢|감사합니다"},
                {"yes", "evet|ja|oui|sí|نعم|да|はい|是|네"},
                {"no", "hayır|nein|non|no|لا|нет|いいえ|不|아니요"},
                {"good morning", "günaydın|guten morgen|bonjour|buenos días|صباح الخير|доброе утро|おはよう|早上好|안녕하세요"},
                {"evening", "akşam|abend|soir|tarde|مساء|вечер|夕方|晚上|저녁"},
                {"how are you", "nasılsın|wie geht es dir|comment allez-vous|cómo estás|كيف حالك|как дела|お元気ですか|你好吗|어떻게 지내세요"},
                {"i'm fine", "iyiyim|mir geht es gut|je vais bien|estoy bien|أنا بخير|я в порядке|元気です|我很好|저는 괜찮아요"},
                {"please", "lütfen|bitte|s'il vous plaît|por favor|من فضلك|пожалуйста|お願いします|请|부탁합니다"},
                {"goodbye", "hoşçakal|auf wiedersehen|au revoir|adiós|مع السلامة|до свидания|さようなら|再见|안녕히 가세요"}
            };

            translationDatabase["Turkish"] = turkishTranslations;
            translationDatabase["English"] = englishTranslations;
            translationDatabase["German"] = new Dictionary<string, string>();
            translationDatabase["French"] = new Dictionary<string, string>();
            translationDatabase["Spanish"] = new Dictionary<string, string>();
            translationDatabase["Arabic"] = new Dictionary<string, string>();
            translationDatabase["Russian"] = new Dictionary<string, string>();
            translationDatabase["Japanese"] = new Dictionary<string, string>();
            translationDatabase["Chinese"] = new Dictionary<string, string>();
            translationDatabase["Korean"] = new Dictionary<string, string>();
        }

        private void LoadSettings()
        {
            if (File.Exists(appSettingsPath))
            {
                try
                {
                    string json = File.ReadAllText(appSettingsPath);
                    settings = JsonConvert.DeserializeObject<AppSettings>(json);
                }
                catch
                {
                    settings = new AppSettings
                    {
                        SaveHistory = true,
                        EnableSpeech = true,
                        AutoTranslate = false,
                        LastSourceLanguage = "Turkish",
                        LastTargetLanguage = "English",
                        LastAppLanguage = "Turkish",
                        MaxHistoryItems = 50
                    };
                }
            }
            else
            {
                settings = new AppSettings
                {
                    SaveHistory = true,
                    EnableSpeech = true,
                    AutoTranslate = false,
                    LastSourceLanguage = "Turkish",
                    LastTargetLanguage = "English",
                    LastAppLanguage = "Turkish",
                    MaxHistoryItems = 50
                };
                SaveSettings();
            }
        }

        private void SaveSettings()
        {
            try
            {
                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(appSettingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ayarlar kaydedilemedi: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLanguages()
        {
            // Uygulama dillerini yükle
            comboBoxAppLanguage.Items.Clear();
            comboBoxAppLanguage.Items.Add("Turkish");
            comboBoxAppLanguage.Items.Add("English");
            comboBoxAppLanguage.Items.Add("German");
            comboBoxAppLanguage.Items.Add("French");
            comboBoxAppLanguage.Items.Add("Spanish");

            // Çeviri dillerini yükle
            comboBoxSourceLang.Items.Clear();
            comboBoxTargetLang.Items.Clear();

            string[] languages = { "Turkish", "English", "German", "French", "Spanish",
                                 "Arabic", "Russian", "Japanese", "Chinese", "Korean" };

            foreach (var lang in languages)
            {
                comboBoxSourceLang.Items.Add(lang);
                comboBoxTargetLang.Items.Add(lang);
            }

            // Son kullanılan dilleri ayarla
            comboBoxSourceLang.SelectedItem = settings.LastSourceLanguage;
            comboBoxTargetLang.SelectedItem = settings.LastTargetLanguage;
            comboBoxAppLanguage.SelectedItem = settings.LastAppLanguage;
        }

        private void LoadAppLanguage()
        {
            string selectedLang = comboBoxAppLanguage.SelectedItem?.ToString() ?? "Turkish";
            string langFile = Path.Combine(languagesFolder, GetLanguageCode(selectedLang) + ".json");

            if (File.Exists(langFile))
            {
                try
                {
                    string json = File.ReadAllText(langFile);
                    currentLanguage = JsonConvert.DeserializeObject<LanguageFile>(json);
                    UpdateUIWithLanguage();
                }
                catch
                {
                    LoadDefaultLanguage();
                }
            }
            else
            {
                LoadDefaultLanguage();
            }

            appLanguageCode = GetLanguageCode(selectedLang);
        }

        private string GetLanguageCode(string languageName)
        {
            return languageName.Substring(0, 2).ToLower();
        }

        private void LoadDefaultLanguage()
        {
            currentLanguage = new LanguageFile
            {
                AppTitle = "Multi Language Translator",
                AppLanguage = "App Language:",
                SourceLanguage = "Source Language:",
                TargetLanguage = "Target Language:",
                TextToTranslate = "Text to Translate:",
                TranslatedText = "Translated Text:",
                TranslateButton = "Translate",
                SwapButton = "↔",
                HistoryButton = "History",
                ClearButton = "Clear",
                SpeakButton = "▶",
                HistoryTitle = "Translation History",
                From = "From",
                To = "To",
                OriginalText = "Original Text",
                Translated = "Translation",
                DateTime = "Date/Time",
                Delete = "Delete",
                Close = "Close",
                NoHistory = "No translation history yet.",
                ClearAll = "Clear All",
                Settings = "Settings",
                SaveHistory = "Save History:",
                EnableSpeech = "Enable Speech:",
                AutoTranslate = "Auto Translate:",
                Save = "Save",
                Warning = "Warning",
                Info = "Information",
                Error = "Error",
                EnterTextWarning = "Please enter text to translate.",
                SameLanguageWarning = "Source and target languages are the same!",
                TranslationNotFound = "Translation not found",
                HistoryCleared = "History cleared.",
                SettingsSaved = "Settings saved."
            };

            UpdateUIWithLanguage();
        }

        private void UpdateUIWithLanguage()
        {
            if (currentLanguage == null) return;

            this.Text = currentLanguage.AppTitle;
            labelAppLanguage.Text = currentLanguage.AppLanguage;
            labelSourceLang.Text = currentLanguage.SourceLanguage;
            labelTargetLang.Text = currentLanguage.TargetLanguage;
            labelSourceText.Text = currentLanguage.TextToTranslate;
            labelTranslatedText.Text = currentLanguage.TranslatedText;
            btnTranslate.Text = currentLanguage.TranslateButton;
            btnSwap.Text = currentLanguage.SwapButton;
            btnHistory.Text = currentLanguage.HistoryButton;
            btnClear.Text = currentLanguage.ClearButton;
            btnSpeakSource.Text = currentLanguage.SpeakButton;
            btnSpeakTranslated.Text = currentLanguage.SpeakButton;

            // Panellerdeki kontrolleri güncelle
            if (panelHistory.Visible)
                UpdateHistoryPanelTexts();

            if (panelSettings.Visible)
                UpdateSettingsPanelTexts();
        }

        private void LoadHistory()
        {
            if (File.Exists(historyPath) && settings.SaveHistory)
            {
                try
                {
                    string json = File.ReadAllText(historyPath);
                    translationHistory = JsonConvert.DeserializeObject<List<TranslationHistoryItem>>(json)
                                         ?? new List<TranslationHistoryItem>();

                    // Maksimum kayıt sayısını kontrol et
                    if (translationHistory.Count > settings.MaxHistoryItems)
                    {
                        translationHistory = translationHistory
                            .Take(settings.MaxHistoryItems)
                            .ToList();
                        SaveHistoryToFile();
                    }
                }
                catch
                {
                    translationHistory = new List<TranslationHistoryItem>();
                }
            }
        }

        private void SaveHistoryToFile()
        {
            if (!settings.SaveHistory) return;

            try
            {
                string json = JsonConvert.SerializeObject(translationHistory, Formatting.Indented);
                File.WriteAllText(historyPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Geçmiş kaydedilemedi: {ex.Message}",
                    currentLanguage?.Error ?? "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeEventHandlers()
        {
            comboBoxAppLanguage.SelectedIndexChanged += ComboBoxAppLanguage_SelectedIndexChanged;
            comboBoxSourceLang.SelectedIndexChanged += ComboBoxSourceLang_SelectedIndexChanged;
            comboBoxTargetLang.SelectedIndexChanged += ComboBoxTargetLang_SelectedIndexChanged;
            btnTranslate.Click += BtnTranslate_Click;
            btnSwap.Click += BtnSwap_Click;
            btnHistory.Click += BtnHistory_Click;
            btnClear.Click += BtnClear_Click;
            btnSpeakSource.Click += BtnSpeakSource_Click;
            btnSpeakTranslated.Click += BtnSpeakTranslated_Click;
            btnSettings.Click += BtnSettings_Click;
            textBoxSource.TextChanged += TextBoxSource_TextChanged;

            // Geçmiş paneli olayları
            btnCloseHistory.Click += BtnCloseHistory_Click;
            btnClearHistory.Click += BtnClearHistory_Click;
            dataGridViewHistory.CellClick += DataGridViewHistory_CellClick;

            // Ayarlar paneli olayları
            btnSaveSettings.Click += BtnSaveSettings_Click;
            btnCloseSettings.Click += BtnCloseSettings_Click;
        }

        // Olay işleyicileri
        private void ComboBoxAppLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadAppLanguage();
            settings.LastAppLanguage = comboBoxAppLanguage.SelectedItem.ToString();
            SaveSettings();
        }

        private void ComboBoxSourceLang_SelectedIndexChanged(object sender, EventArgs e)
        {
            settings.LastSourceLanguage = comboBoxSourceLang.SelectedItem.ToString();
            SaveSettings();

            if (settings.AutoTranslate && !string.IsNullOrWhiteSpace(textBoxSource.Text))
            {
                TranslateText();
            }
        }

        private void ComboBoxTargetLang_SelectedIndexChanged(object sender, EventArgs e)
        {
            settings.LastTargetLanguage = comboBoxTargetLang.SelectedItem.ToString();
            SaveSettings();

            if (settings.AutoTranslate && !string.IsNullOrWhiteSpace(textBoxSource.Text))
            {
                TranslateText();
            }
        }

        private void TextBoxSource_TextChanged(object sender, EventArgs e)
        {
            if (settings.AutoTranslate && !string.IsNullOrWhiteSpace(textBoxSource.Text))
            {
                // Gecikmeli çeviri için timer kullan
                timerAutoTranslate.Stop();
                timerAutoTranslate.Start();
            }
        }

        private void TimerAutoTranslate_Tick(object sender, EventArgs e)
        {
            timerAutoTranslate.Stop();
            if (settings.AutoTranslate && !string.IsNullOrWhiteSpace(textBoxSource.Text))
            {
                TranslateText();
            }
        }

        private void BtnTranslate_Click(object sender, EventArgs e)
        {
            TranslateText();
        }

        private void TranslateText()
        {
            string sourceText = textBoxSource.Text.Trim();
            string sourceLang = comboBoxSourceLang.SelectedItem?.ToString();
            string targetLang = comboBoxTargetLang.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(sourceText))
            {
                MessageBox.Show(currentLanguage.EnterTextWarning,
                    currentLanguage.Warning,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sourceLang == targetLang)
            {
                textBoxTranslated.Text = sourceText;
                MessageBox.Show(currentLanguage.SameLanguageWarning,
                    currentLanguage.Info,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Çeviri işlemini başlat
            toolStripProgressBar1.Visible = true;
            toolStripStatusLabel1.Text = "Çevriliyor...";
            Application.DoEvents();

            try
            {
                string translatedText = SimulateTranslation(sourceText, sourceLang, targetLang);
                textBoxTranslated.Text = translatedText;

                // Geçmişe ekle
                AddToHistory(sourceLang, targetLang, sourceText, translatedText);

                // Başarılı
                toolStripStatusLabel1.Text = "Çeviri tamamlandı";
            }
            catch (Exception ex)
            {
                textBoxTranslated.Text = $"{currentLanguage.TranslationNotFound}: {ex.Message}";
                toolStripStatusLabel1.Text = "Çeviri hatası";
            }
            finally
            {
                toolStripProgressBar1.Visible = false;
            }
        }

        private string SimulateTranslation(string text, string sourceLang, string targetLang)
        {
            // Basit simülasyon çevirisi
            // Gerçek projede burada bir API çağrısı yapılır

            string[] languages = { "Turkish", "English", "German", "French", "Spanish",
                                 "Arabic", "Russian", "Japanese", "Chinese", "Korean" };

            int sourceIndex = Array.IndexOf(languages, sourceLang);
            int targetIndex = Array.IndexOf(languages, targetLang);

            if (sourceIndex == -1 || targetIndex == -1)
                return $"[Dil hatası]";

            // Veritabanında çeviri ara
            if (translationDatabase.ContainsKey(sourceLang))
            {
                foreach (var word in translationDatabase[sourceLang])
                {
                    if (text.ToLower().Contains(word.Key))
                    {
                        string[] translations = word.Value.Split('|');
                        if (targetIndex < translations.Length)
                        {
                            return $"[{translations[targetIndex]}] (Simülasyon)";
                        }
                    }
                }
            }

            // Eşleşme yoksa simüle edilmiş çeviri
            return $"[Çeviri: {text.ToUpper()}] (Simülasyon - {sourceLang} → {targetLang})";
        }

        private void AddToHistory(string sourceLang, string targetLang, string originalText, string translatedText)
        {
            if (!settings.SaveHistory) return;

            var historyItem = new TranslationHistoryItem
            {
                SourceLanguage = sourceLang,
                TargetLanguage = targetLang,
                OriginalText = originalText,
                TranslatedText = translatedText,
                TranslationDate = DateTime.Now
            };

            translationHistory.Insert(0, historyItem);

            // Maksimum kayıt sayısını kontrol et
            if (translationHistory.Count > settings.MaxHistoryItems)
            {
                translationHistory = translationHistory.Take(settings.MaxHistoryItems).ToList();
            }

            SaveHistoryToFile();
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            // Kaynak ve hedef dilleri değiştir
            int sourceIndex = comboBoxSourceLang.SelectedIndex;
            int targetIndex = comboBoxTargetLang.SelectedIndex;

            comboBoxSourceLang.SelectedIndex = targetIndex;
            comboBoxTargetLang.SelectedIndex = sourceIndex;

            // Metinleri de değiştir
            string tempText = textBoxSource.Text;
            textBoxSource.Text = textBoxTranslated.Text;
            textBoxTranslated.Text = tempText;
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            ShowHistoryPanel();
        }

        private void ShowHistoryPanel()
        {
            UpdateHistoryPanelTexts();
            LoadHistoryToGrid();
            panelHistory.BringToFront();
            panelHistory.Visible = true;
        }

        private void UpdateHistoryPanelTexts()
        {
            if (currentLanguage == null) return;

            // Panel başlığı
            if (panelHistory.Controls.Count > 0 && panelHistory.Controls[0] is Label titleLabel)
                titleLabel.Text = currentLanguage.HistoryTitle;

            // DataGridView sütun başlıkları
            if (dataGridViewHistory.Columns.Count >= 6)
            {
                dataGridViewHistory.Columns["colFrom"].HeaderText = currentLanguage.From;
                dataGridViewHistory.Columns["colTo"].HeaderText = currentLanguage.To;
                dataGridViewHistory.Columns["colOriginal"].HeaderText = currentLanguage.OriginalText;
                dataGridViewHistory.Columns["colTranslated"].HeaderText = currentLanguage.Translated;
                dataGridViewHistory.Columns["colDate"].HeaderText = currentLanguage.DateTime;
                dataGridViewHistory.Columns["colDelete"].HeaderText = currentLanguage.Delete;
            }

            btnCloseHistory.Text = currentLanguage.Close;
            btnClearHistory.Text = currentLanguage.ClearAll;
        }

        private void LoadHistoryToGrid()
        {
            dataGridViewHistory.Rows.Clear();

            if (translationHistory.Count == 0)
            {
                dataGridViewHistory.Rows.Add(1);
                dataGridViewHistory.Rows[0].Cells["colOriginal"].Value = currentLanguage?.NoHistory ?? "No history";
                for (int i = 0; i < dataGridViewHistory.Columns.Count; i++)
                {
                    dataGridViewHistory.Rows[0].Cells[i].Style.ForeColor = Color.Gray;
                }
                return;
            }

            foreach (var item in translationHistory)
            {
                int rowIndex = dataGridViewHistory.Rows.Add();
                dataGridViewHistory.Rows[rowIndex].Cells["colFrom"].Value = item.SourceLanguage;
                dataGridViewHistory.Rows[rowIndex].Cells["colTo"].Value = item.TargetLanguage;
                dataGridViewHistory.Rows[rowIndex].Cells["colOriginal"].Value = item.OriginalText;
                dataGridViewHistory.Rows[rowIndex].Cells["colTranslated"].Value = item.TranslatedText;
                dataGridViewHistory.Rows[rowIndex].Cells["colDate"].Value = item.TranslationDate.ToString("g");
            }
        }

        private void BtnCloseHistory_Click(object sender, EventArgs e)
        {
            panelHistory.Visible = false;
        }

        private void BtnClearHistory_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tüm geçmişi temizlemek istediğinize emin misiniz?",
                currentLanguage?.Warning ?? "Warning",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                translationHistory.Clear();
                SaveHistoryToFile();
                LoadHistoryToGrid();

                MessageBox.Show(currentLanguage?.HistoryCleared ?? "History cleared",
                    currentLanguage?.Info ?? "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DataGridViewHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dataGridViewHistory.Columns[e.ColumnIndex].Name == "colDelete")
            {
                if (e.RowIndex < translationHistory.Count)
                {
                    translationHistory.RemoveAt(e.RowIndex);
                    SaveHistoryToFile();
                    LoadHistoryToGrid();
                }
            }
            else if (e.RowIndex < translationHistory.Count)
            {
                // Seçili öğeyi çeviri alanlarına yükle
                var item = translationHistory[e.RowIndex];
                comboBoxSourceLang.SelectedItem = item.SourceLanguage;
                comboBoxTargetLang.SelectedItem = item.TargetLanguage;
                textBoxSource.Text = item.OriginalText;
                textBoxTranslated.Text = item.TranslatedText;
                panelHistory.Visible = false;
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            textBoxSource.Clear();
            textBoxTranslated.Clear();
            toolStripStatusLabel1.Text = "Hazır";
        }

        private void BtnSpeakSource_Click(object sender, EventArgs e)
        {
            SpeakText(textBoxSource.Text, comboBoxSourceLang.SelectedItem?.ToString());
        }

        private void BtnSpeakTranslated_Click(object sender, EventArgs e)
        {
            SpeakText(textBoxTranslated.Text, comboBoxTargetLang.SelectedItem?.ToString());
        }

        private void SpeakText(string text, string language)
        {
            if (!settings.EnableSpeech || string.IsNullOrWhiteSpace(text)) return;

            try
            {
                if (languageCodes.ContainsKey(language))
                {
                    speechSynthesizer.SelectVoiceByHints(VoiceGender.NotSet, VoiceAge.NotSet, 0,
                        new System.Globalization.CultureInfo(languageCodes[language]));
                }

                speechSynthesizer.SpeakAsync(text);
                toolStripStatusLabel1.Text = "Konuşuyor...";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Seslendirme hatası: {ex.Message}",
                    currentLanguage?.Error ?? "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            ShowSettingsPanel();
        }

        private void ShowSettingsPanel()
        {
            UpdateSettingsPanelTexts();

            // Mevcut ayarları yükle
            checkBoxSaveHistory.Checked = settings.SaveHistory;
            checkBoxEnableSpeech.Checked = settings.EnableSpeech;
            checkBoxAutoTranslate.Checked = settings.AutoTranslate;
            numericUpDownMaxHistory.Value = settings.MaxHistoryItems;

            panelSettings.BringToFront();
            panelSettings.Visible = true;
        }

        private void UpdateSettingsPanelTexts()
        {
            if (currentLanguage == null) return;

            labelSettings.Text = currentLanguage.Settings;
            checkBoxSaveHistory.Text = currentLanguage.SaveHistory;
            checkBoxEnableSpeech.Text = currentLanguage.EnableSpeech;
            checkBoxAutoTranslate.Text = currentLanguage.AutoTranslate;
            labelMaxHistory.Text = currentLanguage.SaveHistory.Replace(":", "") + " (Max):";
            btnSaveSettings.Text = currentLanguage.Save;
            btnCloseSettings.Text = currentLanguage.Close;
        }

        private void BtnSaveSettings_Click(object sender, EventArgs e)
        {
            // Yeni ayarları kaydet
            settings.SaveHistory = checkBoxSaveHistory.Checked;
            settings.EnableSpeech = checkBoxEnableSpeech.Checked;
            settings.AutoTranslate = checkBoxAutoTranslate.Checked;
            settings.MaxHistoryItems = (int)numericUpDownMaxHistory.Value;

            // AutoTranslate timer'ını güncelle
            if (settings.AutoTranslate)
                timerAutoTranslate.Start();
            else
                timerAutoTranslate.Stop();

            // Geçmişi temizleme
            if (!settings.SaveHistory)
            {
                translationHistory.Clear();
                SaveHistoryToFile();
            }

            SaveSettings();
            panelSettings.Visible = false;

            MessageBox.Show(currentLanguage?.SettingsSaved ?? "Settings saved",
                currentLanguage?.Info ?? "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnCloseSettings_Click(object sender, EventArgs e)
        {
            panelSettings.Visible = false;
        }

        // Form kapanırken kaydet
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveSettings();

            if (speechSynthesizer != null)
            {
                speechSynthesizer.Dispose();
            }

            base.OnFormClosing(e);
        }

        // Form yüklendiğinde
        private void Form1_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "Hazır";
        }
    }
}