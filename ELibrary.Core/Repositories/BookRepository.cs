using ELibrary.Core.Entityes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Core.Repositories
{
    public class BookRepository
    {
        private AppContext _context;
        public BookRepository(AppContext contex)
        {
            _context = contex;
        }
        public List<Book> GetAll()
        {
            return _context.Books.ToList();
        }

        public Book Get(int id)
        {
            return _context.Books.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
        }

        public void UpdateName(int id, int newYear)
        {
            var book = _context.Books.FirstOrDefault(u => u.Id == id);
            if (book != null)
                book.YearOfRelease = newYear;
            _context.SaveChanges();

        }
        public void Delete(int id)
        {
            var bk = Get(id);
            _context.Books.Remove(bk);
            _context.SaveChanges();
        }

        /// <summary>
        /// Получать список книг определенного жанра и вышедших между определенными годами.
        /// </summary>
        /// <param name="genre"></param>
        /// <returns></returns>
        public List<Book> GetBooksByGenre(Genre genre, int startYear, int endYear)
        {
            return _context.Books.Where(
                b => b.Genres.Contains(genre) &&
                b.YearOfRelease <= endYear &&
                b.YearOfRelease >= startYear
                ).ToList();

        }

        /// <summary>
        /// Получать количество книг определенного автора в библиотеке.
        /// </summary>
        /// <param name="author"></param>
        /// <returns></returns>
        public int GetCountBooksByAuthor(Author author)
        {
            return _context.Books.Where(b => b.AuthorId == author.Id).Count();
        }

        /// <summary>
        /// Получать количество книг определенного жанра в библиотеке.
        /// </summary>
        /// <param name="genre"></param>
        /// <returns></returns>
        public int GetCountBooksByGenre(Genre genre)
        {
            return _context.Books.Where(b => b.Genres.Contains(genre)).Count();
        }

        /// <summary>
        /// Получать булевый флаг о том, есть ли книга определенного автора и с определенным названием в библиотеке.
        /// </summary>
        /// <param name="author"></param>
        /// <param name="title"></param>
        /// <returns></returns>
        public bool IsBookOnLibrary(Author author, string title)
        {
            return _context.Books.Any(b => b.AuthorId == author.Id && b.Title == title);
        }

        /// <summary>
        /// Получение последней вышедшей книги.
        /// </summary>
        /// <returns></returns>
        public Book GetLastRelisedBook()
        {
            return _context.Books.OrderByDescending(b => b.YearOfRelease).FirstOrDefault();
        }

        /// <summary>
        /// Получение списка всех книг, отсортированного в алфавитном порядке по названию.
        /// </summary>
        /// <param name="author"></param>
        /// <returns></returns>
        public List<Book> GetAllBookOrderByTitle(Author author)
        {
            return _context.Books.OrderBy(x => x.Title).ToList();
        }

        /// <summary>
        /// Получение списка всех книг, отсортированного в порядке убывания года их выхода.
        /// </summary>
        /// <returns></returns>
        public List<Book> GetAllBookOrderByYearOfRealise()
        {
            return _context.Books.OrderByDescending(x => x.YearOfRelease).ToList();
        }
    }
}
