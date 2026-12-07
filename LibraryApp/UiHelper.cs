using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp
{
    // Koyu tema renk paleti
    public static class DarkTheme
    {
        public static readonly Color BgBase = Color.FromArgb(24, 28, 36);
        public static readonly Color BgSurface = Color.FromArgb(34, 40, 52);
        public static readonly Color BgInput = Color.FromArgb(20, 24, 32);
        public static readonly Color BorderColor = Color.FromArgb(60, 70, 88);

        public static readonly Color TextPrimary = Color.FromArgb(240, 244, 248);
        public static readonly Color TextSecondary = Color.FromArgb(165, 178, 198);
        public static readonly Color TextMuted = Color.FromArgb(120, 132, 152);

        public static readonly Color AccentBlue = Color.FromArgb(59, 130, 246);
        public static readonly Color AccentGreen = Color.FromArgb(16, 185, 129);
        public static readonly Color AccentOrange = Color.FromArgb(217, 119, 6);
        public static readonly Color AccentRed = Color.FromArgb(185, 28, 28);
        public static readonly Color ButtonSecondary = Color.FromArgb(52, 60, 76);

        public static readonly Color GridAltRow = Color.FromArgb(40, 47, 61);
        public static readonly Color GridSelection = Color.FromArgb(45, 92, 160);
    }

    // Formları Designer yerine kodla oluşturduğumuz için sık tekrar eden işleri bu sınıfta topladık.
    public static class UiHelper
    {
        // Testlerde MessageBox'ın ekranı kilitlemesini önlemek için isteğe bağlı yönlendirme
        public static Func<string, string, MessageBoxButtons, MessageBoxIcon, DialogResult>? DialogOverride { get; set; }

        // Tüm formlarda ortak pencere ayarları (koyu tema, büyütülebilir pencere, DPI uyumu)
        public static void SetupForm(Form form, string title, int width, int height, int minWidth = 0, int minHeight = 0)
        {
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.Text = title;
            form.Font = new Font("Segoe UI", 9.5F);
            form.BackColor = DarkTheme.BgBase;
            form.ForeColor = DarkTheme.TextPrimary;
            form.ClientSize = new Size(width, height);
            form.StartPosition = FormStartPosition.CenterScreen;
            form.FormBorderStyle = FormBorderStyle.Sizable;
            form.MaximizeBox = true;

            if (minWidth > 0 && minHeight > 0)
            {
                form.MinimumSize = new Size(minWidth, minHeight);
            }
        }

        public static Panel CreateCard(int x = 0, int y = 0, int width = 200, int height = 100)
        {
            Panel panel = new Panel();
            panel.BackColor = DarkTheme.BgSurface;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Location = new Point(x, y);
            panel.Size = new Size(width, height);
            return panel;
        }

        public static Label AddLabel(Control parent, string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.AutoSize = true;
            label.ForeColor = DarkTheme.TextSecondary;
            label.Location = new Point(x, y);
            parent.Controls.Add(label);
            return label;
        }

        // TextBox, ComboBox, NumericUpDown gibi kontrolleri koyu tema ile forma ekler
        public static void AddControl(Control parent, Control control, int x, int y, int width)
        {
            StyleInput(control);
            control.Location = new Point(x, y);
            control.Width = width;
            parent.Controls.Add(control);
        }

        public static void StyleInput(Control control)
        {
            control.BackColor = DarkTheme.BgInput;
            control.ForeColor = DarkTheme.TextPrimary;
            control.Font = new Font("Segoe UI", 10F);

            if (control is TextBox textBox)
            {
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is NumericUpDown numeric)
            {
                numeric.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.FlatStyle = FlatStyle.Flat;
            }
        }

        public static Button AddButton(
            Control parent,
            string text,
            int x,
            int y,
            int width,
            EventHandler onClick,
            Color? backColor = null)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, 34);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = DarkTheme.BorderColor;
            button.BackColor = backColor ?? DarkTheme.ButtonSecondary;
            button.ForeColor = DarkTheme.TextPrimary;
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.Click += onClick;
            parent.Controls.Add(button);
            return button;
        }

        // Tabloyu (DataGridView) koyu tema ile hazırlar.
        public static void ConfigureGrid(DataGridView grid, params string[] headers)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.BorderStyle = BorderStyle.None;
            grid.BackgroundColor = DarkTheme.BgSurface;
            grid.GridColor = DarkTheme.BorderColor;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 32;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.ColumnHeadersDefaultCellStyle.BackColor = DarkTheme.BgInput;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = DarkTheme.TextSecondary;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = DarkTheme.BgInput;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = DarkTheme.TextSecondary;

            grid.DefaultCellStyle.BackColor = DarkTheme.BgSurface;
            grid.DefaultCellStyle.ForeColor = DarkTheme.TextPrimary;
            grid.DefaultCellStyle.SelectionBackColor = DarkTheme.GridSelection;
            grid.DefaultCellStyle.SelectionForeColor = DarkTheme.TextPrimary;

            grid.AlternatingRowsDefaultCellStyle.BackColor = DarkTheme.GridAltRow;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = DarkTheme.TextPrimary;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = DarkTheme.GridSelection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = DarkTheme.TextPrimary;

            grid.Columns.Clear();
            foreach (string header in headers)
            {
                grid.Columns.Add(header, header);
            }
            if (grid.Columns.Count > 0)
            {
                grid.Columns[0].FillWeight = 25;
                grid.Columns[0].MinimumWidth = 45;
            }
        }

        // Tabloda seçili satırın Id'sini döndürür; seçili satır yoksa 0 döner
        public static int GetSelectedId(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0) return 0;
            object? value = grid.SelectedRows[0].Cells[0].Value;
            if (value == null) return 0;
            return int.TryParse(value.ToString(), out int id) ? id : 0;
        }

        public static void Warn(string message)
        {
            ShowMessage(message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Info(string message)
        {
            ShowMessage(message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Error(string message)
        {
            ShowMessage(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Evet / Hayır sorusu sorar; Evet'e basılırsa true döner
        public static bool Confirm(string message)
        {
            return ShowMessage(message, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static DialogResult ShowMessage(string message, string title, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            if (DialogOverride != null)
            {
                return DialogOverride(message, title, buttons, icon);
            }
            return MessageBox.Show(message, title, buttons, icon);
        }
    }
}
