using System;

namespace КУРСОВА_РОБОТА_НОВА_2.Models
{
    public class UserBook
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public long ChatId { get; set; }
        public string Title { get; set; } = "";
        public string Authors { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string Status { get; set; } = "⏳ В планах";
        public int? Rating { get; set; }
        public string? Comment { get; set; }
    }
}










