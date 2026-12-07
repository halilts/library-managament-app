namespace LibraryApp
{
    // Tüm kayıt türlerinin ortak taban sınıfı (Inheritance).
    // User, Category ve Book sınıfları "Id" özelliğini buradan miras alır.
    public class Entity
    {
        public int Id { get; set; }

        // Dosyada alanları '|' karakteriyle ayırdığımız için, kullanıcı bu karakteri yazarsa '/' yapıyoruz.
        // Satır sonu karakterlerini (\r, \n) de temizleyerek satır bazlı dosya yapısının bozulmasını önlüyoruz.
        public static string Sanitize(string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("|", "/").Replace("\r\n", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // protected: yalnızca bu sınıfın içinden ve alt sınıflardan çağrılabilir.
        protected static string Clean(string? text)
        {
            return Sanitize(text);
        }

        protected static string SanitizeSecret(string? text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            return text.Replace("|", "/").Replace("\r", "").Replace("\n", "");
        }
    }

    // ------------------------------------------------------------------
    // Kullanıcı  ->  users.txt   (satır: Id|AdSoyad|KullaniciAdi|Sifre)
    // ------------------------------------------------------------------
    public class User : Entity
    {
        // private alanlar (_camelCase) + public özellikler (PascalCase) = Encapsulation
        private string _fullName = string.Empty;
        private string _username = string.Empty;
        private string _password = string.Empty;

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = Clean(value); }
        }

        public string Username
        {
            get { return _username; }
            set { _username = Clean(value); }
        }

        public string Password
        {
            get { return _password; }
            set { _password = SanitizeSecret(value); }
        }

        // Nesneyi dosyaya yazılacak tek bir satıra çevirir
        public string ToLine()
        {
            return $"{Id}|{FullName}|{Username}|{Password}";
        }

        // Dosyadaki bir satırdan nesne üretir; satır bozuksa null döner
        public static User? FromLine(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string[] parts = line.Split('|');
            if (parts.Length != 4) return null;
            if (!int.TryParse(parts[0], out int id)) return null;

            User user = new User();
            user.Id = id;
            user.FullName = parts[1];
            user.Username = parts[2];
            user.Password = parts[3];
            return user;
        }
    }

    // ------------------------------------------------------------------
    // Kitap türü  ->  categories.txt   (satır: Id|TurAdi)
    // ------------------------------------------------------------------
    public class Category : Entity
    {
        private string _name = string.Empty;

        public string Name
        {
            get { return _name; }
            set { _name = Clean(value); }
        }

        public string ToLine()
        {
            return $"{Id}|{Name}";
        }

        public override string ToString()
        {
            return Name;
        }

        public static Category? FromLine(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string[] parts = line.Split('|');
            if (parts.Length != 2) return null;
            if (!int.TryParse(parts[0], out int id)) return null;

            Category category = new Category();
            category.Id = id;
            category.Name = parts[1];
            return category;
        }
    }

    // ------------------------------------------------------------------
    // Kitap  ->  books.txt   (satır: Id|KitapAdi|Yazar|SayfaSayisi|TurId)
    // ------------------------------------------------------------------
    public class Book : Entity
    {
        // const: değeri hiçbir zaman değişmeyen sabit
        public const int MaxPageCount = 5000;

        private string _title = string.Empty;
        private string _author = string.Empty;
        private int _pageCount = 1;

        public string Title
        {
            get { return _title; }
            set { _title = Clean(value); }
        }

        public string Author
        {
            get { return _author; }
            set { _author = Clean(value); }
        }

        // Setter içinde doğrulama: sayfa sayısı hep 1 ile MaxPageCount arasında kalır
        public int PageCount
        {
            get { return _pageCount; }
            set
            {
                if (value < 1) _pageCount = 1;
                else if (value > MaxPageCount) _pageCount = MaxPageCount;
                else _pageCount = value;
            }
        }

        // Kitabın türünü adıyla değil Id'siyle saklarız.
        // Bu Id, categories.txt dosyasındaki bir türe bağlanır (veritabanındaki "foreign key" mantığı).
        public int CategoryId { get; set; }

        public string ToLine()
        {
            return $"{Id}|{Title}|{Author}|{PageCount}|{CategoryId}";
        }

        public static Book? FromLine(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string[] parts = line.Split('|');
            if (parts.Length != 5) return null;
            if (!int.TryParse(parts[0], out int id)) return null;
            if (!int.TryParse(parts[3], out int pageCount)) return null;
            if (!int.TryParse(parts[4], out int categoryId)) return null;

            Book book = new Book();
            book.Id = id;
            book.Title = parts[1];
            book.Author = parts[2];
            book.PageCount = pageCount;
            book.CategoryId = categoryId;
            return book;
        }
    }

    // ------------------------------------------------------------------
    // Kullanıcı işlem kaydı  ->  logs.txt   (satır: Id|UserId|KullaniciAdi|IslemTuru|Detay|Tarih)
    // ------------------------------------------------------------------
    public class ActivityLog : Entity
    {
        private string _username = string.Empty;
        private string _actionType = string.Empty;
        private string _detail = string.Empty;
        private string _timestamp = string.Empty;

        public int UserId { get; set; }

        public string Username
        {
            get { return _username; }
            set { _username = Clean(value); }
        }

        public string ActionType
        {
            get { return _actionType; }
            set { _actionType = Clean(value); }
        }

        public string Detail
        {
            get { return _detail; }
            set { _detail = Clean(value); }
        }

        public string Timestamp
        {
            get { return _timestamp; }
            set { _timestamp = Clean(value); }
        }

        public string ToLine()
        {
            return $"{Id}|{UserId}|{Username}|{ActionType}|{Detail}|{Timestamp}";
        }

        public static ActivityLog? FromLine(string? line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string[] parts = line.Split('|');
            if (parts.Length != 6) return null;
            if (!int.TryParse(parts[0], out int id)) return null;
            if (!int.TryParse(parts[1], out int userId)) return null;

            ActivityLog log = new ActivityLog();
            log.Id = id;
            log.UserId = userId;
            log.Username = parts[2];
            log.ActionType = parts[3];
            log.Detail = parts[4];
            log.Timestamp = parts[5];
            return log;
        }
    }
}