using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // Kullanıcıları tablo halinde listeler; ekleme, güncelleme, silme ve arama yapılır
    [DesignerCategory("Code")]
    public class UsersForm : Form
    {
        private readonly User? _currentUser;

        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly TextBox _txtFullName = new TextBox();
        private readonly TextBox _txtUsername = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly Button _btnTogglePassword;

        private readonly Label _lblFullNameInput;
        private readonly Label _lblUsernameInput;
        private readonly Label _lblPasswordInput;

        private readonly Label _lblSummary;
        private readonly Label _lblMode;
        private readonly Label _lblEmpty = new Label();

        private readonly Panel _toolbar = UiHelper.CreateCard();
        private readonly Panel _gridContainer = new Panel();
        private readonly Panel _editor = UiHelper.CreateCard();

        private readonly int _currentUserId;
        private bool _isRefreshing;

        public UsersForm(int currentUserId = 0, User? currentUser = null)
        {
            _currentUserId = currentUserId;
            _currentUser = currentUser;

            UiHelper.SetupForm(this, "Kullanıcılar", 860, 560, minWidth: 720, minHeight: 500);
            Padding = new Padding(16);

            // --- Orta tablo alanı (Fill) ---
            _gridContainer.Dock = DockStyle.Fill;
            _gridContainer.Padding = new Padding(0, 12, 0, 12);
            _gridContainer.BackColor = DarkTheme.BgBase;
            Controls.Add(_gridContainer);

            Panel gridCard = UiHelper.CreateCard();
            gridCard.Dock = DockStyle.Fill;
            _gridContainer.Controls.Add(gridCard);

            UiHelper.ConfigureGrid(_grid, "Id", "Ad Soyad", "Kullanıcı Adı", "Durum");
            _grid.Dock = DockStyle.Fill;
            _grid.Columns[0].FillWeight = 14;
            _grid.Columns[1].FillWeight = 36;
            _grid.Columns[2].FillWeight = 28;
            _grid.Columns[3].FillWeight = 22;
            _grid.SelectionChanged += (s, e) => ShowSelected();

            _lblEmpty.Text = "Gösterilecek kullanıcı bulunamadı.";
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

            Label lblHeader = UiHelper.AddLabel(_toolbar, "Kullanıcı Listesi", 14, 12);
            lblHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHeader.ForeColor = DarkTheme.TextPrimary;

            _lblSummary = UiHelper.AddLabel(_toolbar, "Toplam: 0 kullanıcı", _toolbar.ClientSize.Width - 160, 15);
            _lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiHelper.AddControl(_toolbar, _txtSearch, 14, 48, _toolbar.ClientSize.Width - 28);
            _txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _txtSearch.PlaceholderText = "Ad soyad veya kullanıcı adı ara...";
            _txtSearch.TextChanged += (s, e) => RefreshGrid();

            _toolbar.Resize += (s, e) =>
            {
                _lblSummary.Location = new Point(_toolbar.ClientSize.Width - 14 - _lblSummary.Width, 15);
            };

            // --- Alt bilgi giriş ve işlem paneli (Bottom) ---
            _editor.Dock = DockStyle.Bottom;
            _editor.Height = 162;
            Controls.Add(_editor);

            _lblMode = UiHelper.AddLabel(_editor, "Yeni kullanıcı eklemek için alanları doldurun", 14, 12);
            _lblMode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblMode.ForeColor = DarkTheme.AccentBlue;

            _lblFullNameInput = UiHelper.AddLabel(_editor, "Ad Soyad:", 14, 42);
            UiHelper.AddControl(_editor, _txtFullName, 14, 64, 240);
            _txtFullName.PlaceholderText = "Örn: Ahmet Yılmaz";

            _lblUsernameInput = UiHelper.AddLabel(_editor, "Kullanıcı Adı:", 266, 42);
            UiHelper.AddControl(_editor, _txtUsername, 266, 64, 200);
            _txtUsername.PlaceholderText = "Benzersiz kullanıcı adı";

            _lblPasswordInput = UiHelper.AddLabel(_editor, "Şifre (en az 4 karakter):", 478, 42);
            UiHelper.AddControl(_editor, _txtPassword, 478, 64, 140);
            _txtPassword.PlaceholderText = "En az 4 karakter";
            _txtPassword.UseSystemPasswordChar = true;

            _btnTogglePassword = UiHelper.AddButton(_editor, "Göster", 624, 63, 68, (s, e) =>
            {
                bool hidden = _txtPassword.UseSystemPasswordChar;
                _txtPassword.UseSystemPasswordChar = !hidden;
                ((Button)s!).Text = hidden ? "Gizle" : "Göster";
            });
            _btnTogglePassword.Height = _txtPassword.Height + 2;

            UiHelper.AddButton(_editor, "Ekle", 14, 112, 102, (s, e) => AddUser(), DarkTheme.AccentGreen);
            UiHelper.AddButton(_editor, "Güncelle", 124, 112, 102, (s, e) => UpdateUser(), DarkTheme.AccentOrange);
            UiHelper.AddButton(_editor, "Sil", 234, 112, 102, (s, e) => DeleteUser(), DarkTheme.AccentRed);
            UiHelper.AddButton(_editor, "Temizle", 344, 112, 102, (s, e) => ClearInputs());

            Button btnClose = UiHelper.AddButton(_editor, "Kapat", _editor.ClientSize.Width - 116, 112, 102, (s, e) => Close());
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            CancelButton = btnClose;

            _editor.Resize += (s, e) => LayoutEditor();

            RefreshGrid();
            LayoutEditor();

            Shown += (s, e) =>
            {
                LayoutEditor();
                CenterEmptyLabel(gridCard);
                ClearInputs();
            };
        }

        private void LayoutEditor()
        {
            int pad = 14;
            int gap = 12;
            int toggleGap = 6;
            int toggleW = _btnTogglePassword.Width;
            int usable = Math.Max(360, _editor.ClientSize.Width - (pad * 2) - (gap * 2));

            int fullNameW = (int)(usable * 0.36);
            int usernameW = (int)(usable * 0.30);
            int passTotalW = usable - fullNameW - usernameW;
            int passBoxW = Math.Max(80, passTotalW - toggleW - toggleGap);

            int x1 = pad;
            int x2 = x1 + fullNameW + gap;
            int x3 = x2 + usernameW + gap;

            _lblFullNameInput.Location = new Point(x1, 42);
            _txtFullName.Location = new Point(x1, 64);
            _txtFullName.Width = fullNameW;

            _lblUsernameInput.Location = new Point(x2, 42);
            _txtUsername.Location = new Point(x2, 64);
            _txtUsername.Width = usernameW;

            _lblPasswordInput.Location = new Point(x3, 42);
            _txtPassword.Location = new Point(x3, 64);
            _txtPassword.Width = passBoxW;

            _btnTogglePassword.Location = new Point(x3 + passBoxW + toggleGap, 63);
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

                foreach (User user in DataStore.Users)
                {
                    bool match = search == ""
                        || user.FullName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                        || user.Username.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (match)
                    {
                        string status = user.Id == _currentUserId ? "Aktif Oturum" : "Kayıtlı";
                        _grid.Rows.Add(user.Id, user.FullName, user.Username, status);
                    }
                }

                _grid.ClearSelection();
                _lblSummary.Text = _grid.Rows.Count == DataStore.Users.Count
                    ? $"Toplam: {DataStore.Users.Count} kullanıcı"
                    : $"Gösterilen: {_grid.Rows.Count} / {DataStore.Users.Count} kullanıcı";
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

            User? user = DataStore.FindUserById(UiHelper.GetSelectedId(_grid));
            if (user == null)
            {
                UpdateModeLabel(null);
                return;
            }

            _txtFullName.Text = user.FullName;
            _txtUsername.Text = user.Username;
            _txtPassword.Text = user.Password;
            UpdateModeLabel(user);
        }

        private void UpdateModeLabel(User? selectedUser)
        {
            if (selectedUser == null)
            {
                _lblMode.Text = "Yeni kullanıcı eklemek için alanları doldurun";
                _lblMode.ForeColor = DarkTheme.AccentBlue;
            }
            else
            {
                _lblMode.Text = $"Seçili kullanıcı düzenleniyor  •  Id: #{selectedUser.Id} ({selectedUser.Username})";
                _lblMode.ForeColor = DarkTheme.AccentOrange;
            }
        }

        private bool ValidateInputs(out string fullName, out string username, out string password)
        {
            fullName = Entity.Sanitize(_txtFullName.Text);
            username = Entity.Sanitize(_txtUsername.Text);
            password = _txtPassword.Text;

            if (fullName == "" || username == "" || password == "")
            {
                UiHelper.Warn("Ad Soyad, kullanıcı adı ve şifre boş olamaz.");
                return false;
            }
            if (_txtUsername.Text.Contains('|') || password.Contains('|'))
            {
                UiHelper.Warn("Kullanıcı adı ve şifre '|' karakteri içeremez.");
                return false;
            }
            if (password.Length < 4)
            {
                UiHelper.Warn("Şifre en az 4 karakter olmalı.");
                return false;
            }
            return true;
        }

        private void AddUser()
        {
            if (!ValidateInputs(out string fullName, out string username, out string password)) return;

            if (DataStore.FindUser(username) != null)
            {
                UiHelper.Warn("Bu kullanıcı adı zaten kayıtlı.");
                return;
            }

            DataStore.AddUser(fullName, username, password);
            DataStore.AddLog(_currentUser, "Kullanıcı Ekleme", $"\"{username}\" ({fullName}) eklendi.");
            RefreshGrid();
            ClearInputs();
        }

        private void UpdateUser()
        {
            User? user = DataStore.FindUserById(UiHelper.GetSelectedId(_grid));
            if (user == null)
            {
                UiHelper.Warn("Önce tablodan güncellenecek kullanıcıyı seçin.");
                return;
            }
            if (!ValidateInputs(out string fullName, out string username, out string password)) return;

            User? sameUsername = DataStore.FindUser(username);
            if (sameUsername != null && sameUsername.Id != user.Id)
            {
                UiHelper.Warn("Bu kullanıcı adı başka bir kullanıcı tarafından kullanılıyor.");
                return;
            }

            string oldUsername = user.Username;
            user.FullName = fullName;
            user.Username = username;
            user.Password = password;
            DataStore.SaveUsers();
            DataStore.AddLog(_currentUser, "Kullanıcı Güncelleme", $"Id #{user.Id} - \"{oldUsername}\" -> \"{user.Username}\" güncellendi.");

            RefreshGrid();
            ClearInputs();
        }

        private void DeleteUser()
        {
            User? user = DataStore.FindUserById(UiHelper.GetSelectedId(_grid));
            if (user == null)
            {
                UiHelper.Warn("Önce tablodan silinecek kullanıcıyı seçin.");
                return;
            }
            if (user.Id == _currentUserId)
            {
                UiHelper.Warn("Şu an giriş yapmış olan aktif kullanıcıyı silemezsiniz.");
                return;
            }
            if (!UiHelper.Confirm($"\"{user.FullName}\" ({user.Username}) kullanıcısı silinsin mi?")) return;

            DataStore.DeleteUser(user.Id);
            DataStore.AddLog(_currentUser, "Kullanıcı Silme", $"Id #{user.Id} - \"{user.Username}\" silindi.");
            RefreshGrid();
            ClearInputs();
        }

        private void ClearInputs()
        {
            _txtFullName.Clear();
            _txtUsername.Clear();
            _txtPassword.Clear();
            _txtPassword.UseSystemPasswordChar = true;
            _btnTogglePassword.Text = "Göster";
            _grid.ClearSelection();
            UpdateModeLabel(null);
        }
    }
}