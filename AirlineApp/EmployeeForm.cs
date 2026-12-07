using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace AirlineApp
{
    public partial class EmployeeForm : Form
    {
        private static EmployeeForm instance;

        private DataGridView grid;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtSearch;
        private PictureBox pictureEmployee;

        private int selectedId = -1;
        private byte[] selectedPhotoBytes;
        private bool photoChanged = false;

        private readonly Color darkBlue =
        Color.FromArgb(16, 36, 58);

        private readonly Color panelBlue =
        Color.FromArgb(29, 58, 84);

        private readonly Color accentBlue =
        Color.FromArgb(22, 119, 200);

        public static void ShowForm()
        {
            if (instance == null || instance.IsDisposed)
                instance = new EmployeeForm();

            instance.Show();
            instance.WindowState = FormWindowState.Normal;
            instance.BringToFront();
        }

        public EmployeeForm()
        {
            InitializeComponent();

            Text = "Сотрудники";
            BackColor = darkBlue;
            ForeColor = Color.White;
            Size = new Size(1050, 700);
            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();
            LoadEmployees();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 65;
            header.BackColor = panelBlue;

            Label title = new Label();
            title.Text = "СОТРУДНИКИ";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(20, 15);
            title.AutoSize = true;

            header.Controls.Add(title);
            Controls.Add(header);

            Panel content = new Panel();
            content.Dock = DockStyle.Fill;
            content.Padding = new Padding(20);
            content.BackColor = darkBlue;

            txtSearch = new TextBox();
            txtSearch.Location = new Point(20, 20);
            txtSearch.Width = 300;
            txtSearch.Font = new Font("Segoe UI", 11);

            Button btnSearch = CreateButton("Найти", accentBlue);
            btnSearch.Location = new Point(330, 17);
            btnSearch.Width = 100;
            btnSearch.Click += (s, e) => LoadEmployees();

            Button btnRefresh = CreateButton("Обновить", panelBlue);
            btnRefresh.Location = new Point(440, 17);
            btnRefresh.Width = 120;
            btnRefresh.Click += (s, e) => LoadEmployees();

            content.Controls.Add(txtSearch);
            content.Controls.Add(btnSearch);
            content.Controls.Add(btnRefresh);

            grid = new DataGridView();
            grid.AutoGenerateColumns = false;

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmployeeId",
                DataPropertyName = "employee_id",
                HeaderText = "ID",
                FillWeight = 10
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmployeeName",
                DataPropertyName = "employee_full_name",
                HeaderText = "ФИО",
                FillWeight = 45
            });

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmployeePhone",
                DataPropertyName = "employee_phone_number",
                HeaderText = "Телефон",
                FillWeight = 30
            });

            grid.Location = new Point(20, 60);
            grid.Size = new Size(950, 300);
            grid.Anchor =
            AnchorStyles.Top |
            AnchorStyles.Left |
            AnchorStyles.Right;

            grid.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.RowHeadersVisible = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = panelBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);

            grid.EnableHeadersVisualStyles = false;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.DefaultCellStyle.ForeColor =
            Color.FromArgb(30, 45, 60);
            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = accentBlue;
            grid.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(240, 245, 250);

            grid.CellClick += Grid_CellClick;
            content.Controls.Add(grid);

            // Панель редактирования
            Panel editPanel = new Panel();
            editPanel.Dock = DockStyle.Bottom;
            editPanel.Height = 220;
            editPanel.BackColor = Color.White;
            editPanel.Padding = new Padding(20);

            Label lblName = new Label();
            lblName.Text = "ФИО:";
            lblName.Location = new Point(15, 15);
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10);

            txtName = new TextBox();
            txtName.Location = new Point(15, 40);
            txtName.Width = 330;
            txtName.Font = new Font("Segoe UI", 11);

            Label lblPhone = new Label();
            lblPhone.Text = "Телефон (12 символов):";
            lblPhone.Location = new Point(365, 15);
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10);

            txtPhone = new TextBox();
            txtPhone.Location = new Point(365, 40);
            txtPhone.Width = 250;
            txtPhone.Font = new Font("Segoe UI", 11);

            pictureEmployee = new PictureBox();
            pictureEmployee.Location = new Point(650, 15);
            pictureEmployee.Size = new Size(120, 100);
            pictureEmployee.BorderStyle = BorderStyle.FixedSingle;
            pictureEmployee.SizeMode = PictureBoxSizeMode.Zoom;
            pictureEmployee.BackColor = Color.WhiteSmoke;

            Button btnChoosePhoto = CreateButton(
            "Выбрать фото", panelBlue);
            btnChoosePhoto.Location = new Point(785, 40);
            btnChoosePhoto.Width = 150;
            btnChoosePhoto.Click += (s, e) => ChoosePhoto();

            Button btnAdd = CreateButton("Добавить", accentBlue);
            btnAdd.Location = new Point(15, 150);
            btnAdd.Width = 130;
            btnAdd.Click += (s, e) => AddEmployee();

            Button btnUpdate = CreateButton("Изменить", panelBlue);
            btnUpdate.Location = new Point(160, 150);
            btnUpdate.Width = 130;
            btnUpdate.Click += (s, e) => UpdateEmployee();

            Button btnDelete = CreateButton(
            "Удалить", Color.FromArgb(180, 55, 55));
            btnDelete.Location = new Point(305, 150);
            btnDelete.Width = 130;
            btnDelete.Click += (s, e) => DeleteEmployee();

            editPanel.Controls.Add(lblName);
            editPanel.Controls.Add(txtName);
            editPanel.Controls.Add(lblPhone);
            editPanel.Controls.Add(txtPhone);
            editPanel.Controls.Add(pictureEmployee);
            editPanel.Controls.Add(btnChoosePhoto);
            editPanel.Controls.Add(btnAdd);
            editPanel.Controls.Add(btnUpdate);
            editPanel.Controls.Add(btnDelete);

            content.Controls.Add(editPanel);
            Controls.Add(content);

            FormClosed += (s, e) => instance = null;
        }

        private Button CreateButton(string text, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            return button;
        }

        private void LoadEmployees()
        {
            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                    "SELECT employee_id, employee_full_name, " +
                    "employee_phone_number FROM employee";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        sql +=
                        " WHERE employee_full_name LIKE @search " +
                        "OR employee_phone_number LIKE @search";
                    }

                    sql += " ORDER BY employee_id";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                        {
                            command.Parameters.AddWithValue(
                            "@search", "%" + txtSearch.Text.Trim() + "%");
                        }

                        DataTable table = new DataTable();

                        using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        grid.CellClick -= Grid_CellClick;
                        grid.DataSource = table;
                        grid.CellClick += Grid_CellClick;
                        grid.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Ошибка загрузки сотрудников: " + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(
        object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            if (row.IsNewRow)
                return;

            object idValue = row.Cells["colEmployeeId"].Value;

            if (idValue == null || idValue == DBNull.Value)
                return;

            selectedId = Convert.ToInt32(idValue);

            txtName.Text = Convert.ToString(
            row.Cells["colEmployeeName"].Value);

            txtPhone.Text = Convert.ToString(
            row.Cells["colEmployeePhone"].Value);

            LoadEmployeePhoto(selectedId);
        }

        private void LoadEmployeePhoto(int employeeId)
        {
            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                    "SELECT employee_photo FROM employee " +
                    "WHERE employee_id = @id";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", employeeId);

                        object result = command.ExecuteScalar();

                        selectedPhotoBytes =
                        result == null || result == DBNull.Value
                        ? null
                        : (byte[])result;

                        photoChanged = false;
                        ShowPhoto(selectedPhotoBytes);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось загрузить фото: " + ex.Message);
            }
        }

        private void ChoosePhoto()
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Выберите фотографию";
                openFileDialog.Filter =
                    "Файлы изображений (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|Все файлы (*.*)|*.*";
                openFileDialog.FilterIndex = 1;


                
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedPhotoBytes = File.ReadAllBytes(openFileDialog.FileName);

                    using (MemoryStream ms = new MemoryStream(selectedPhotoBytes))
                    {
                        Image oldImage = pictureEmployee.Image;
                        pictureEmployee.Image = Image.FromStream(ms);

                        oldImage?.Dispose();
                    }

                    pictureEmployee.SizeMode = PictureBoxSizeMode.Zoom;
                }
                try
                {
                    selectedPhotoBytes = File.ReadAllBytes(openFileDialog.FileName);
                    photoChanged = true;
                    ShowPhoto(selectedPhotoBytes);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                    "Не удалось открыть фотографию: " + ex.Message);
                }
            }
        }

        private void ShowPhoto(byte[] photoBytes)
        {
            if (pictureEmployee.Image != null)
            {
                Image oldImage = pictureEmployee.Image;
                pictureEmployee.Image = null;
                oldImage.Dispose();
            }

            if (photoBytes == null || photoBytes.Length == 0)
                return;

            using (MemoryStream stream = new MemoryStream(photoBytes))
            using (Image image = Image.FromStream(stream))
            {
                pictureEmployee.Image = new Bitmap(image);
            }
        }

        private void AddEmployee()
        {
            if (!ValidateInput())
                return;

            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                    "INSERT INTO employee " +
                    "(employee_full_name, employee_photo, employee_phone_number) " +
                    "VALUES (@name, @photo, @phone)";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                        "@name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                        "@photo",
                        selectedPhotoBytes == null
                        ? (object)DBNull.Value
                        : selectedPhotoBytes);

                        command.Parameters.AddWithValue(
                        "@phone", txtPhone.Text.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Сотрудник добавлен.");
                ClearFields();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось добавить сотрудника: " + ex.Message);
            }
        }

        private void UpdateEmployee()
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите сотрудника в таблице.");
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql;

                    if (photoChanged)
                    {
                        sql =
                        "UPDATE employee SET " +
                        "employee_full_name = @name, " +
                        "employee_phone_number = @phone, " +
                        "employee_photo = @photo " +
                        "WHERE employee_id = @id";
                    }
                    else
                    {
                        sql =
                        "UPDATE employee SET " +
                        "employee_full_name = @name, " +
                        "employee_phone_number = @phone " +
                        "WHERE employee_id = @id";
                    }

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                        "@name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                        "@phone", txtPhone.Text.Trim());

                        command.Parameters.AddWithValue("@id", selectedId);

                        if (photoChanged)
                        {
                            command.Parameters.AddWithValue(
                            "@photo",
                            selectedPhotoBytes == null
                            ? (object)DBNull.Value
                            : selectedPhotoBytes);
                        }

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные сотрудника изменены.");
                ClearFields();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось изменить данные сотрудника: " + ex.Message);
            }
        }

        private void DeleteEmployee()
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите сотрудника в таблице.");
                return;
            }

            DialogResult result = MessageBox.Show(
            "Удалить выбранного сотрудника?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                    "DELETE FROM employee WHERE employee_id = @id";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", selectedId);
                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Сотрудник удалён.");
                ClearFields();
                LoadEmployees();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось удалить сотрудника.\n" + ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите ФИО сотрудника.");
                return false;
            }

            string phone = txtPhone.Text.Trim();

            if (!Regex.IsMatch(phone, @"^[0-9+() -]{12}$"))
            {
                MessageBox.Show(
                    "Телефон должен содержать ровно 12 символов: " +
                    "цифры, +, -, скобки или пробел.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtName.Clear();
            txtPhone.Clear();

            selectedPhotoBytes = null;
            photoChanged = false;
            ShowPhoto(null);

            grid.ClearSelection();
        }

        private void EmployeeForm_Load(object sender, EventArgs e)
        {
            // Данные загружаются в конструкторе формы.
        }
    }
}