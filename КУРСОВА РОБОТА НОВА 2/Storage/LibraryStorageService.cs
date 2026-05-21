using Microsoft.EntityFrameworkCore;
using КУРСОВА_РОБОТА_НОВА_2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq; 

namespace КУРСОВА_РОБОТА_НОВА_2.Storage
{
    public class LibraryStorageService
    {
        private readonly AppDbContext _context;

        public LibraryStorageService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserBook>> GetAllBooksAsync() => await _context.Books.ToListAsync();

        public async Task<List<UserBook>> GetUserBooksAsync(long chatId)
        {
            return await _context.Books.Where(b => b.ChatId == chatId).ToListAsync();
        }

        public async Task SaveBookAsync(UserBook book)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBookAsync(UserBook book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(string id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
    }
}


