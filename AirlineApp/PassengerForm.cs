using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Crmf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace AirlineApp
{
    public class PassengerForm : Form
    {
        private static PassengerForm instance;

        private DataGridView grid;
        private TextBox txtName;
        private TextBox txtPhone;
        private TextBox txtSearch;

        private int selectedId = -1;

        private readonly Color darkBlue =
            Color.FromArgb(16, 36, 58);

        private readonly Color panelBlue =
            Color.FromArgb(29, 58, 84);

        private readonly Color accentBlue =
            Color.FromArgb(22, 119, 200);

        public static void ShowForm()
        {
            if (instance == null || instance.IsDisposed)
                instance = new PassengerForm();

            instance.Show();
            instance.WindowState = FormWindowState.Normal;
            instance.BringToFront();
        }

        public PassengerForm()
        {
            Text = "Пассажиры";
            BackColor = darkBlue;
            ForeColor = Color.White;
            Size = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();
            LoadPassengers();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 65;
            header.BackColor = panelBlue;

            Label title = new Label();
            title.Text = "ПАССАЖИРЫ";
            title.Font = new Font(
                "Segoe UI", 18, FontStyle.Bold);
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

            Button btnSearch = CreateButton(
                "Найти", accentBlue);

            btnSearch.Location = new Point(330, 17);
            btnSearch.Width = 100;
            btnSearch.Click += (s, e) => LoadPassengers();

            Button btnRefresh = CreateButton(
                "Обновить", panelBlue);

            btnRefresh.Location = new Point(440, 17);
            btnRefresh.Width = 120;
            btnRefresh.Click += (s, e) => LoadPassengers();

            content.Controls.Add(txtSearch);
            content.Controls.Add(btnSearch);
            content.Controls.Add(btnRefresh);

            grid = new DataGridView();
            grid.AutoGenerateColumns = false;

            // Столбец ID
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPassengerId",
                DataPropertyName = "passenger_id",
                HeaderText = "ID",
                FillWeight = 10
            });

            // Столбец ФИО
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFullName",
                DataPropertyName = "full_name",
                HeaderText = "ФИО",
                FillWeight = 30
            });

            // Столбец телефона
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPhoneNumber",
                DataPropertyName = "phone_number",
                HeaderText = "Телефон",
                FillWeight = 40
            });
            grid.Location = new Point(20, 60);
            grid.Size = new Size(950, 330);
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

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                panelBlue;

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.EnableHeadersVisualStyles = false;

            grid.DefaultCellStyle.Font =new Font("Segoe UI", 10);

            // Цвет обычного текста
            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(30, 45, 60);

            // Цвет фона обычной строки
            grid.DefaultCellStyle.BackColor =
                Color.White;

            // Цвет текста выбранной строки
            grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            // Цвет выбранной строки
            grid.DefaultCellStyle.SelectionBackColor =
                accentBlue;

            // Чередование цветов строк
            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 245, 250);

            grid.CellClick += Grid_CellClick;

            content.Controls.Add(grid);

            // Панель для редактирования пассажира
            Panel editPanel = new Panel();

            editPanel.Dock = DockStyle.Bottom;
            editPanel.Height = 150;
            editPanel.BackColor = Color.White;
            editPanel.Padding = new Padding(20);
            Label lblName = new Label();
            lblName.Text = "ФИО:";
            lblName.Location = new Point(15, 15);
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10);

            txtName = new TextBox();
            txtName.Location = new Point(15, 40);
            txtName.Width = 300;
            txtName.Font = new Font("Segoe UI", 11);

            Label lblPhone = new Label();
            lblPhone.Text = "Телефон:";
            lblPhone.Location = new Point(340, 15);
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10);

            txtPhone = new TextBox();
            txtPhone.Location = new Point(340, 40);
            txtPhone.Width = 250;
            txtPhone.Font = new Font("Segoe UI", 11);

            // Кнопка добавления
            Button btnAdd = CreateButton(
                "Добавить", accentBlue);

            btnAdd.Location = new Point(15, 90);
            btnAdd.Width = 130;
            btnAdd.Click += (s, e) => AddPassenger();

            // Кнопка изменения
            Button btnUpdate = CreateButton(
                "Изменить", panelBlue);

            btnUpdate.Location = new Point(160, 90);
            btnUpdate.Width = 130;
            btnUpdate.Click += (s, e) => UpdatePassenger();

            // Кнопка удаления
            Button btnDelete = CreateButton(
                "Удалить", Color.FromArgb(180, 55, 55));

            btnDelete.Location = new Point(305, 90);
            btnDelete.Width = 130;
            btnDelete.Click += (s, e) => DeletePassenger();

            // Добавляем элементы на панель
            editPanel.Controls.Add(lblName);
            editPanel.Controls.Add(txtName);
            editPanel.Controls.Add(lblPhone);
            editPanel.Controls.Add(txtPhone);
            editPanel.Controls.Add(btnAdd);
            editPanel.Controls.Add(btnUpdate);
            editPanel.Controls.Add(btnDelete);

            // Добавляем панель на форму
            content.Controls.Add(editPanel);

            Controls.Add(content);

            FormClosed += (s, e) => instance = null;
        }

        private Button CreateButton(
            string text,
            Color color)
        {
            Button button = new Button();

            button.Text = text;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            return button;
        }

        private void LoadPassengers()
        {
            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "SELECT * FROM Passenger";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        sql +=
                            " WHERE full_name LIKE @search " +
                            "OR phone_number LIKE @search";
                    }

                    sql += " ORDER BY passenger_id";

                    using (MySqlCommand command =
                        new MySqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                        {
                            command.Parameters.AddWithValue(
                                "@search",
                                "%" + txtSearch.Text + "%");
                        }

                        DataTable table = new DataTable();

                        using (MySqlDataAdapter adapter =
                            new MySqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        // Отключаем обработчик на время загрузки
                        grid.CellClick -= Grid_CellClick;
                        grid.DataSource = table;

                        // Возвращаем обработчик
                        grid.CellClick += Grid_CellClick;

                        grid.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки данных: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Игнорируем нажатие на заголовок таблицы
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            // Проверяем, что строка содержит данные
            if (row.IsNewRow)
                return;

            // Получаем ID выбранного пассажира
            object idValue = row.Cells["colPassengerId"].Value;

            if (idValue == null || idValue == DBNull.Value)
                return;

            selectedId = Convert.ToInt32(idValue);

            // Заполняем поля ФИО и телефона
            txtName.Text = Convert.ToString(
                row.Cells["colFullName"].Value);

            txtPhone.Text = Convert.ToString(
                row.Cells["colPhoneNumber"].Value);
        }

        private void AddPassenger()
        {
            if (!ValidateInput())
                return;

            try
            {
                using (MySqlConnection connection =
                    Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "INSERT INTO Passenger " +
                        "(full_name, phone_number) " +
                        "VALUES (@name, @phone)";

                    using (MySqlCommand command =
                        new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@phone", txtPhone.Text.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Пассажир добавлен.");

                ClearFields();
                LoadPassengers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить пассажира: " +
                    ex.Message);
            }
        }

        private void UpdatePassenger()
        {
            if (selectedId == -1)
            {
                MessageBox.Show(
                    "Выберите пассажира в таблице.");
                return;
            }

            if (!ValidateInput())
                return;

            try
            {
                using (MySqlConnection connection =
                    Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "UPDATE Passenger SET " +
                        "full_name = @name, " +
                        "phone_number = @phone " +
                        "WHERE passenger_id = @id";

                    using (MySqlCommand command =
                        new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@phone", txtPhone.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@id", selectedId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные изменены.");

                ClearFields();
                LoadPassengers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось изменить данные: " +
                    ex.Message);
            }
        }

        private void DeletePassenger()
        {
            if (selectedId == -1)
            {
                MessageBox.Show(
                    "Выберите пассажира в таблице.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранного пассажира?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (MySqlConnection connection =
                    Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                        "DELETE FROM Passenger " +
                        "WHERE passenger_id = @id";

                    using (MySqlCommand command =
                        new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@id", selectedId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Пассажир удалён.");

                ClearFields();
                LoadPassengers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить пассажира. " +
                    "Возможно, у него есть связанные билеты.\n" +
                    ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите ФИО.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон.");
                return false;
            }

            if (txtPhone.Text.Trim().Length != 12)
            {
                MessageBox.Show(
                    "Телефон должен содержать 12 символов.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtName.Clear();
            txtPhone.Clear();
            grid.ClearSelection();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // PassengerForm
            // 
            this.ClientSize = new System.Drawing.Size(466, 538);
            this.Name = "PassengerForm";
            this.ResumeLayout(false);

        }
    }
}