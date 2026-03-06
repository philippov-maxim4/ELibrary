using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELibrary.Core.Entityes
{
    public class Book
    {
        public int Id { get;set; }
        public string Title { get;set; }
        public int YearOfRelease {  get;set; }

        public int AuthorId { get;set; }
        public Author Author { get;set; }
        public List<Genre> Genres { get;set; }= new List<Genre>();

        public List<User> UsersHaves { get; set; } = new List<User>();
    }
}
