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
    public partial class MainForm : Form
    {
        private readonly Color darkBlue =
            Color.FromArgb(16, 36, 58);

        private readonly Color panelBlue =
            Color.FromArgb(29, 58, 84);

        private readonly Color accentBlue =
            Color.FromArgb(22, 119, 200);
        public MainForm()
        {
            InitializeComponent();
            Text = "Airline System";
            BackColor = darkBlue;
            ForeColor = Color.White;
            Size = new Size(1200, 750);
            MinimumSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;

            BuildInterface();
        }
        private void BuildInterface()
        {
            MenuStrip menu = new MenuStrip();

            menu.BackColor = panelBlue;
            menu.ForeColor = Color.White;

            ToolStripMenuItem dataMenu =
                new ToolStripMenuItem("Справочники");

            dataMenu.DropDownItems.Add(
                "Пассажиры", null,
                (s, e) => PassengerForm.ShowForm());

            dataMenu.DropDownItems.Add(
                "Сотрудники", null,
                (s, e) => MessageBox.Show(
                    "Форма сотрудников будет добавлена далее."));

            ToolStripMenuItem exitMenu =
                new ToolStripMenuItem("Выход");

            exitMenu.Click += (s, e) => Close();

            menu.Items.Add(dataMenu);
            menu.Items.Add(exitMenu);

            MainMenuStrip = menu;
            Controls.Add(menu);

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 100;
            header.BackColor = panelBlue;

            Label title = new Label();
            title.Text = "AIRLINE SYSTEM";
            title.Font = new Font(
                "Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.Location = new Point(30, 18);
            title.AutoSize = true;

            Label subtitle = new Label();
            subtitle.Text =
                "Система управления авиакомпанией";
            subtitle.Font = new Font("Segoe UI", 11);
            subtitle.ForeColor =
                Color.FromArgb(181, 201, 218);
            subtitle.Location = new Point(34, 60);
            subtitle.AutoSize = true;

            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            Controls.Add(header);

            Panel buttonsPanel = new Panel();
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Padding = new Padding(30);
            buttonsPanel.BackColor = darkBlue;

            TableLayoutPanel grid = new TableLayoutPanel();
            grid.Dock = DockStyle.Fill;
            grid.ColumnCount = 2;
            grid.RowCount = 3;

            grid.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 50));

            grid.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(
                new RowStyle(SizeType.Percent, 50));

            grid.Controls.Add(
                CreateButton("Пассажиры",
                    "Просмотр и редактирование",
                    () => PassengerForm.ShowForm()), 0, 0);

            grid.Controls.Add(
                CreateButton("Заказчики",
                    "Учёт заказчиков",
                    () => CustomerForm.ShowForm()), 1, 0);


            grid.Controls.Add(
                CreateButton("Сотрудники",
                    "Учёт сотрудников",
                    () => EmployeeForm.ShowForm()), 1, 0);

            grid.Controls.Add(
                CreateButton("Рейсы",
                    "Расписание и статусы",
                    () => MessageBox.Show(
                        "Форма рейсов будет добавлена далее.")),
                0, 1);

            grid.Controls.Add(
                CreateButton("Билеты",
                    "Учёт и регистрация билетов",
                    () => MessageBox.Show(
                        "Форма билетов будет добавлена далее.")),
                1, 1);

            buttonsPanel.Controls.Add(grid);
            Controls.Add(buttonsPanel);

            ToolStrip toolBar = new ToolStrip();
            toolBar.Dock = DockStyle.Bottom;
            toolBar.BackColor = panelBlue;

            ToolStripButton refreshButton =
                new ToolStripButton("Обновить");

            refreshButton.Click += (s, e) =>
                MessageBox.Show("Главное окно обновлено.");

            toolBar.Items.Add(refreshButton);
            Controls.Add(toolBar);
        }

        private Button CreateButton(
            string title,
            string description,
            Action action)
        {
            Button button = new Button();

            button.Text = title + Environment.NewLine
                + description;

            button.Font = new Font(
                "Segoe UI", 13, FontStyle.Bold);

            button.BackColor = panelBlue;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;

            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(10);
            button.Cursor = Cursors.Hand;

            button.Click += (s, e) => action();

            return button;
        }
    
        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
