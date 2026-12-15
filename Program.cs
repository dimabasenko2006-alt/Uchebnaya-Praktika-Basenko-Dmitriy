using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SmartShoppingList
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        private readonly DatabaseModule _db;
        private readonly BudgetLogic _logic;

        private Label lblBudgetInfo = null!;
        private Label lblRemaining = null!;
        private TextBox txtBudget = null!;
        private Button btnUpdateBudget = null!;

        private TextBox txtName = null!;
        private ComboBox cmbCategory = null!;
        private TextBox txtPrice = null!;
        private NumericUpDown numQty = null!;
        private Button btnAdd = null!;

        private DataGridView dgvItems = null!;
        private Button btnToggleBought = null!;
        private Button btnDelete = null!;
        private Button btnStats = null!;

        public MainForm()
        {
            _db = new DatabaseModule();
            _logic = new BudgetLogic();
            InitializeUI();
            RefreshData();
        }

        private void InitializeUI()
        {
            Text = "Умный список покупок с расчетом бюджета";
            Size = new Size(840, 560);
            MinimumSize = new Size(840, 500);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);

            // Панель бюджета
            var pnlBudget = new GroupBox
            {
                Text = "Управление бюджетом",
                Location = new Point(15, 10),
                Size = new Size(790, 85),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblBudgetInfo = new Label
            {
                Location = new Point(15, 25),
                Size = new Size(470, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            lblRemaining = new Label
            {
                Location = new Point(15, 50),
                Size = new Size(470, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var lblSetBudget = new Label
            {
                Text = "Лимит (руб.):",
                Location = new Point(500, 35),
                Size = new Size(95, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            txtBudget = new TextBox
            {
                Location = new Point(595, 32),
                Size = new Size(95, 27),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnUpdateBudget = new Button
            {
                Text = "Задать",
                Location = new Point(695, 31),
                Size = new Size(80, 29),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnUpdateBudget.Click += BtnUpdateBudget_Click;

            pnlBudget.Controls.AddRange(new Control[] { lblBudgetInfo, lblRemaining, lblSetBudget, txtBudget, btnUpdateBudget });

            // Панель добавления товара
            var pnlAdd = new GroupBox
            {
                Text = "Добавить товар",
                Location = new Point(15, 105),
                Size = new Size(790, 75),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtName = new TextBox
            {
                PlaceholderText = "Название товара",
                Location = new Point(15, 30),
                Size = new Size(225, 27),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            cmbCategory = new ComboBox
            {
                Location = new Point(250, 30),
                Size = new Size(155, 27),
                DropDownStyle = ComboBoxStyle.DropDown,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            cmbCategory.Items.AddRange(new object[] { "Продукты", "Бытовая химия", "Одежда", "Техника", "Разное" });
            cmbCategory.SelectedIndex = 0;

            txtPrice = new TextBox
            {
                PlaceholderText = "Цена",
                Location = new Point(415, 30),
                Size = new Size(100, 27),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            numQty = new NumericUpDown
            {
                Location = new Point(525, 30),
                Size = new Size(70, 27),
                Minimum = 1,
                Maximum = 1000,
                Value = 1,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            btnAdd = new Button
            {
                Text = "Добавить в список",
                Location = new Point(605, 29),
                Size = new Size(170, 29),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnAdd.Click += BtnAdd_Click;

            pnlAdd.Controls.AddRange(new Control[] { txtName, cmbCategory, txtPrice, numQty, btnAdd });

            // Таблица списка покупок
            dgvItems = new DataGridView
            {
                Location = new Point(15, 190),
                Size = new Size(790, 265),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };

            var colId = new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 35 };
            var colStatus = new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", FillWeight = 75 };
            var colName = new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Товар", FillWeight = 200 };
            var colCategory = new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Категория", FillWeight = 120 };
            var colPrice = new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Цена (руб.)", FillWeight = 90 };
            var colQty = new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Кол-во", FillWeight = 55 };
            var colTotal = new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Сумма (руб.)", FillWeight = 95 };

            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colId, colStatus, colName, colCategory, colPrice, colQty, colTotal });

            // Кнопки управления списком
            btnToggleBought = new Button
            {
                Text = "Отметить купленным / вернуть",
                Location = new Point(15, 468),
                Size = new Size(235, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnToggleBought.Click += BtnToggleBought_Click;

            btnDelete = new Button
            {
                Text = "Удалить выбранный",
                Location = new Point(260, 468),
                Size = new Size(175, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnDelete.Click += BtnDelete_Click;

            btnStats = new Button
            {
                Text = "Статистика по категориям",
                Location = new Point(585, 468),
                Size = new Size(220, 35),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnStats.Click += BtnStats_Click;

            Controls.AddRange(new Control[] { pnlBudget, pnlAdd, dgvItems, btnToggleBought, btnDelete, btnStats });
        }

        private void RefreshData()
        {
            var items = _db.GetAllItems();
            var limit = _db.GetBudgetLimit();
            var planned = _logic.CalculateTotalPlanned(items);
            var spent = _logic.CalculateSpent(items);
            var remaining = _logic.CalculateRemainingBudget(limit, items);

            txtBudget.Text = limit.ToString("F2");
            lblBudgetInfo.Text = $"Бюджет: {limit:F2} руб. | План: {planned:F2} руб. | Куплено: {spent:F2} руб.";

            if (remaining < 0)
            {
                lblRemaining.ForeColor = Color.Crimson;
                lblRemaining.Text = $"ВНИМАНИЕ! Превышение бюджета на {Math.Abs(remaining):F2} руб.";
            }
            else
            {
                lblRemaining.ForeColor = Color.ForestGreen;
                lblRemaining.Text = $"Доступный остаток: {remaining:F2} руб.";
            }

            dgvItems.Rows.Clear();
            foreach (var item in items)
            {
                int rowIndex = dgvItems.Rows.Add(
                    item.Id,
                    item.IsBought ? "Куплено" : "В списке",
                    item.Name,
                    item.Category,
                    item.Price.ToString("F2"),
                    item.Quantity,
                    item.TotalCost.ToString("F2")
                );

                if (item.IsBought)
                {
                    dgvItems.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 245, 230);
                }
            }
        }

        private void BtnUpdateBudget_Click(object? sender, EventArgs e)
        {
            if (decimal.TryParse(txtBudget.Text.Replace('.', ','), out decimal newLimit) && newLimit >= 0)
            {
                _db.UpdateBudgetLimit(newLimit);
                RefreshData();
            }
            else
            {
                MessageBox.Show("Введите корректную сумму бюджета.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string category = string.IsNullOrWhiteSpace(cmbCategory.Text) ? "Разное" : cmbCategory.Text.Trim();
            int qty = (int)numQty.Value;

            _db.AddItem(new ShoppingItem
            {
                Name = name,
                Category = category,
                Price = price,
                Quantity = qty
            });

            txtName.Clear();
            txtPrice.Clear();
            numQty.Value = 1;
            RefreshData();
        }

        private void BtnToggleBought_Click(object? sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["Id"].Value);
            _db.ToggleBoughtStatus(id);
            RefreshData();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["Id"].Value);
            _db.DeleteItem(id);
            RefreshData();
        }

        private void BtnStats_Click(object? sender, EventArgs e)
        {
            var items = _db.GetAllItems();
            var stats = _logic.GetExpensesByCategory(items);
            if (stats.Count == 0)
            {
                MessageBox.Show("Список покупок пуст.", "Статистика", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string report = string.Join(Environment.NewLine, stats.Select(kvp => $"• {kvp.Key}: {kvp.Value:F2} руб."));
            MessageBox.Show(report, "Расходы по категориям", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
