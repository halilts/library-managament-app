using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    [DesignerCategory("Code")]
    public class SignUpForm : Form
    {
        private readonly TextBox _txtFullName = new TextBox();
        private readonly TextBox _txtUsername = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly TextBox _txtPasswordAgain = new TextBox();
        private readonly Panel _card = UiHelper.CreateCard(0, 0, 370, 395);

        // Üyelik başarılı olursa giriş ekranı bu değeri kullanıcı adı kutusuna yazar
        public string CreatedUsername { get; private set; } = string.Empty;

        public SignUpForm()
        {
            UiHelper.SetupForm(this, "Üye Ol", 460, 470, minWidth: 430, minHeight: 480);
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;

            Controls.Add(_card);

            Panel accentBar = new Panel();
            accentBar.BackColor = DarkTheme.AccentGreen;
            accentBar.Height = 4;
            accentBar.Dock = DockStyle.Top;
            _card.Controls.Add(accentBar);

            Label lblTitle = UiHelper.AddLabel(_card, "Yeni Üyelik Oluştur", 24, 20);
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = DarkTheme.TextPrimary;

            UiHelper.AddLabel(_card, "Ad Soyad:", 24, 60);
            UiHelper.AddControl(_card, _txtFullName, 24, 82, 322);
            _txtFullName.PlaceholderText = "Örn: Ahmet Yılmaz";

            UiHelper.AddLabel(_card, "Kullanıcı adı:", 24, 122);
            UiHelper.AddControl(_card, _txtUsername, 24, 144, 322);
            _txtUsername.PlaceholderText = "Giriş için kullanıcı adı";

            UiHelper.AddLabel(_card, "Şifre (en az 4 karakter):", 24, 184);
            UiHelper.AddControl(_card, _txtPassword, 24, 206, 246);
            _txtPassword.PlaceholderText = "En az 4 karakter";
            _txtPassword.UseSystemPasswordChar = true;

            Button btnToggle1 = UiHelper.AddButton(_card, "Göster", 276, 205, 70, (s, e) =>
            {
                bool hidden = _txtPassword.UseSystemPasswordChar;
                _txtPassword.UseSystemPasswordChar = !hidden;
                ((Button)s!).Text = hidden ? "Gizle" : "Göster";
            });
            btnToggle1.Height = _txtPassword.Height + 2;

            UiHelper.AddLabel(_card, "Şifre (tekrar):", 24, 246);
            UiHelper.AddControl(_card, _txtPasswordAgain, 24, 268, 246);
            _txtPasswordAgain.PlaceholderText = "Şifreyi tekrar girin";
            _txtPasswordAgain.UseSystemPasswordChar = true;

            Button btnToggle2 = UiHelper.AddButton(_card, "Göster", 276, 267, 70, (s, e) =>
            {
                bool hidden = _txtPasswordAgain.UseSystemPasswordChar;
                _txtPasswordAgain.UseSystemPasswordChar = !hidden;
                ((Button)s!).Text = hidden ? "Gizle" : "Göster";
            });
            btnToggle2.Height = _txtPasswordAgain.Height + 2;

            Button btnSave = UiHelper.AddButton(_card, "Kayıt Ol", 24, 328, 155, (s, e) => SignUp(), DarkTheme.AccentGreen);
            Button btnCancel = UiHelper.AddButton(_card, "İptal", 191, 328, 155, (s, e) => Close());
            AcceptButton = btnSave;
            CancelButton = btnCancel;

            Resize += (s, e) => CenterCard();
            Shown += (s, e) =>
            {
                CenterCard();
                _txtFullName.Focus();
            };
            CenterCard();
        }

        private void CenterCard()
        {
            int x = Math.Max(16, (ClientSize.Width - _card.Width) / 2);
            int y = Math.Max(16, (ClientSize.Height - _card.Height) / 2);
            _card.Location = new Point(x, y);
        }

        private void SignUp()
        {
            string fullName = Entity.Sanitize(_txtFullName.Text);
            string username = Entity.Sanitize(_txtUsername.Text);
            string password = _txtPassword.Text;

            if (fullName == "" || username == "" || password == "")
            {
                UiHelper.Warn("Lütfen tüm alanları doldurun.");
                return;
            }
            if (_txtUsername.Text.Contains('|') || password.Contains('|'))
            {
                UiHelper.Warn("Kullanıcı adı ve şifre '|' karakteri içeremez.");
                return;
            }
            if (password.Length < 4)
            {
                UiHelper.Warn("Şifre en az 4 karakter olmalı.");
                return;
            }
            if (password != _txtPasswordAgain.Text)
            {
                UiHelper.Warn("Şifreler birbiriyle uyuşmuyor.");
                return;
            }
            if (DataStore.FindUser(username) != null)
            {
                UiHelper.Warn("Bu kullanıcı adı zaten kayıtlı.");
                return;
            }

            DataStore.AddUser(fullName, username, password);
            CreatedUsername = username;
            UiHelper.Info("Üyelik oluşturuldu! Şimdi giriş yapabilirsiniz.");
            DialogResult = DialogResult.OK;
        }
    }
}
