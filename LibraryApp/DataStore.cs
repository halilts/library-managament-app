using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LibraryApp
{
    // Tüm verilerin (kullanıcılar, kitap türleri, kitaplar, işlem logları) bellekte tutulduğu ve
    // metin dosyalarına okunup yazıldığı sınıf.
    // "static" olduğu için new ile üretilmez; her formdan DataStore.Books gibi doğrudan erişilir.
    public static class DataStore
    {
        // Varsayılan olarak dosyalar, programın (exe) yanındaki "Data" klasöründe tutulur
        private static string _folder = Path.Combine(AppContext.BaseDirectory, "Data");
        private static string _usersFile = Path.Combine(_folder, "users.txt");
        private static string _categoriesFile = Path.Combine(_folder, "categories.txt");
        private static string _booksFile = Path.Combine(_folder, "books.txt");
        private static string _logsFile = Path.Combine(_folder, "logs.txt");

        public static Action<string>? ErrorHandler { get; set; }

        public static List<User> Users { get; } = new List<User>();
        public static List<Category> Categories { get; } = new List<Category>();
        public static List<Book> Books { get; } = new List<Book>();
        public static List<ActivityLog> Logs { get; } = new List<ActivityLog>();

        public static void SetDataFolder(string folderPath)
        {
            _folder = folderPath;
            _usersFile = Path.Combine(_folder, "users.txt");
            _categoriesFile = Path.Combine(_folder, "categories.txt");
            _booksFile = Path.Combine(_folder, "books.txt");
            _logsFile = Path.Combine(_folder, "logs.txt");
        }

        private static void NotifyError(string message)
        {
            if (ErrorHandler != null)
            {
                ErrorHandler(message);
                return;
            }
            UiHelper.Error(message);
        }

        // ------------------------------------------------------------
        // Dosyalardan okuma
        // ------------------------------------------------------------

        public static void Load()
        {
            try
            {
                Directory.CreateDirectory(_folder);

                Users.Clear();
                foreach (string line in ReadLines(_usersFile))
                {
                    User? user = User.FromLine(line);
                    if (user != null) Users.Add(user);
                }

                Categories.Clear();
                foreach (string line in ReadLines(_categoriesFile))
                {
                    Category? category = Category.FromLine(line);
                    if (category != null) Categories.Add(category);
                }

                Books.Clear();
                foreach (string line in ReadLines(_booksFile))
                {
                    Book? book = Book.FromLine(line);
                    if (book != null) Books.Add(book);
                }

                Logs.Clear();
                foreach (string line in ReadLines(_logsFile))
                {
                    ActivityLog? log = ActivityLog.FromLine(line);
                    if (log != null) Logs.Add(log);
                }

                // Program ilk kez çalışıyorsa (categories.txt henüz yoksa) hazır birkaç tür ekle
                if (!File.Exists(_categoriesFile))
                {
                    foreach (string name in new string[] { "Roman", "Bilim Kurgu", "Tarih", "Çocuk" })
                    {
                        Category category = new Category();
                        category.Name = name;
                        AddCategory(category);
                    }
                }
            }
            catch (Exception ex)
            {
                NotifyError("Dosyalar okunamadı: " + ex.Message);
            }
        }

        // Dosya varsa satırlarını, yoksa boş bir dizi döndürür
        private static string[] ReadLines(string path)
        {
            return File.Exists(path) ? File.ReadAllLines(path, Encoding.UTF8) : Array.Empty<string>();
        }

        // ------------------------------------------------------------
        // Dosyalara yazma
        // ------------------------------------------------------------

        public static void SaveUsers()
        {
            List<string> lines = new List<string>();
            foreach (User user in Users) lines.Add(user.ToLine());
            WriteLines(_usersFile, lines);
        }

        public static void SaveCategories()
        {
            List<string> lines = new List<string>();
            foreach (Category category in Categories) lines.Add(category.ToLine());
            WriteLines(_categoriesFile, lines);
        }

        public static void SaveBooks()
        {
            List<string> lines = new List<string>();
            foreach (Book book in Books) lines.Add(book.ToLine());
            WriteLines(_booksFile, lines);
        }

        public static void SaveLogs()
        {
            List<string> lines = new List<string>();
            foreach (ActivityLog log in Logs) lines.Add(log.ToLine());
            WriteLines(_logsFile, lines);
        }

        // Her satır dosyada bir kayıt olur. Dosya kilitliyse / yazma izni yoksa program çökmesin diye try-catch kullanıyoruz.
        private static void WriteLines(string path, List<string> lines)
        {
            try
            {
                Directory.CreateDirectory(_folder);
                File.WriteAllLines(path, lines, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                NotifyError("Dosyaya yazılamadı: " + ex.Message);
            }
        }

        // ------------------------------------------------------------
        // Yardımcı metotlar
        // ------------------------------------------------------------

        // Yeni kayda verilecek Id: mevcut en büyük Id + 1.
        // Parametre IEnumerable<Entity> olduğu için User, Category, Book ve ActivityLog listelerinin hepsi gönderilebilir.
        private static int NextId(IEnumerable<Entity> items)
        {
            int maxId = 0;
            foreach (Entity item in items)
            {
                if (item.Id > maxId) maxId = item.Id;
            }
            return maxId + 1;
        }

        // ------------------------------------------------------------
        // İşlem logları
        // ------------------------------------------------------------

        public static void AddLog(User? actor, string actionType, string detail)
        {
            ActivityLog log = new ActivityLog();
            log.Id = NextId(Logs);
            log.UserId = actor?.Id ?? 0;
            log.Username = string.IsNullOrWhiteSpace(actor?.Username) ? "sistem" : actor!.Username;
            log.ActionType = actionType;
            log.Detail = detail;
            log.Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Logs.Add(log);
            SaveLogs();
        }

        public static List<ActivityLog> GetLogsForUser(int userId)
        {
            return Logs.FindAll(l => l.UserId == userId);
        }

        // ------------------------------------------------------------
        // Kullanıcı işlemleri
        // ------------------------------------------------------------

        public static User? FindUser(string? username)
        {
            string normalized = Entity.Sanitize(username);
            if (normalized == "") return null;

            return Users.Find(u => string.Equals(u.Username, normalized, StringComparison.OrdinalIgnoreCase));
        }

        public static User? FindUserById(int id)
        {
            return Users.Find(u => u.Id == id);
        }

        public static void AddUser(string fullName, string username, string password)
        {
            User user = new User();
            user.Id = NextId(Users);
            user.FullName = fullName;
            user.Username = username;
            user.Password = password;
            Users.Add(user);
            SaveUsers();
        }

        public static void DeleteUser(int id)
        {
            Users.RemoveAll(u => u.Id == id);
            SaveUsers();
        }

        public static User? Login(string? username, string? password)
        {
            if (string.IsNullOrEmpty(password)) return null;
            User? user = FindUser(username);
            if (user != null && user.Password == password)
            {
                return user;
            }
            return null;
        }

        // ------------------------------------------------------------
        // Kitap türü işlemleri
        // ------------------------------------------------------------

        public static Category? FindCategory(int id)
        {
            return Categories.Find(c => c.Id == id);
        }

        public static Category? FindCategoryByName(string? name)
        {
            string normalized = Entity.Sanitize(name);
            if (normalized == "") return null;
            return Categories.Find(c => string.Equals(c.Name, normalized, StringComparison.OrdinalIgnoreCase));
        }

        public static string GetCategoryName(int categoryId)
        {
            return FindCategory(categoryId)?.Name ?? "(silinmiş tür)";
        }

        public static int CountBooksInCategory(int categoryId)
        {
            int count = 0;
            foreach (Book book in Books)
            {
                if (book.CategoryId == categoryId) count++;
            }
            return count;
        }

        public static int GetTotalPageCount()
        {
            int total = 0;
            foreach (Book book in Books)
            {
                total += book.PageCount;
            }
            return total;
        }

        public static void AddCategory(Category category)
        {
            category.Id = NextId(Categories);
            Categories.Add(category);
            SaveCategories();
        }

        public static void DeleteCategory(int id)
        {
            Categories.RemoveAll(c => c.Id == id);
            SaveCategories();
        }

        // ------------------------------------------------------------
        // Kitap işlemleri
        // ------------------------------------------------------------

        public static Book? FindBook(int id)
        {
            return Books.Find(b => b.Id == id);
        }

        public static void AddBook(Book book)
        {
            book.Id = NextId(Books);
            Books.Add(book);
            SaveBooks();
        }

        public static void DeleteBook(int id)
        {
            Books.RemoveAll(b => b.Id == id);
            SaveBooks();
        }
    }
}