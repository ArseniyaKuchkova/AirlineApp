using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirlineApp
{
    public partial class CustomerForm : Form
    {
        private static CustomerForm instance;

        private DataGridView grid;
        private TextBox txtName;
        private TextBox txtAddress;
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
                instance = new CustomerForm();

            instance.Show();
            instance.WindowState = FormWindowState.Normal;
            instance.BringToFront();
        }

        public CustomerForm()
        {
            Text = "Заказчики";
            BackColor = darkBlue;
            ForeColor = Color.White;
            Size = new Size(1050, 650);
            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();
            LoadCustomers();
        }

        private void BuildInterface()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 65;
            header.BackColor = panelBlue;

            Label title = new Label();
            title.Text = "ЗАКАЗЧИКИ";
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
            btnSearch.Click += (s, e) => LoadCustomers();

            Button btnRefresh = CreateButton(
            "Обновить", panelBlue);

            btnRefresh.Location = new Point(440, 17);
            btnRefresh.Width = 120;
            btnRefresh.Click += (s, e) => LoadCustomers();

            content.Controls.Add(txtSearch);
            content.Controls.Add(btnSearch);
            content.Controls.Add(btnRefresh);

            grid = new DataGridView();
            grid.AutoGenerateColumns = false;

            // Столбец ID
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCustomerId",
                DataPropertyName = "customer_id",
                HeaderText = "ID",
                FillWeight = 10
            });

            // Столбец юридического наименования
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLegalName",
                DataPropertyName = "legal_name",
                HeaderText = "Юридическое наименование",
                FillWeight = 40
            });

            // Столбец юридического адреса
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLegalAddress",
                DataPropertyName = "legal_address",
                HeaderText = "Юридический адрес",
                FillWeight = 50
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

            grid.DefaultCellStyle.Font =
            new Font("Segoe UI", 10);

            grid.DefaultCellStyle.ForeColor =
            Color.FromArgb(30, 45, 60);

            grid.DefaultCellStyle.BackColor =
            Color.White;

            grid.DefaultCellStyle.SelectionForeColor =
            Color.White;

            grid.DefaultCellStyle.SelectionBackColor =
            accentBlue;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(240, 245, 250);

            grid.CellClick += Grid_CellClick;

            content.Controls.Add(grid);

            // Панель редактирования заказчика
            Panel editPanel = new Panel();
            editPanel.Dock = DockStyle.Bottom;
            editPanel.Height = 150;
            editPanel.BackColor = Color.White;
            editPanel.Padding = new Padding(20);

            Label lblName = new Label();
            lblName.Text = "Юридическое наименование:";
            lblName.Location = new Point(15, 15);
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10);

            txtName = new TextBox();
            txtName.Location = new Point(15, 40);
            txtName.Width = 400;
            txtName.Font = new Font("Segoe UI", 11);

            Label lblAddress = new Label();
            lblAddress.Text = "Юридический адрес:";
            lblAddress.Location = new Point(435, 15);
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 10);

            txtAddress = new TextBox();
            txtAddress.Location = new Point(435, 40);
            txtAddress.Width = 480;
            txtAddress.Font = new Font("Segoe UI", 11);

            // Кнопка добавления
            Button btnAdd = CreateButton(
            "Добавить", accentBlue);

            btnAdd.Location = new Point(15, 90);
            btnAdd.Width = 130;
            btnAdd.Click += (s, e) => AddCustomer();

            // Кнопка изменения
            Button btnUpdate = CreateButton(
            "Изменить", panelBlue);

            btnUpdate.Location = new Point(160, 90);
            btnUpdate.Width = 130;
            btnUpdate.Click += (s, e) => UpdateCustomer();

            // Кнопка удаления
            Button btnDelete = CreateButton(
            "Удалить", Color.FromArgb(180, 55, 55));

            btnDelete.Location = new Point(305, 90);
            btnDelete.Width = 130;
            btnDelete.Click += (s, e) => DeleteCustomer();

            editPanel.Controls.Add(lblName);
            editPanel.Controls.Add(txtName);
            editPanel.Controls.Add(lblAddress);
            editPanel.Controls.Add(txtAddress);
            editPanel.Controls.Add(btnAdd);
            editPanel.Controls.Add(btnUpdate);
            editPanel.Controls.Add(btnDelete);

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

        private void LoadCustomers()
        {
            try
            {
                using (MySqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string sql =
                    "SELECT customer_id, legal_name, legal_address " +
                    "FROM customer";

                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        sql +=
                        " WHERE legal_name LIKE @search " +
                        "OR legal_address LIKE @search";
                    }

                    sql += " ORDER BY customer_id";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                        {
                            command.Parameters.AddWithValue(
                            "@search",
                            "%" + txtSearch.Text.Trim() + "%");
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
                "Ошибка загрузки заказчиков: " + ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(
        object sender,
        DataGridViewCellEventArgs e)
        {
            // Игнорируем нажатие на заголовок таблицы
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            if (row.IsNewRow)
                return;

            object idValue = row.Cells["colCustomerId"].Value;

            if (idValue == null || idValue == DBNull.Value)
                return;

            selectedId = Convert.ToInt32(idValue);

            txtName.Text = Convert.ToString(
            row.Cells["colLegalName"].Value);

            txtAddress.Text = Convert.ToString(
            row.Cells["colLegalAddress"].Value);
        }

        private void AddCustomer()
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
                    "INSERT INTO customer " +
                    "(legal_name, legal_address) " +
                    "VALUES (@name, @address)";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                        "@name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                        "@address",
                        string.IsNullOrWhiteSpace(txtAddress.Text)
                        ? (object)DBNull.Value
                        : txtAddress.Text.Trim());

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Заказчик добавлен.");

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось добавить заказчика: " +
                ex.Message);
            }
        }

        private void UpdateCustomer()
        {
            if (selectedId == -1)
            {
                MessageBox.Show(
                "Выберите заказчика в таблице.");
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
                    "UPDATE customer SET " +
                    "legal_name = @name, " +
                    "legal_address = @address " +
                    "WHERE customer_id = @id";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                        "@name", txtName.Text.Trim());

                        command.Parameters.AddWithValue(
                        "@address",
                        string.IsNullOrWhiteSpace(txtAddress.Text)
                        ? (object)DBNull.Value
                        : txtAddress.Text.Trim());

                        command.Parameters.AddWithValue(
                        "@id", selectedId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные заказчика изменены.");

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось изменить данные заказчика: " +
                ex.Message);
            }
        }

        private void DeleteCustomer()
        {
            if (selectedId == -1)
            {
                MessageBox.Show(
                "Выберите заказчика в таблице.");
                return;
            }

            DialogResult result = MessageBox.Show(
            "Удалить выбранного заказчика?",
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
                    "DELETE FROM customer " +
                    "WHERE customer_id = @id";

                    using (MySqlCommand command =
                    new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue(
                        "@id", selectedId);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Заказчик удалён.");

                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "Не удалось удалить заказчика. " +
                "Возможно, с ним связаны заказы.\n" +
                ex.Message);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show(
                "Введите юридическое наименование.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtName.Clear();
            txtAddress.Clear();
            grid.ClearSelection();
        }
    }
}
