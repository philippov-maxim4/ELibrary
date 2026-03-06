using ELibrary.Core.Entityes;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Core.Repositories
{
    public class UserRepository
    {
        private AppContext _context;
        public UserRepository(AppContext contex)
        {
            _context = contex;
        }
        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User Get(int id)
        {
            return _context.Users.FirstOrDefault(x => x.Id == id);
        }

        public void Add(User user)
        {
            _context.Users.Add(user);
        }

        public void UpdateName(int id, string newName)
        {
            var us = _context.Users.FirstOrDefault(u => u.Id == id);
            if (us != null)
                us.Name = newName;
            _context.SaveChanges();

        }

        public void Delete(int id)
        {
            var us = Get(id);
            _context.Users.Remove(us);
            _context.SaveChanges();
        }

        /// <summary>
        /// Получать булевый флаг о том, есть ли определенная книга на руках у пользователя.
        /// </summary>
        /// <param name="user"></param>
        /// <param name="book"></param>
        /// <returns></returns>
        public bool IsBookOnHand(User user, Book book)
        {
            return _context.Users.Any(x=>x.Id==user.Id && x.BooksOnHand.Contains(book));
        }

        /// <summary>
        /// Получать количество книг на руках у пользователя.
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public int BooksCountOnHandOfUser(User user)
        {
            return Get(user.Id).BooksOnHand.Count;
        }
    }
}
