using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace library
{
    class Program
    {
        static void Main()
        {
            List<Book> books = new List<Book>{};
            int a = 0;
            
            while (a != 7)
            {
                System.Console.WriteLine("==меню==");
                System.Console.WriteLine("1 - добавить книгу");
                System.Console.WriteLine("2 - найти по названию");
                System.Console.WriteLine("3 - найти по автрору");
                System.Console.WriteLine("4 - найти по году");
                System.Console.WriteLine("5 - найти по жанру");
                System.Console.WriteLine("6 - выписать все книги в файл");
                System.Console.WriteLine("7 - выход");
                System.Console.WriteLine("===============================================================================");
                IEnumerable<Book> result =  new List<Book>();
                a = Convert.ToInt32(Console.ReadLine());
                switch (a)
                {
                    case 1 :
                    {
                        System.Console.WriteLine("введи название кники");
                        string title = Console.ReadLine();
                        System.Console.WriteLine("введи имя автора");
                        string name_author = Console.ReadLine();
                        System.Console.WriteLine("введи год издания");
                        int year = Convert.ToInt32(Console.ReadLine());
                        System.Console.WriteLine("введи жанр");
                        string genre = Console.ReadLine();
                        Book newBook = new Book( title , name_author , year , genre);
                        books.Add(newBook);
                        System.Console.WriteLine("книга добавдена");
                        break;

                    }
                    case 2:
                        {
                            System.Console.WriteLine("введи название книги:");
                            string title = Console.ReadLine().Trim();
                            result = books.Where(b => b.title.Contains(title, StringComparison.OrdinalIgnoreCase));
                            foreach(var book in result)
                            {
                            System.Console.WriteLine($"название {book.title} автор {book.name_author} год {book.year} жанр {book.genre}");    
                            }
                            break;

                        }
                    case 3:
                        {
                            System.Console.WriteLine("введи имя автора:");
                            string name_author = Console.ReadLine().Trim();
                            result = books.Where(b => b.name_author.Contains(name_author,StringComparison.OrdinalIgnoreCase));
                            foreach(var book in result)
                            {
                            System.Console.WriteLine($"название {book.title} автор {book.name_author} год {book.year} жанр {book.genre}");    
                            }
                            break;
                        }
                    case 4:
                        {
                            System.Console.WriteLine("введи год издания книги:");
                            int year = Convert.ToInt32(Console.ReadLine().Trim());
                            result = books.Where(b => b.year == year);
                            foreach(var book in result)
                            {
                            System.Console.WriteLine($"название {book.title} автор {book.name_author} год {book.year} жанр {book.genre}");    
                            }
                            break;
                        }
                    case 5:
                        {
                            System.Console.WriteLine("введи жанр книги:");
                            string genre = Console.ReadLine().Trim();
                            result = books.Where(b => b.genre.Contains(genre, StringComparison.OrdinalIgnoreCase));
                            foreach(var book in result)
                            {
                            System.Console.WriteLine($"название {book.title} автор {book.name_author} год {book.year} жанр {book.genre}");    
                            }
                            break;
                        }

                    case 6:
                        {
                            try
                            {
                                using(StreamWriter writer = new StreamWriter("books.txt"))
                                {
                                    foreach(var book in books)
                                    {
                                        writer.WriteLine(book.title + book.name_author + book.year + book.genre);
                                    }    
                                }
                            }
                            catch(Exception ex)
                            {
                                System.Console.WriteLine("ошибка при записи");
                            }
                            break;
                        }

                    case 7:
                        {
                            break;
                        }
                        default: System.Console.WriteLine("нет такого варианта");
                        break;
                }
            }
            
        }
    }
    class Book
    {
        public string title;
        public string name_author;
        public int year;
        public string genre;
        public Book(string title,string name_author, int year, string genre)
        {
            this.title = title;
            this.name_author=name_author;
            this.year=year;
            this.genre=genre;
        }
    }
}



