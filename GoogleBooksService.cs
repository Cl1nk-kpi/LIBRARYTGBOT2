using System.Text.Json;
using LibraryTelegramBot.Models;

namespace КУРСОВА_РОБОТА_НОВА_2.Services;
{
    public class GoogleBooksService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "AIzaSyCK5UkqBK9Lp_cRMBkYBEm_PFtc9PJLjeM";

        public GoogleBooksService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<BookInfo>> SearchBooksAsync(string query)
        {
            var books = new List<BookInfo>();
            var url = $"https://www.googleapis.com/books/v1/volumes?q={Uri.EscapeDataString(query)}&key={_apiKey}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode) return books;

            var content = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(content);

            if (!doc.RootElement.TryGetProperty("items", out var items)) return books;

            foreach (var item in items.EnumerateArray())
            {
                var volumeInfo = item.GetProperty("volumeInfo");

                var authorsArray = volumeInfo.TryGetProperty("authors", out var authors) ? string.Join(", ", authors.EnumerateArray()) : "Автор невідомий";

                var imageUrl = volumeInfo.TryGetProperty("imageLinks", out var imageLinks)
                    ? imageLinks.TryGetProperty("thumbnail", out var thumb) ? thumb.GetString() ?? "" : ""
                    : "";

                books.Add(new BookInfo
                {
                    Title = volumeInfo.TryGetProperty("title", out var title) ? title.GetString() ?? "Без назви" : "Без назви",
                    Authors = authorsArray,
                    Description = volumeInfo.TryGetProperty("description", out var desc) ? desc.GetString() ?? "Опис відсутній" : "Опис відсутній",
                    PreviewLink = volumeInfo.TryGetProperty("previewLink", out var link) ? link.GetString() ?? "" : "",
                    ImageUrl = imageUrl
                });
            }
            return books;
        }
    }
}
