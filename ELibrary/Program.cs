using ELibrary.Core;
using ELibrary.Core.Entityes;
using ELibrary.Core.Repositories;
using Microsoft.EntityFrameworkCore;

using (var db = new ELibrary.Core.AppContext())
{
    // Seed data
    var author1 = new Author { FirstName = "Лев", LastName = "Толстой", SecondName = "Николаевич" };
    var author2 = new Author { FirstName = "Николай", LastName = "Гоголь", SecondName = "Васильевич" };
    db.Authors.AddRange(author1, author2);

    var genre1 = new Genre { Name = "Роман" };
    var genre2 = new Genre { Name = "Поэма" };
    db.Genres.AddRange(genre1, genre2);

    var user1 = new User { Name = "Олег", Email = "oleg@mail.ru" };
    var user2 = new User { Name = "Вальдемар", Email = "valdemar@mail.ru" };

    db.Users.Add(user1);
    db.Users.Add(user2);

    var book1 = new Book { Title = "Анна Каренина", YearOfRelease = 1878 };
    var book2 = new Book { Title = "Мертвые Души", YearOfRelease = 1842 };
    var book3 = new Book { Title = "Война и мир", YearOfRelease = 1869 };

    book1.Author = author1;
    book2.Author = author2;
    book3.Author = author1;

    book1.Genres.Add(genre1);
    book2.Genres.Add(genre1);
    book2.Genres.Add(genre2);
    book3.Genres.Add(genre1);

    db.Books.AddRange(book1, book2, book3);

    db.SaveChanges();

    user1.BooksOnHand.Add(book2);
    user2.BooksOnHand.Add(book1);
    user2.BooksOnHand.Add(book2);

    db.SaveChanges();

    // Display seeded data
    Console.WriteLine("=== Список книг в библиотеке ===");
    foreach (var book in db.Books.Include(x => x.Author).Include(x => x.Genres))
    {
        Console.WriteLine($"{book.Title} ({book.YearOfRelease}) - автор {book.Author.LastName}, жанры: {string.Join(", ", book.Genres.Select(g => g.Name))}");
    }

    Console.WriteLine("\n=== Пользователи и книги на руках ===");
    foreach (var user in db.Users.Include(x => x.BooksOnHand))
    {
        Console.WriteLine($"Пользователь: {user.Name} ({user.Email})");
        Console.WriteLine("Книги на руках:");
        foreach (var book in user.BooksOnHand)
            Console.WriteLine($"  - {book.Title} ({book.YearOfRelease})");
    }

    // Initialize repositories
    UserRepository userRepository = new UserRepository(db);
    BookRepository bookRepository = new BookRepository(db);

    Console.WriteLine("\n=== Демонстрация функций репозиториев ===");

    // 1. GetBooksByGenre
    Console.WriteLine("\n1. GetBooksByGenre (жанр 'Роман', годы 1800-1900):");
    var booksByGenre = bookRepository.GetBooksByGenre(genre1, 1800, 1900);
    foreach (var book in booksByGenre)
        Console.WriteLine($"   - {book.Title} ({book.YearOfRelease})");

    // 2. GetCountBooksByAuthor
    Console.WriteLine("\n2. GetCountBooksByAuthor (автор Толстой):");
    int countByAuthor = bookRepository.GetCountBooksByAuthor(author1);
    Console.WriteLine($"   Количество книг: {countByAuthor}");

    // 3. GetCountBooksByGenre
    Console.WriteLine("\n3. GetCountBooksByGenre (жанр 'Роман'):");
    int countByGenre = bookRepository.GetCountBooksByGenre(genre1);
    Console.WriteLine($"   Количество книг: {countByGenre}");

    // 4. IsBookOnLibrary
    Console.WriteLine("\n4. IsBookOnLibrary (автор Толстой, название 'Анна Каренина'):");
    bool isInLibrary = bookRepository.IsBookOnLibrary(author1, "Анна Каренина");
    Console.WriteLine($"   Книга в библиотеке: {isInLibrary}");

    // 5. GetLastRelisedBook
    Console.WriteLine("\n5. GetLastRelisedBook:");
    var lastBook = bookRepository.GetLastRelisedBook();
    Console.WriteLine($"   Последняя вышедшая книга: {lastBook.Title} ({lastBook.YearOfRelease})");

    // 6. GetAllBookOrderByTitle
    Console.WriteLine("\n6. GetAllBookOrderByTitle (сортировка по названию):");
    var booksByTitle = bookRepository.GetAllBookOrderByTitle(author1); // Note: parameter ignored
    foreach (var book in booksByTitle)
        Console.WriteLine($"   - {book.Title}");

    // 7. GetAllBookOrderByYearOfRealise
    Console.WriteLine("\n7. GetAllBookOrderByYearOfRealise (сортировка по году убывания):");
    var booksByYear = bookRepository.GetAllBookOrderByYearOfRealise();
    foreach (var book in booksByYear)
        Console.WriteLine($"   - {book.Title} ({book.YearOfRelease})");

    // 8. IsBookOnHand
    Console.WriteLine("\n8. IsBookOnHand (у пользователя Олег книга 'Мертвые Души'):");
    bool isOnHand = userRepository.IsBookOnHand(user1, book2);
    Console.WriteLine($"   Книга на руках: {isOnHand}");

    // 9. BooksCountOnHandOfUser
    Console.WriteLine("\n9. BooksCountOnHandOfUser (пользователь Вальдемар):");
    int booksOnHandCount = userRepository.BooksCountOnHandOfUser(user2);
    Console.WriteLine($"   Количество книг на руках: {booksOnHandCount}");

    Console.WriteLine("\n=== Демонстрация завершена ===");
}