using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // [DesignerCategory("Code")]: Visual Studio bu dosyayı tasarım ekranında değil, kod olarak açsın.
    [DesignerCategory("Code")]
    public class LoginForm : Form
    {
        private readonly TextBox _txtUsername = new TextBox();
        private readonly TextBox _txtPassword = new TextBox();
        private readonly Panel _card = UiHelper.CreateCard(0, 0, 360, 315);

        public LoginForm()
        {
            UiHelper.SetupForm(this, "Kütüphane Sistemi - Giriş", 460, 400, minWidth: 420, minHeight: 400);

            Controls.Add(_card);

            Panel accentBar = new Panel();
            accentBar.BackColor = DarkTheme.AccentBlue;
            accentBar.Height = 4;
            accentBar.Dock = DockStyle.Top;
            _card.Controls.Add(accentBar);

            Label lblTitle = UiHelper.AddLabel(_card, "Kütüphane Yönetim Sistemi", 24, 22);
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.ForeColor = DarkTheme.TextPrimary;

            Label lblSubtitle = UiHelper.AddLabel(_card, "Devam etmek için giriş yapın", 24, 52);
            lblSubtitle.ForeColor = DarkTheme.TextMuted;

            UiHelper.AddLabel(_card, "Kullanıcı adı:", 24, 90);
            UiHelper.AddControl(_card, _txtUsername, 24, 112, 310);
            _txtUsername.PlaceholderText = "Kullanıcı adınızı girin";

            UiHelper.AddLabel(_card, "Şifre:", 24, 152);
            UiHelper.AddControl(_card, _txtPassword, 24, 174, 234);
            _txtPassword.PlaceholderText = "Şifrenizi girin";
            _txtPassword.UseSystemPasswordChar = true;

            Button btnTogglePassword = UiHelper.AddButton(_card, "Göster", 264, 173, 70, (s, e) =>
            {
                bool hidden = _txtPassword.UseSystemPasswordChar;
                _txtPassword.UseSystemPasswordChar = !hidden;
                ((Button)s!).Text = hidden ? "Gizle" : "Göster";
            });
            btnTogglePassword.Height = _txtPassword.Height + 2;

            Button btnLogin = UiHelper.AddButton(_card, "Giriş Yap", 24, 235, 150, (s, e) => TryLogin(), DarkTheme.AccentBlue);
            UiHelper.AddButton(_card, "Üye Ol", 184, 235, 150, (s, e) => OpenSignUp());
            AcceptButton = btnLogin;

            Resize += (s, e) => CenterCard();
            Shown += (s, e) =>
            {
                CenterCard();
                _txtUsername.Focus();
            };
            CenterCard();

            DataStore.Load();
        }

        private void CenterCard()
        {
            int x = Math.Max(16, (ClientSize.Width - _card.Width) / 2);
            int y = Math.Max(16, (ClientSize.Height - _card.Height) / 2);
            _card.Location = new Point(x, y);
        }

        private void TryLogin()
        {
            if (string.IsNullOrWhiteSpace(_txtUsername.Text) || string.IsNullOrEmpty(_txtPassword.Text))
            {
                UiHelper.Warn("Lütfen kullanıcı adı ve şifrenizi girin.");
                return;
            }

            User? user = DataStore.Login(_txtUsername.Text, _txtPassword.Text);

            if (user == null)
            {
                UiHelper.Warn("Kullanıcı adı veya şifre hatalı.");
                return;
            }

            DataStore.AddLog(user, "Giriş", "Sisteme giriş yapıldı.");

            _txtPassword.Clear();
            Hide();
            using (MainForm main = new MainForm(user))
            {
                main.ShowDialog();
            }
            Show();
            CenterCard();
            _txtUsername.Focus();
        }

        private void OpenSignUp()
        {
            using (SignUpForm signUp = new SignUpForm())
            {
                if (signUp.ShowDialog(this) == DialogResult.OK)
                {
                    _txtUsername.Text = signUp.CreatedUsername;
                    _txtPassword.Clear();
                    _txtPassword.Focus();
                }
            }
        }
    }
}