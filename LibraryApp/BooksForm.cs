using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // Kitapları tablo halinde listeler; ekleme, güncelleme, silme ve arama yapılır
    [DesignerCategory("Code")]
    public class BooksForm : Form
    {
        private readonly User? _currentUser;

        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly ComboBox _cmbFilterCategory = new ComboBox();
        private readonly Button _btnResetFilter;

        private readonly TextBox _txtTitle = new TextBox();
        private readonly TextBox _txtAuthor = new TextBox();
        private readonly NumericUpDown _numPages = new NumericUpDown();
        private readonly ComboBox _cmbCategory = new ComboBox();

        private readonly Label _lblTitleInput;
        private readonly Label _lblAuthorInput;
        private readonly Label _lblPagesInput;
        private readonly Label _lblCategoryInput;

        private readonly Label _lblSummary;
        private readonly Label _lblMode;
        private readonly Label _lblEmpty = new Label();

        private readonly Panel _toolbar = UiHelper.CreateCard();
        private readonly Panel _gridContainer = new Panel();
        private readonly Panel _editor = UiHelper.CreateCard();

        private bool _isRefreshing;

        private sealed class FilterCategoryItem
        {
            public int? CategoryId { get; }
            public string Display { get; }

            public FilterCategoryItem(int? categoryId, string display)
            {
                CategoryId = categoryId;
                Display = display;
            }

            public override string ToString() => Display;
        }

        public BooksForm(User? currentUser = null)
        {
            _currentUser = currentUser;

            UiHelper.SetupForm(this, "Kitaplar", 940, 600, minWidth: 800, minHeight: 540);
            Padding = new Padding(16);

            // --- Orta tablo alanı (Fill) ---
            _gridContainer.Dock = DockStyle.Fill;
            _gridContainer.Padding = new Padding(0, 12, 0, 12);
            _gridContainer.BackColor = DarkTheme.BgBase;
            Controls.Add(_gridContainer);

            Panel gridCard = UiHelper.CreateCard();
            gridCard.Dock = DockStyle.Fill;
            _gridContainer.Controls.Add(gridCard);

            UiHelper.ConfigureGrid(_grid, "Id", "Kitap Adı", "Yazar", "Sayfa", "Tür");
            _grid.Dock = DockStyle.Fill;
            _grid.Columns[0].FillWeight = 14;
            _grid.Columns[1].FillWeight = 36;
            _grid.Columns[2].FillWeight = 28;
            _grid.Columns[3].FillWeight = 14;
            _grid.Columns[4].FillWeight = 22;
            _grid.SelectionChanged += (s, e) => ShowSelected();

            _lblEmpty.Text = "Gösterilecek kitap bulunamadı.";
            _lblEmpty.AutoSize = true;
            _lblEmpty.ForeColor = DarkTheme.TextMuted;
            _lblEmpty.BackColor = DarkTheme.BgSurface;
            _lblEmpty.Visible = false;

            gridCard.Controls.Add(_lblEmpty);
            gridCard.Controls.Add(_grid);
            gridCard.Resize += (s, e) => CenterEmptyLabel(gridCard);

            // --- Üst arama ve filtre çubuğu (Top) ---
            _toolbar.Dock = DockStyle.Top;
            _toolbar.Height = 96;
            Controls.Add(_toolbar);

            Label lblHeader = UiHelper.AddLabel(_toolbar, "Kitap Kataloğu", 14, 12);
            lblHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHeader.ForeColor = DarkTheme.TextPrimary;

            _lblSummary = UiHelper.AddLabel(_toolbar, "Toplam: 0 kitap", _toolbar.ClientSize.Width - 160, 15);
            _lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiHelper.AddControl(_toolbar, _txtSearch, 14, 48, 400);
            _txtSearch.PlaceholderText = "Kitap adı veya yazar ara...";
            _txtSearch.TextChanged += (s, e) => RefreshGrid();

            UiHelper.AddControl(_toolbar, _cmbFilterCategory, 424, 48, 220);
            _cmbFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFilterCategory.SelectedIndexChanged += (s, e) =>
            {
                if (!_isRefreshing) RefreshGrid();
            };

            _btnResetFilter = UiHelper.AddButton(_toolbar, "Sıfırla", 654, 45, 96, (s, e) => ResetFilter());
            _btnResetFilter.Height = 32;
            _toolbar.Resize += (s, e) => LayoutToolbar();

            // --- Alt bilgi giriş ve işlem paneli (Bottom) ---
            _editor.Dock = DockStyle.Bottom;
            _editor.Height = 162;
            Controls.Add(_editor);

            _lblMode = UiHelper.AddLabel(_editor, "Yeni kitap eklemek için alanları doldurun", 14, 12);
            _lblMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblMode.ForeColor = DarkTheme.AccentBlue;

            _lblTitleInput = UiHelper.AddLabel(_editor, "Kitap Adı:", 14, 42);
            UiHelper.AddControl(_editor, _txtTitle, 14, 64, 250);
            _txtTitle.PlaceholderText = "Örn: Kürk Mantolu Madonna";

            _lblAuthorInput = UiHelper.AddLabel(_editor, "Yazar:", 276, 42);
            UiHelper.AddControl(_editor, _txtAuthor, 276, 64, 220);
            _txtAuthor.PlaceholderText = "Örn: Sabahattin Ali";

            _lblPagesInput = UiHelper.AddLabel(_editor, "Sayfa Sayısı:", 508, 42);
            UiHelper.AddControl(_editor, _numPages, 508, 64, 100);
            _numPages.Minimum = 1;
            _numPages.Maximum = Book.MaxPageCount;

            _lblCategoryInput = UiHelper.AddLabel(_editor, "Tür:", 620, 42);
            UiHelper.AddControl(_editor, _cmbCategory, 620, 64, 180);
            _cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbCategory.DisplayMember = "Name";

            UiHelper.AddButton(_editor, "Ekle", 14, 112, 108, (s, e) => AddBook(), DarkTheme.AccentGreen);
            UiHelper.AddButton(_editor, "Güncelle", 132, 112, 108, (s, e) => UpdateBook(), DarkTheme.AccentOrange);
            UiHelper.AddButton(_editor, "Sil", 250, 112, 108, (s, e) => DeleteBook(), DarkTheme.AccentRed);
            UiHelper.AddButton(_editor, "Temizle", 368, 112, 108, (s, e) => ClearInputs());

            Button btnClose = UiHelper.AddButton(_editor, "Kapat", _editor.ClientSize.Width - 122, 112, 108, (s, e) => Close());
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CancelButton = btnClose;

            _editor.Resize += (s, e) => LayoutEditor();

            LoadCategories();
            RefreshGrid();
            LayoutToolbar();
            LayoutEditor();

            Shown += (s, e) =>
            {
                LayoutToolbar();
                LayoutEditor();
                CenterEmptyLabel(gridCard);
                ClearInputs();
            };
        }

        private void LayoutToolbar()
        {
            int pad = 14;
            int gap = 10;
            int resetW = _btnResetFilter.Width;
            int filterW = Math.Max(150, Math.Min(250, _toolbar.ClientSize.Width / 4));
            int searchW = Math.Max(180, _toolbar.ClientSize.Width - (pad * 2) - filterW - resetW - (gap * 2));

            _txtSearch.Location = new Point(pad, 48);
            _txtSearch.Width = searchW;

            _cmbFilterCategory.Location = new Point(pad + searchW + gap, 48);
            _cmbFilterCategory.Width = filterW;

            _btnResetFilter.Location = new Point(_toolbar.ClientSize.Width - pad - resetW, 45);
            _lblSummary.Location = new Point(_toolbar.ClientSize.Width - pad - _lblSummary.Width, 15);
        }

        private void LayoutEditor()
        {
            int pad = 14;
            int gap = 12;
            int usable = Math.Max(400, _editor.ClientSize.Width - (pad * 2) - (gap * 3));

            int titleW = (int)(usable * 0.36);
            int authorW = (int)(usable * 0.30);
            int pagesW = (int)(usable * 0.14);
            int catW = usable - titleW - authorW - pagesW;

            int x1 = pad;
            int x2 = x1 + titleW + gap;
            int x3 = x2 + authorW + gap;
            int x4 = x3 + pagesW + gap;

            _lblTitleInput.Location = new Point(x1, 42);
            _txtTitle.Location = new Point(x1, 64);
            _txtTitle.Width = titleW;

            _lblAuthorInput.Location = new Point(x2, 42);
            _txtAuthor.Location = new Point(x2, 64);
            _txtAuthor.Width = authorW;

            _lblPagesInput.Location = new Point(x3, 42);
            _numPages.Location = new Point(x3, 64);
            _numPages.Width = pagesW;

            _lblCategoryInput.Location = new Point(x4, 42);
            _cmbCategory.Location = new Point(x4, 64);
            _cmbCategory.Width = catW;
        }

        private void CenterEmptyLabel(Control container)
        {
            _lblEmpty.Location = new Point(
                Math.Max(12, (container.ClientSize.Width - _lblEmpty.Width) / 2),
                Math.Max(48, (container.ClientSize.Height - _lblEmpty.Height) / 2));
            _lblEmpty.BringToFront();
        }

        private void LoadCategories()
        {
            _isRefreshing = true;
            try
            {
                _cmbCategory.Items.Clear();
                _cmbFilterCategory.Items.Clear();
                _cmbFilterCategory.Items.Add(new FilterCategoryItem(null, "Tüm Türler"));

                foreach (Category category in DataStore.Categories)
                {
                    _cmbCategory.Items.Add(category);
                    _cmbFilterCategory.Items.Add(new FilterCategoryItem(category.Id, category.Name));
                }

                _cmbFilterCategory.SelectedIndex = 0;
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void ResetFilter()
        {
            _txtSearch.Clear();
            if (_cmbFilterCategory.Items.Count > 0)
            {
                _cmbFilterCategory.SelectedIndex = 0;
            }
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            _isRefreshing = true;
            try
            {
                string search = _txtSearch.Text.Trim();
                int? filterCategoryId = (_cmbFilterCategory.SelectedItem as FilterCategoryItem)?.CategoryId;

                _grid.Rows.Clear();
                foreach (Book book in DataStore.Books)
                {
                    bool matchesCategory = !filterCategoryId.HasValue || book.CategoryId == filterCategoryId.Value;
                    bool matchesSearch = search == ""
                        || book.Title.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                        || book.Author.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (matchesCategory && matchesSearch)
                    {
                        _grid.Rows.Add(book.Id, book.Title, book.Author, book.PageCount, DataStore.GetCategoryName(book.CategoryId));
                    }
                }

                _grid.ClearSelection();
                _lblSummary.Text = _grid.Rows.Count == DataStore.Books.Count
                    ? $"Toplam: {DataStore.Books.Count} kitap"
                    : $"Gösterilen: {_grid.Rows.Count} / {DataStore.Books.Count} kitap";
                _lblSummary.Location = new Point(_toolbar.ClientSize.Width - 14 - _lblSummary.Width, 15);
                _lblEmpty.Visible = _grid.Rows.Count == 0;
                if (_lblEmpty.Parent != null) CenterEmptyLabel(_lblEmpty.Parent);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void ShowSelected()
        {
            if (_isRefreshing) return;

            Book? book = DataStore.FindBook(UiHelper.GetSelectedId(_grid));
            if (book == null)
            {
                UpdateModeLabel(null);
                return;
            }

            _txtTitle.Text = book.Title;
            _txtAuthor.Text = book.Author;
            _numPages.Value = book.PageCount;
            _cmbCategory.SelectedItem = DataStore.FindCategory(book.CategoryId);
            UpdateModeLabel(book);
        }

        private void UpdateModeLabel(Book? selectedBook)
        {
            if (selectedBook == null)
            {
                _lblMode.Text = "Yeni kitap eklemek için alanları doldurun";
                _lblMode.ForeColor = DarkTheme.AccentBlue;
            }
            else
            {
                _lblMode.Text = $"Seçili kitap düzenleniyor  •  Id: #{selectedBook.Id} ({selectedBook.Title})";
                _lblMode.ForeColor = DarkTheme.AccentOrange;
            }
        }

        private bool FillBookFromInputs(Book book)
        {
            Category? category = _cmbCategory.SelectedItem as Category;
            string cleanTitle = Entity.Sanitize(_txtTitle.Text);
            string cleanAuthor = Entity.Sanitize(_txtAuthor.Text);

            if (cleanTitle == "" || cleanAuthor == "")
            {
                UiHelper.Warn("Kitap adı ve yazar boş olamaz.");
                return false;
            }
            if (category == null)
            {
                UiHelper.Warn("Lütfen bir kitap türü seçin. (Hiç tür yoksa önce 'Kitap Türleri' ekranından ekleyin.)");
                return false;
            }

            book.Title = cleanTitle;
            book.Author = cleanAuthor;
            book.PageCount = (int)_numPages.Value;
            book.CategoryId = category.Id;
            return true;
        }

        private void AddBook()
        {
            Book book = new Book();
            if (!FillBookFromInputs(book)) return;

            DataStore.AddBook(book);
            DataStore.AddLog(_currentUser, "Kitap Ekleme", $"\"{book.Title}\" ({book.Author}) eklendi.");
            RefreshGrid();
            ClearInputs();
        }

        private void UpdateBook()
        {
            Book? book = DataStore.FindBook(UiHelper.GetSelectedId(_grid));
            if (book == null)
            {
                UiHelper.Warn("Önce tablodan güncellenecek kitabı seçin.");
                return;
            }
            if (!FillBookFromInputs(book)) return;

            DataStore.SaveBooks();
            DataStore.AddLog(_currentUser, "Kitap Güncelleme", $"Id #{book.Id} - \"{book.Title}\" güncellendi.");
            RefreshGrid();
            ClearInputs();
        }

        private void DeleteBook()
        {
            Book? book = DataStore.FindBook(UiHelper.GetSelectedId(_grid));
            if (book == null)
            {
                UiHelper.Warn("Önce tablodan silinecek kitabı seçin.");
                return;
            }
            if (!UiHelper.Confirm($"\"{book.Title}\" kitabı silinsin mi?")) return;

            DataStore.DeleteBook(book.Id);
            DataStore.AddLog(_currentUser, "Kitap Silme", $"Id #{book.Id} - \"{book.Title}\" silindi.");
            RefreshGrid();
            ClearInputs();
        }

        private void ClearInputs()
        {
            _txtTitle.Clear();
            _txtAuthor.Clear();
            _numPages.Value = 1;
            _cmbCategory.SelectedIndex = -1;
            _grid.ClearSelection();
            UpdateModeLabel(null);
        }
    }
}