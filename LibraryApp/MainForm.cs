using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // Giriş yaptıktan sonra açılan ana menü
    [DesignerCategory("Code")]
    public class MainForm : Form
    {
        private readonly User _currentUser;
        private bool _logoutLogged;

        private readonly Panel _statsPanel = new Panel();
        private readonly Panel _actionsPanel = new Panel();

        private readonly Panel _cardBooksStat = UiHelper.CreateCard();
        private readonly Panel _cardCategoriesStat = UiHelper.CreateCard();
        private readonly Panel _cardPagesStat = UiHelper.CreateCard();
        private readonly Panel _cardUsersStat = UiHelper.CreateCard();

        private readonly Panel _cardBooksAction = UiHelper.CreateCard();
        private readonly Panel _cardCategoriesAction = UiHelper.CreateCard();
        private readonly Panel _cardUsersAction = UiHelper.CreateCard();
        private readonly Panel _cardActivityAction = UiHelper.CreateCard();

        private readonly Label _lblWelcome;
        private readonly Label _lblUser;
        private readonly Label _lblBookCount = new Label();
        private readonly Label _lblCategoryCount = new Label();
        private readonly Label _lblPageCount = new Label();
        private readonly Label _lblUserCount = new Label();

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;

            UiHelper.SetupForm(this, "Kütüphane Yönetim Sistemi", 960, 480, minWidth: 780, minHeight: 470);
            Padding = new Padding(20);

            // --- Orta işlem kartları alanı (Fill) ---
            _actionsPanel.Dock = DockStyle.Fill;
            _actionsPanel.BackColor = DarkTheme.BgBase;
            Controls.Add(_actionsPanel);

            SetupActionCard(
                _cardBooksAction,
                "Kitaplar",
                "Kitapları listele, ara, yeni kitap ekle, güncelle veya sil.",
                "Kitapları Aç",
                DarkTheme.AccentBlue,
                OpenBooks);

            SetupActionCard(
                _cardCategoriesAction,
                "Kitap Türleri",
                "Kitap türlerini düzenle, yeni tür ekle ve sayıları gör.",
                "Türleri Aç",
                DarkTheme.AccentGreen,
                OpenCategories);

            SetupActionCard(
                _cardUsersAction,
                "Kullanıcılar",
                "Kayıtlı kullanıcıları listele, yeni kullanıcı ekle veya sil.",
                "Kullanıcıları Aç",
                DarkTheme.AccentOrange,
                OpenUsers);

            SetupActionCard(
                _cardActivityAction,
                "İşlemlerim",
                "Kendi işlemlerini veya diğer kullanıcıların loglarını gör.",
                "İşlemleri Aç",
                DarkTheme.AccentBlue,
                OpenActivity);

            _actionsPanel.Controls.Add(_cardBooksAction);
            _actionsPanel.Controls.Add(_cardCategoriesAction);
            _actionsPanel.Controls.Add(_cardUsersAction);
            _actionsPanel.Controls.Add(_cardActivityAction);

            // --- Özet istatistik kartları (Top) ---
            _statsPanel.Dock = DockStyle.Top;
            _statsPanel.Height = 114;
            _statsPanel.BackColor = DarkTheme.BgBase;
            Controls.Add(_statsPanel);

            SetupStatCard(_cardBooksStat, "Toplam Kitap", _lblBookCount, DarkTheme.AccentBlue);
            SetupStatCard(_cardCategoriesStat, "Kitap Türleri", _lblCategoryCount, DarkTheme.AccentGreen);
            SetupStatCard(_cardPagesStat, "Toplam Sayfa", _lblPageCount, DarkTheme.AccentOrange);
            SetupStatCard(_cardUsersStat, "Kullanıcılar", _lblUserCount, DarkTheme.AccentBlue);

            _statsPanel.Controls.Add(_cardBooksStat);
            _statsPanel.Controls.Add(_cardCategoriesStat);
            _statsPanel.Controls.Add(_cardPagesStat);
            _statsPanel.Controls.Add(_cardUsersStat);

            // --- Üst başlık çubuğu (Top) ---
            Panel header = UiHelper.CreateCard(0, 0, 800, 80);
            header.Dock = DockStyle.Top;
            Controls.Add(header);

            _lblWelcome = UiHelper.AddLabel(header, "", 18, 14);
            _lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _lblWelcome.ForeColor = DarkTheme.TextPrimary;

            _lblUser = UiHelper.AddLabel(header, "", 20, 46);
            _lblUser.ForeColor = DarkTheme.TextMuted;

            Button btnLogout = UiHelper.AddButton(header, "Çıkış Yap", header.ClientSize.Width - 134, 22, 116, (s, e) => Logout(), DarkTheme.AccentRed);
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Resize += (s, e) => LayoutCards();
            Shown += (s, e) => LayoutCards();
            FormClosing += (s, e) => RecordLogoutIfNeeded();

            RefreshHeader();
            RefreshStats();
            LayoutCards();
        }

        private void Logout()
        {
            RecordLogoutIfNeeded();
            Close();
        }

        private void RecordLogoutIfNeeded()
        {
            if (_logoutLogged) return;
            _logoutLogged = true;
            DataStore.AddLog(_currentUser, "Çıkış", "Sistemden çıkış yapıldı.");
        }

        private static void SetupStatCard(Panel card, string title, Label valueLabel, Color accentColor)
        {
            Panel topBar = new Panel();
            topBar.BackColor = accentColor;
            topBar.Height = 4;
            topBar.Dock = DockStyle.Top;
            card.Controls.Add(topBar);

            Label lblTitle = UiHelper.AddLabel(card, title, 14, 14);
            lblTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            valueLabel.Text = "0";
            valueLabel.AutoSize = true;
            valueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            valueLabel.ForeColor = DarkTheme.TextPrimary;
            valueLabel.Location = new Point(12, 36);
            card.Controls.Add(valueLabel);
        }

        private static void SetupActionCard(
            Panel card,
            string title,
            string description,
            string buttonText,
            Color accentColor,
            Action onClick)
        {
            Panel topBar = new Panel();
            topBar.BackColor = accentColor;
            topBar.Height = 4;
            topBar.Dock = DockStyle.Top;
            card.Controls.Add(topBar);

            Label lblTitle = UiHelper.AddLabel(card, title, 18, 20);
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = DarkTheme.TextPrimary;

            Label lblDesc = new Label();
            lblDesc.Text = description;
            lblDesc.ForeColor = DarkTheme.TextSecondary;
            lblDesc.Location = new Point(18, 56);
            lblDesc.Size = new Size(card.ClientSize.Width - 36, 58);
            lblDesc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.Add(lblDesc);

            Button btn = UiHelper.AddButton(card, buttonText, 18, card.ClientSize.Height - 54, 150, (s, e) => onClick(), accentColor);
            btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        }

        private void LayoutCards()
        {
            int gap = 12;

            int statWidth = Math.Max(120, (_statsPanel.ClientSize.Width - (gap * 3)) / 4);
            int statHeight = 86;
            _cardBooksStat.SetBounds(0, 14, statWidth, statHeight);
            _cardCategoriesStat.SetBounds(statWidth + gap, 14, statWidth, statHeight);
            _cardPagesStat.SetBounds((statWidth + gap) * 2, 14, statWidth, statHeight);
            _cardUsersStat.SetBounds((statWidth + gap) * 3, 14, _statsPanel.ClientSize.Width - (statWidth + gap) * 3, statHeight);

            int actionWidth = Math.Max(150, (_actionsPanel.ClientSize.Width - (gap * 3)) / 4);
            int actionHeight = Math.Max(160, _actionsPanel.ClientSize.Height);
            _cardBooksAction.SetBounds(0, 0, actionWidth, actionHeight);
            _cardCategoriesAction.SetBounds(actionWidth + gap, 0, actionWidth, actionHeight);
            _cardUsersAction.SetBounds((actionWidth + gap) * 2, 0, actionWidth, actionHeight);
            _cardActivityAction.SetBounds((actionWidth + gap) * 3, 0, _actionsPanel.ClientSize.Width - (actionWidth + gap) * 3, actionHeight);
        }

        private void RefreshHeader()
        {
            _lblWelcome.Text = "Hoş geldin, " + _currentUser.FullName;
            _lblUser.Text = "@" + _currentUser.Username + "  •  Kütüphane Yönetim Paneli";
        }

        private void RefreshStats()
        {
            _lblBookCount.Text = DataStore.Books.Count.ToString();
            _lblCategoryCount.Text = DataStore.Categories.Count.ToString();
            _lblPageCount.Text = DataStore.GetTotalPageCount().ToString("N0");
            _lblUserCount.Text = DataStore.Users.Count.ToString();
        }

        private void OpenBooks()
        {
            using (BooksForm form = new BooksForm(_currentUser))
            {
                form.ShowDialog(this);
            }
            RefreshStats();
        }

        private void OpenCategories()
        {
            using (CategoriesForm form = new CategoriesForm(_currentUser))
            {
                form.ShowDialog(this);
            }
            RefreshStats();
        }

        private void OpenUsers()
        {
            using (UsersForm form = new UsersForm(_currentUser.Id, _currentUser))
            {
                form.ShowDialog(this);
            }
            RefreshHeader();
            RefreshStats();
        }

        private void OpenActivity()
        {
            using (MyActivityForm form = new MyActivityForm(_currentUser))
            {
                form.ShowDialog(this);
            }
        }
    }
}