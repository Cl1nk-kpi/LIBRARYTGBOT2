using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Linq;
using КУРСОВА_РОБОТА_НОВА_2.Models;

namespace КУРСОВА_РОБОТА_НОВА_2.Services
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
            using var doc = JsonDocument.Parse(content);

            if (!doc.RootElement.TryGetProperty("items", out var items)) return books;

            foreach (var item in items.EnumerateArray())
            {
                var info = item.GetProperty("volumeInfo");
                books.Add(new BookInfo
                {
                    Title = info.TryGetProperty("title", out var t) ? t.GetString() ?? "Без назви" : "Без назви",
                    Authors = info.TryGetProperty("authors", out var a) ? string.Join(", ", a.EnumerateArray()) : "Невідомо",
                    Description = info.TryGetProperty("description", out var d) ? d.GetString() ?? "" : "", 
                    PreviewLink = info.TryGetProperty("previewLink", out var link) ? link.GetString() ?? "" : "", 
                    ImageUrl = info.TryGetProperty("imageLinks", out var img) && img.TryGetProperty("thumbnail", out var th) ? th.GetString() ?? "" : ""
                });
            }
            return books;
        }
    }
}


