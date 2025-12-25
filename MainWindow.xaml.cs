using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Newtonsoft.Json.Linq;

namespace TranslationApp
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient httpClient;
        private readonly Dictionary<string, string> languages;
        
        public MainWindow()
        {
            InitializeComponent();
            httpClient = new HttpClient();
            languages = InitializeLanguages();
            PopulateLanguageComboBoxes();
        }
        
        private Dictionary<string, string> InitializeLanguages()
        {
            return new Dictionary<string, string>
            {
                { "Türkçe", "tr" },
                { "İngilizce", "en" },
                { "Almanca", "de" },
                { "Fransızca", "fr" },
                { "İspanyolca", "es" },
                { "İtalyanca", "it" },
                { "Rusça", "ru" },
                { "Japonca", "ja" },
                { "Korece", "ko" },
                { "Çince (Basitleştirilmiş)", "zh" },
                { "Arapça", "ar" },
                { "Portekizce", "pt" },
                { "Hollandaca", "nl" },
                { "Yunanca", "el" },
                { "İbranice", "he" },
                { "Hintçe", "hi" },
                { "Fince", "fi" },
                { "Polonya Dili", "pl" },
                { "Çekçe", "cs" },
                { "Macarca", "hu" },
                { "Romence", "ro" },
                { "Bulgarca", "bg" },
                { "Hırvatça", "hr" },
                { "Sırpça", "sr" },
                { "Slovakça", "sk" },
                { "Slovence", "sl" },
                { "Ukraynaca", "uk" },
                { "Vietnamca", "vi" },
                { "Tayca", "th" },
                { "Endonezce", "id" }
            };
        }
        
        private void PopulateLanguageComboBoxes()
        {
            SourceLanguageComboBox.ItemsSource = languages.Keys;
            TargetLanguageComboBox.ItemsSource = languages.Keys;
            
            // Varsayılan diller
            SourceLanguageComboBox.SelectedItem = "Türkçe";
            TargetLanguageComboBox.SelectedItem = "İngilizce";
        }
        
        private void SourceTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ValidateInput();
        }
        
        private void SourceLanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ValidateInput();
        }
        
        private void ValidateInput()
        {
            bool isValid = !string.IsNullOrWhiteSpace(SourceTextBox.Text) &&
                          SourceLanguageComboBox.SelectedItem != null &&
                          TargetLanguageComboBox.SelectedItem != null &&
                          SourceLanguageComboBox.SelectedItem != TargetLanguageComboBox.SelectedItem;
            
            TranslateButton.IsEnabled = isValid;
        }
        
        private async void TranslateButton_Click(object sender, RoutedEventArgs e)
        {
            await TranslateText();
        }
        
        private async Task TranslateText()
        {
            try
            {
                HideMessages();
                
                string sourceText = SourceTextBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(sourceText))
                {
                    ShowError("Lütfen çevrilecek metni girin.");
                    return;
                }
                
                if (SourceLanguageComboBox.SelectedItem == null || TargetLanguageComboBox.SelectedItem == null)
                {
                    ShowError("Lütfen kaynak ve hedef dilleri seçin.");
                    return;
                }
                
                string sourceLang = languages[SourceLanguageComboBox.SelectedItem.ToString()!];
                string targetLang = languages[TargetLanguageComboBox.SelectedItem.ToString()!];
                
                if (sourceLang == targetLang)
                {
                    ShowError("Kaynak dil ve hedef dil aynı olamaz.");
                    return;
                }
                
                TranslateButton.IsEnabled = false;
                TranslateButton.Content = "Çevriliyor...";
                
                string translatedText = await TranslateUsingMyMemory(sourceText, sourceLang, targetLang);
                
                TargetTextBox.Text = translatedText;
                ShowSuccess("Çeviri başarıyla tamamlandı!");
            }
            catch (Exception ex)
            {
                ShowError($"Çeviri sırasında bir hata oluştu: {ex.Message}");
                TargetTextBox.Text = "";
            }
            finally
            {
                TranslateButton.IsEnabled = true;
                TranslateButton.Content = "Çevir";
            }
        }
        
        private async Task<string> TranslateUsingMyMemory(string text, string sourceLang, string targetLang)
        {
            try
            {
                // MyMemory Translation API - Ücretsiz ve API key gerektirmez
                string apiUrl = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={sourceLang}|{targetLang}";
                
                HttpResponseMessage response = await httpClient.GetAsync(apiUrl);
                response.EnsureSuccessStatusCode();
                
                string jsonResponse = await response.Content.ReadAsStringAsync();
                JObject json = JObject.Parse(jsonResponse);
                
                int responseStatus = json["responseStatus"]?.Value<int>() ?? 0;
                
                if (responseStatus == 200)
                {
                    string? translatedText = json["responseData"]?["translatedText"]?.Value<string>();
                    
                    if (!string.IsNullOrEmpty(translatedText))
                    {
                        // HTML entity'leri düzelt (örneğin &quot; -> ")
                        translatedText = System.Net.WebUtility.HtmlDecode(translatedText);
                        return translatedText;
                    }
                }
                
                throw new Exception("Çeviri yanıtı geçersiz.");
            }
            catch (HttpRequestException ex)
            {
                throw new Exception("İnternet bağlantısı hatası veya API erişim sorunu: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Çeviri işlemi başarısız: " + ex.Message);
            }
        }
        
        private void SwapLanguages_Click(object sender, RoutedEventArgs e)
        {
            if (SourceLanguageComboBox.SelectedItem != null && 
                TargetLanguageComboBox.SelectedItem != null)
            {
                var tempSource = SourceLanguageComboBox.SelectedItem;
                var tempSourceText = SourceTextBox.Text;
                var tempTargetText = TargetTextBox.Text;
                
                SourceLanguageComboBox.SelectedItem = TargetLanguageComboBox.SelectedItem;
                TargetLanguageComboBox.SelectedItem = tempSource;
                
                SourceTextBox.Text = tempTargetText;
                TargetTextBox.Text = tempSourceText;
                
                ValidateInput();
            }
        }
        
        private void ShowError(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorBorder.Visibility = Visibility.Visible;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }
        
        private void ShowSuccess(string message)
        {
            SuccessTextBlock.Text = message;
            SuccessBorder.Visibility = Visibility.Visible;
            ErrorBorder.Visibility = Visibility.Collapsed;
        }
        
        private void HideMessages()
        {
            ErrorBorder.Visibility = Visibility.Collapsed;
            SuccessBorder.Visibility = Visibility.Collapsed;
        }
        
        protected override void OnClosed(EventArgs e)
        {
            httpClient?.Dispose();
            base.OnClosed(e);
        }
    }
}

