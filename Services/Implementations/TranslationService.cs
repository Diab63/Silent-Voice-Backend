using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Silent_Voice.Services.Interfaces;
using Silent_Voice.Helpers;

namespace Silent_Voice.Services.Implementations
{
    public class TranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _translatorKey;
        private readonly string _translatorEndpoint;
        private readonly string _translatorRegion;

        public TranslationService(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            _translatorKey = _configuration["Azure:TranslatorKey"]
                     ?.NullIfEmpty()
                     ?? "";

            _translatorEndpoint = _configuration["Azure:TranslatorEndpoint"]
                                      ?.NullIfEmpty()
                                      ?? "https://api.cognitive.microsofttranslator.com/";

            _translatorRegion = "switzerlandnorth";
        }

        public async Task<string> TranslateToArabicAsync(string englishText)
        {
            if (string.IsNullOrWhiteSpace(englishText))
                return string.Empty;

            return await TranslateAsync(englishText, "en", "ar");
        }

        public async Task<string> TranslateToEnglishAsync(string arabicText)
        {
            if (string.IsNullOrWhiteSpace(arabicText))
                return string.Empty;

            return await TranslateAsync(arabicText, "ar", "en");
        }

        private async Task<string> TranslateAsync(string text, string fromLanguage, string toLanguage)
        {
            try
            {
                if (string.IsNullOrEmpty(_translatorKey))
                    throw new Exception("Azure Translator Key not configured in appsettings.json");

                if (string.IsNullOrEmpty(_translatorEndpoint))
                    throw new Exception("Azure Translator Endpoint not configured in appsettings.json");

                if (string.IsNullOrEmpty(_translatorRegion))
                    throw new Exception("Azure Translator Region not configured in appsettings.json");

                string route = $"/translate?api-version=3.0&from={fromLanguage}&to={toLanguage}";

                object[] body = new object[] { new { Text = text } };
                var requestBody = JsonConvert.SerializeObject(body);

                using (var request = new HttpRequestMessage())
                {
                    request.Method = HttpMethod.Post;
                    request.RequestUri = new Uri(_translatorEndpoint + route);
                    request.Content = new StringContent(requestBody, Encoding.UTF8, "application/json");
                    request.Headers.Add("Ocp-Apim-Subscription-Key", _translatorKey);
                    request.Headers.Add("Ocp-Apim-Subscription-Region", _translatorRegion);

                    HttpResponseMessage response = await _httpClient.SendAsync(request).ConfigureAwait(false);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Azure Translator API error ({response.StatusCode}): {errorContent}");
                    }

                    string result = await response.Content.ReadAsStringAsync();

                    var translationResults = JsonConvert.DeserializeObject<TranslationResult[]>(result);

                    if (translationResults == null || translationResults.Length == 0)
                        throw new Exception("Translation response was empty.");

                    if (translationResults[0].Translations == null || translationResults[0].Translations.Length == 0)
                        throw new Exception("No translations found in response.");

                    return translationResults[0].Translations[0].Text;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Translation error: {ex.Message}");
            }
        }

        private class TranslationResult
        {
            public Translation[] Translations { get; set; }
        }

        private class Translation
        {
            public string Text { get; set; }
            public string To { get; set; }
        }
    }
}