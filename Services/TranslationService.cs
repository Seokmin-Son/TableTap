using System.Text.Json;

namespace TableTap.Services
{
    public class TranslationService
    {
        // Sends English menu text to Google Cloud Translation API and returns French text.
        public async Task<List<string>?> TranslateAsync(HttpClient client, string key, List<string> texts)
        {
            var url = $"https://translation.googleapis.com/language/translate/v2?key={key}&source=en&target=fr&format=text";
            foreach (var text in texts)
            {
                url += $"&q={Uri.EscapeDataString(text)}";
            }

            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var translations = doc.RootElement.GetProperty("data").GetProperty("translations");

            var result = new List<string>();
            foreach (var item in translations.EnumerateArray())
            {
                result.Add(item.GetProperty("translatedText").GetString() ?? "");
            }
            return result;
        }
    }
}
