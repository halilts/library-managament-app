using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // Kitap türleri için ayrı tablo (categories.txt). Ekleme, güncelleme ve silme yapılır.
    [DesignerCategory("Code")]
    public class CategoriesForm : Form
    {
        private readonly User? _currentUser;

        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly TextBox _txtName = new TextBox();

        private readonly Label _lblSummary;
        private readonly Label _lblMode;
        private readonly Label _lblEmpty = new Label();

        private readonly Panel _toolbar = UiHelper.CreateCard();
        private readonly Panel _gridContainer = new Panel();
        private readonly Panel _editor = UiHelper.CreateCard();

        private bool _isRefreshing;

        public CategoriesForm(User? currentUser = null)
        {
            _currentUser = currentUser;

            UiHelper.SetupForm(this, "Kitap Türleri", 680, 500, minWidth: 600, minHeight: 460);
            Padding = new Padding(16);

            // --- Orta tablo alanı (Fill) ---
            _gridContainer.Dock = DockStyle.Fill;
            _gridContainer.Padding = new Padding(0, 12, 0, 12);
            _gridContainer.BackColor = DarkTheme.BgBase;
            Controls.Add(_gridContainer);

            Panel gridCard = UiHelper.CreateCard();
            gridCard.Dock = DockStyle.Fill;
            _gridContainer.Controls.Add(gridCard);

            UiHelper.ConfigureGrid(_grid, "Id", "Tür Adı", "Kitap Sayısı");
            _grid.Dock = DockStyle.Fill;
            _grid.Columns[0].FillWeight = 16;
            _grid.Columns[1].FillWeight = 58;
            _grid.Columns[2].FillWeight = 26;
            _grid.SelectionChanged += (s, e) => ShowSelected();

            _lblEmpty.Text = "Gösterilecek kitap türü bulunamadı.";
            _lblEmpty.AutoSize = true;
            _lblEmpty.ForeColor = DarkTheme.TextMuted;
            _lblEmpty.BackColor = DarkTheme.BgSurface;
            _lblEmpty.Visible = false;

            gridCard.Controls.Add(_lblEmpty);
            gridCard.Controls.Add(_grid);
            gridCard.Resize += (s, e) => CenterEmptyLabel(gridCard);

            // --- Üst başlık ve arama çubuğu (Top) ---
            _toolbar.Dock = DockStyle.Top;
            _toolbar.Height = 92;
            Controls.Add(_toolbar);

            Label lblHeader = UiHelper.AddLabel(_toolbar, "Kitap Türleri", 14, 12);
            lblHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHeader.ForeColor = DarkTheme.TextPrimary;

            _lblSummary = UiHelper.AddLabel(_toolbar, "Toplam: 0 tür", _toolbar.ClientSize.Width - 130, 15);
            _lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiHelper.AddControl(_toolbar, _txtSearch, 14, 48, _toolbar.ClientSize.Width - 28);
            _txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _txtSearch.PlaceholderText = "Tür adı ara...";
            _txtSearch.TextChanged += (s, e) => RefreshGrid();

            _toolbar.Resize += (s, e) =>
            {
                _lblSummary.Location = new Point(_toolbar.ClientSize.Width - 14 - _lblSummary.Width, 15);
            };

            // --- Alt bilgi giriş ve işlem paneli (Bottom) ---
            _editor.Dock = DockStyle.Bottom;
            _editor.Height = 152;
            Controls.Add(_editor);

            _lblMode = UiHelper.AddLabel(_editor, "Yeni tür eklemek için tür adını yazın", 14, 12);
            _lblMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblMode.ForeColor = DarkTheme.AccentGreen;

            UiHelper.AddLabel(_editor, "Tür Adı:", 14, 40);
            UiHelper.AddControl(_editor, _txtName, 14, 62, _editor.ClientSize.Width - 28);
            _txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _txtName.PlaceholderText = "Örn: Polisiye";

            UiHelper.AddButton(_editor, "Ekle", 14, 104, 96, (s, e) => AddCategory(), DarkTheme.AccentGreen);
            UiHelper.AddButton(_editor, "Güncelle", 118, 104, 96, (s, e) => UpdateCategory(), DarkTheme.AccentOrange);
            UiHelper.AddButton(_editor, "Sil", 222, 104, 96, (s, e) => DeleteCategory(), DarkTheme.AccentRed);
            UiHelper.AddButton(_editor, "Temizle", 326, 104, 96, (s, e) => ClearInputs());

            Button btnClose = UiHelper.AddButton(_editor, "Kapat", _editor.ClientSize.Width - 110, 104, 96, (s, e) => Close());
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CancelButton = btnClose;

            RefreshGrid();
            Shown += (s, e) =>
            {
                CenterEmptyLabel(gridCard);
                ClearInputs();
            };
        }

        private void CenterEmptyLabel(Control container)
        {
            _lblEmpty.Location = new Point(
                Math.Max(12, (container.ClientSize.Width - _lblEmpty.Width) / 2),
                Math.Max(48, (container.ClientSize.Height - _lblEmpty.Height) / 2));
            _lblEmpty.BringToFront();
        }

        private void RefreshGrid()
        {
            _isRefreshing = true;
            try
            {
                string search = _txtSearch.Text.Trim();
                _grid.Rows.Clear();

                foreach (Category category in DataStore.Categories)
                {
                    bool match = search == "" || category.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                    if (match)
                    {
                        _grid.Rows.Add(category.Id, category.Name, DataStore.CountBooksInCategory(category.Id));
                    }
                }

                _grid.ClearSelection();
                _lblSummary.Text = _grid.Rows.Count == DataStore.Categories.Count
                    ? $"Toplam: {DataStore.Categories.Count} tür"
                    : $"Gösterilen: {_grid.Rows.Count} / {DataStore.Categories.Count} tür";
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

            Category? category = DataStore.FindCategory(UiHelper.GetSelectedId(_grid));
            if (category == null)
            {
                UpdateModeLabel(null);
                return;
            }

            _txtName.Text = category.Name;
            UpdateModeLabel(category);
        }

        private void UpdateModeLabel(Category? selectedCategory)
        {
            if (selectedCategory == null)
            {
                _lblMode.Text = "Yeni tür eklemek için tür adını yazın";
                _lblMode.ForeColor = DarkTheme.AccentGreen;
            }
            else
            {
                _lblMode.Text = $"Seçili tür düzenleniyor  •  Id: #{selectedCategory.Id} ({selectedCategory.Name})";
                _lblMode.ForeColor = DarkTheme.AccentOrange;
            }
        }

        private void AddCategory()
        {
            string name = Entity.Sanitize(_txtName.Text);
            if (name == "")
            {
                UiHelper.Warn("Tür adı boş olamaz.");
                return;
            }
            if (DataStore.FindCategoryByName(name) != null)
            {
                UiHelper.Warn("Bu isimde bir tür zaten var.");
                return;
            }

            Category category = new Category();
            category.Name = name;
            DataStore.AddCategory(category);
            DataStore.AddLog(_currentUser, "Tür Ekleme", $"\"{category.Name}\" türü eklendi.");

            RefreshGrid();
            ClearInputs();
        }

        private void UpdateCategory()
        {
            Category? category = DataStore.FindCategory(UiHelper.GetSelectedId(_grid));
            if (category == null)
            {
                UiHelper.Warn("Önce tablodan güncellenecek türü seçin.");
                return;
            }

            string name = Entity.Sanitize(_txtName.Text);
            if (name == "")
            {
                UiHelper.Warn("Tür adı boş olamaz.");
                return;
            }

            Category? sameName = DataStore.FindCategoryByName(name);
            if (sameName != null && sameName.Id != category.Id)
            {
                UiHelper.Warn("Bu isimde başka bir tür zaten var.");
                return;
            }

            string oldName = category.Name;
            category.Name = name;
            DataStore.SaveCategories();
            DataStore.AddLog(_currentUser, "Tür Güncelleme", $"Id #{category.Id} - \"{oldName}\" -> \"{category.Name}\" olarak güncellendi.");

            RefreshGrid();
            ClearInputs();
        }

        private void DeleteCategory()
        {
            Category? category = DataStore.FindCategory(UiHelper.GetSelectedId(_grid));
            if (category == null)
            {
                UiHelper.Warn("Önce tablodan silinecek türü seçin.");
                return;
            }

            int bookCount = DataStore.CountBooksInCategory(category.Id);
            if (bookCount > 0)
            {
                UiHelper.Warn($"Bu türde {bookCount} kitap var. Önce bu kitapları silin veya başka bir türe taşıyın.");
                return;
            }
            if (!UiHelper.Confirm($"\"{category.Name}\" türü silinsin mi?")) return;

            DataStore.DeleteCategory(category.Id);
            DataStore.AddLog(_currentUser, "Tür Silme", $"Id #{category.Id} - \"{category.Name}\" türü silindi.");
            RefreshGrid();
            ClearInputs();
        }

        private void ClearInputs()
        {
            _txtName.Clear();
            _grid.ClearSelection();
            UpdateModeLabel(null);
        }
    }
}