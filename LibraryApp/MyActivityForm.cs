using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // Giriş yapan kullanıcının kendi işlemlerini ve seçime göre diğer kullanıcıların işlemlerini listeler
    [DesignerCategory("Code")]
    public class MyActivityForm : Form
    {
        private readonly User _currentUser;
        private readonly DataGridView _grid = new DataGridView();
        private readonly TextBox _txtSearch = new TextBox();
        private readonly ComboBox _cmbFilterUser = new ComboBox();
        private readonly Button _btnResetFilter;
        private readonly Label _lblSummary;
        private readonly Label _lblEmpty = new Label();

        private readonly Panel _toolbar = UiHelper.CreateCard();
        private readonly Panel _gridContainer = new Panel();
        private readonly Panel _bottomBar = UiHelper.CreateCard();

        private bool _isRefreshing;

        private sealed class FilterUserItem
        {
            public int? UserId { get; }
            public string Display { get; }

            public FilterUserItem(int? userId, string display)
            {
                UserId = userId;
                Display = display;
            }

            public override string ToString() => Display;
        }

        public MyActivityForm(User currentUser)
        {
            _currentUser = currentUser;

            UiHelper.SetupForm(this, "İşlem Kayıtları", 880, 540, minWidth: 680, minHeight: 450);
            Padding = new Padding(16);

            // --- Orta tablo alanı ---
            _gridContainer.Dock = DockStyle.Fill;
            _gridContainer.Padding = new Padding(0, 12, 0, 12);
            _gridContainer.BackColor = DarkTheme.BgBase;
            Controls.Add(_gridContainer);

            Panel gridCard = UiHelper.CreateCard();
            gridCard.Dock = DockStyle.Fill;
            _gridContainer.Controls.Add(gridCard);

            UiHelper.ConfigureGrid(_grid, "Id", "Kullanıcı", "İşlem Türü", "Detay", "Tarih / Saat");
            _grid.Dock = DockStyle.Fill;
            _grid.Columns[0].FillWeight = 10;
            _grid.Columns[1].FillWeight = 20;
            _grid.Columns[2].FillWeight = 22;
            _grid.Columns[3].FillWeight = 28;
            _grid.Columns[4].FillWeight = 20;

            _lblEmpty.Text = "Gösterilecek işlem kaydı bulunamadı.";
            _lblEmpty.AutoSize = true;
            _lblEmpty.ForeColor = DarkTheme.TextMuted;
            _lblEmpty.BackColor = DarkTheme.BgSurface;
            _lblEmpty.Visible = false;

            gridCard.Controls.Add(_lblEmpty);
            gridCard.Controls.Add(_grid);
            gridCard.Resize += (s, e) => CenterEmptyLabel(gridCard);

            // --- Üst arama ve kullanıcı filtre çubuğu ---
            _toolbar.Dock = DockStyle.Top;
            _toolbar.Height = 96;
            Controls.Add(_toolbar);

            Label lblHeader = UiHelper.AddLabel(_toolbar, $"İşlem Geçmişi (Aktif: @{_currentUser.Username})", 14, 12);
            lblHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHeader.ForeColor = DarkTheme.TextPrimary;

            _lblSummary = UiHelper.AddLabel(_toolbar, "Toplam: 0 işlem", _toolbar.ClientSize.Width - 180, 15);
            _lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            UiHelper.AddControl(_toolbar, _txtSearch, 14, 48, 380);
            _txtSearch.PlaceholderText = "İşlem türü veya detay ara...";
            _txtSearch.TextChanged += (s, e) =>
            {
                if (!_isRefreshing) RefreshGrid();
            };

            UiHelper.AddControl(_toolbar, _cmbFilterUser, 404, 48, 220);
            _cmbFilterUser.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbFilterUser.SelectedIndexChanged += (s, e) =>
            {
                if (!_isRefreshing) RefreshGrid();
            };

            _btnResetFilter = UiHelper.AddButton(_toolbar, "Kendi İşlemlerim", 634, 45, 130, (s, e) => ResetToCurrentUser());
            _btnResetFilter.Height = 32;

            _toolbar.Resize += (s, e) => LayoutToolbar();

            // --- Alt panel ---
            _bottomBar.Dock = DockStyle.Bottom;
            _bottomBar.Height = 58;
            Controls.Add(_bottomBar);

            Button btnClose = UiHelper.AddButton(_bottomBar, "Kapat", _bottomBar.ClientSize.Width - 114, 12, 100, (s, e) => Close());
            btnClose.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            CancelButton = btnClose;

            LoadUserFilter();
            RefreshGrid();
            LayoutToolbar();

            Shown += (s, e) =>
            {
                LayoutToolbar();
                CenterEmptyLabel(gridCard);
            };
        }

        private void LayoutToolbar()
        {
            int pad = 14;
            int gap = 10;
            int resetW = _btnResetFilter.Width;
            int filterW = Math.Max(160, Math.Min(250, _toolbar.ClientSize.Width / 4));
            int searchW = Math.Max(160, _toolbar.ClientSize.Width - (pad * 2) - filterW - resetW - (gap * 2));

            _txtSearch.Location = new Point(pad, 48);
            _txtSearch.Width = searchW;

            _cmbFilterUser.Location = new Point(pad + searchW + gap, 48);
            _cmbFilterUser.Width = filterW;

            _btnResetFilter.Location = new Point(_toolbar.ClientSize.Width - pad - resetW, 45);
            _lblSummary.Location = new Point(_toolbar.ClientSize.Width - pad - _lblSummary.Width, 15);
        }

        private void LoadUserFilter()
        {
            _isRefreshing = true;
            try
            {
                _cmbFilterUser.Items.Clear();
                _cmbFilterUser.Items.Add(new FilterUserItem(null, "Tüm Kullanıcılar"));

                int currentUserIndex = -1;
                foreach (User user in DataStore.Users)
                {
                    int idx = _cmbFilterUser.Items.Add(new FilterUserItem(user.Id, $"@{user.Username} ({user.FullName})"));
                    if (user.Id == _currentUser.Id)
                    {
                        currentUserIndex = idx;
                    }
                }

                // Varsayılan olarak giriş yapan kullanıcının kendi işlemleri seçili gelsin
                _cmbFilterUser.SelectedIndex = currentUserIndex >= 0 ? currentUserIndex : 0;
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void ResetToCurrentUser()
        {
            _txtSearch.Clear();
            for (int i = 0; i < _cmbFilterUser.Items.Count; i++)
            {
                if (_cmbFilterUser.Items[i] is FilterUserItem item && item.UserId == _currentUser.Id)
                {
                    _cmbFilterUser.SelectedIndex = i;
                    RefreshGrid();
                    return;
                }
            }
            if (_cmbFilterUser.Items.Count > 0) _cmbFilterUser.SelectedIndex = 0;
            RefreshGrid();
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
                int? selectedUserId = (_cmbFilterUser.SelectedItem as FilterUserItem)?.UserId;

                List<ActivityLog> baseLogs = selectedUserId.HasValue
                    ? DataStore.GetLogsForUser(selectedUserId.Value)
                    : DataStore.Logs;

                _grid.Rows.Clear();
                int shownCount = 0;

                for (int i = baseLogs.Count - 1; i >= 0; i--)
                {
                    ActivityLog log = baseLogs[i];
                    bool match = search == ""
                        || log.Username.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                        || log.ActionType.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                        || log.Detail.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (match)
                    {
                        _grid.Rows.Add(log.Id, "@" + log.Username, log.ActionType, log.Detail, log.Timestamp);
                        shownCount++;
                    }
                }

                _grid.ClearSelection();
                _lblSummary.Text = shownCount == baseLogs.Count
                    ? $"Toplam: {baseLogs.Count} işlem"
                    : $"Gösterilen: {shownCount} / {baseLogs.Count} işlem";
                _lblSummary.Location = new Point(_toolbar.ClientSize.Width - 14 - _lblSummary.Width, 15);
                _lblEmpty.Visible = shownCount == 0;
                if (_lblEmpty.Parent != null) CenterEmptyLabel(_lblEmpty.Parent);
            }
            finally
            {
                _isRefreshing = false;
            }
        }
    }
}