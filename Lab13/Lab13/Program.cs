using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab13
{
    public class FileManagerForm : Form
    {
        private ComboBox cmbDrives;
        private ListBox lstItems;
        private TextBox txtFilter, txtInfo;
        private PictureBox picPreview;
        private RichTextBox txtPreview;
        private string currentPath = "";

        public FileManagerForm()
        {
            Text = "Lab 13";
            Width = 1000; Height = 600;
            BackColor = Color.FromArgb(30, 30, 30);
            ForeColor = Color.White;

            SetupUI();
            LoadDrives();
        }

        private void SetupUI()
        {
            Controls.Add(new Label { Text = "Диск:", Left = 10, Top = 15, Width = 50 });
            cmbDrives = new ComboBox { Left = 60, Top = 12, Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDrives.SelectedIndexChanged += CmbDrives_SelectedIndexChanged;
            Controls.Add(cmbDrives);

            Controls.Add(new Label { Text = "Фільтр (напр. *.txt):", Left = 170, Top = 15, Width = 120 });
            txtFilter = new TextBox { Left = 290, Top = 12, Width = 100, Text = "*.*" };
            txtFilter.TextChanged += (s, e) => LoadDirectory(currentPath);
            Controls.Add(txtFilter);

            Button btnUp = new Button { Text = "⬆ Назад", Left = 400, Top = 10, Width = 80, BackColor = Color.Gray, ForeColor = Color.Black, FlatStyle = FlatStyle.Flat };
            btnUp.Click += BtnUp_Click;
            Controls.Add(btnUp);

            lstItems = new ListBox { Left = 10, Top = 50, Width = 470, Height = 500, BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.White };
            lstItems.DoubleClick += LstItems_DoubleClick;
            lstItems.SelectedIndexChanged += LstItems_SelectedIndexChanged;
            Controls.Add(lstItems);

            txtInfo = new TextBox { Left = 490, Top = 50, Width = 480, Height = 100, Multiline = true, ReadOnly = true, BackColor = Color.FromArgb(45, 45, 45), ForeColor = Color.LightGreen };
            Controls.Add(txtInfo);

            picPreview = new PictureBox { Left = 490, Top = 160, Width = 480, Height = 390, SizeMode = PictureBoxSizeMode.Zoom, Visible = false };
            Controls.Add(picPreview);

            txtPreview = new RichTextBox { Left = 490, Top = 160, Width = 480, Height = 390, BackColor = Color.Black, ForeColor = Color.LightGray, Visible = false, ReadOnly = true };
            Controls.Add(txtPreview);
        }

        private void LoadDrives()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (var d in drives)
            {
                if (d.IsReady) cmbDrives.Items.Add(d.Name);
            }
            if (cmbDrives.Items.Count > 0) cmbDrives.SelectedIndex = 0;
        }

        private void CmbDrives_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentPath = cmbDrives.SelectedItem.ToString();

            DriveInfo di = new DriveInfo(currentPath);
            txtInfo.Text = $"ДИСК: {di.Name}\r\nТип: {di.DriveType}\r\nМітка: {di.VolumeLabel}\r\nВільне місце: {di.TotalFreeSpace / 1024 / 1024} MB з {di.TotalSize / 1024 / 1024} MB";

            LoadDirectory(currentPath);
        }

        private void LoadDirectory(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            lstItems.Items.Clear();
            currentPath = path;

            try
            {
                DirectoryInfo dir = new DirectoryInfo(path);
                string filter = string.IsNullOrWhiteSpace(txtFilter.Text) ? "*.*" : txtFilter.Text;

                foreach (var d in dir.GetDirectories(filter)) lstItems.Items.Add("📁 " + d.Name);

                foreach (var f in dir.GetFiles(filter)) lstItems.Items.Add("📄 " + f.Name);
            }
            catch
            {
                lstItems.Items.Add("❌ Відмовлено в доступі");
            }
        }

        private void BtnUp_Click(object sender, EventArgs e)
        {
            DirectoryInfo dir = new DirectoryInfo(currentPath);
            if (dir.Parent != null)
            {
                LoadDirectory(dir.Parent.FullName);
            }
        }

        private void LstItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstItems.SelectedItem == null) return;
            string selected = lstItems.SelectedItem.ToString();

            if (selected.StartsWith("❌")) return;

            string cleanName = selected.Substring(3);
            string fullPath = Path.Combine(currentPath, cleanName);

            picPreview.Visible = false;
            txtPreview.Visible = false;

            try
            {
                if (selected.StartsWith("📁"))
                {
                    DirectoryInfo di = new DirectoryInfo(fullPath);
                    txtInfo.Text = $"ПАПКА: {di.Name}\r\nПовний шлях: {di.FullName}\r\nСтворено: {di.CreationTime}";
                }
                else if (selected.StartsWith("📄"))
                {
                    FileInfo fi = new FileInfo(fullPath);
                    txtInfo.Text = $"ФАЙЛ: {fi.Name}\r\nРозмір: {fi.Length} байт\r\nСтворено: {fi.CreationTime}\r\nРозширення: {fi.Extension}";

                    string ext = fi.Extension.ToLower();
                    if (ext == ".jpg" || ext == ".png" || ext == ".bmp" || ext == ".gif")
                    {
                        picPreview.ImageLocation = fullPath;
                        picPreview.Visible = true;
                    }
                    else if (ext == ".txt" || ext == ".cs" || ext == ".xml" || ext == ".log")
                    {
                        txtPreview.Text = File.ReadAllText(fullPath);
                        txtPreview.Visible = true;
                    }
                }
            }
            catch { txtInfo.Text = "Помилка читання властивостей."; }
        }

        private void LstItems_DoubleClick(object sender, EventArgs e)
        {
            if (lstItems.SelectedItem == null) return;
            string selected = lstItems.SelectedItem.ToString();

            if (selected.StartsWith("📁"))
            {
                string cleanName = selected.Substring(3);
                LoadDirectory(Path.Combine(currentPath, cleanName));
            }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FileManagerForm());
        }
    }
}