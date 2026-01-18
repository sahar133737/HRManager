using System;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class OrdersForm : Form
    {
        private User currentUser;
        private DataGridView dgvOrders;
        private Button btnAdd;
        private Button btnRefresh;
        private ComboBox cmbOrderTypeFilter;
        private ComboBox cmbEmployeeFilter;

        public OrdersForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadOrders();
            LoadFilters();
            this.KeyPreview = true;
            this.KeyDown += OrdersForm_KeyDown;
        }

        private void OrdersForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Кадровые приказы", HelpContent.GetHelpForForm("Кадровые приказы"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dgvOrders = new DataGridView();
            this.btnAdd = new Button();
            this.btnRefresh = new Button();
            this.cmbOrderTypeFilter = new ComboBox();
            this.cmbEmployeeFilter = new ComboBox();
            Label lblOrderType = new Label();
            Label lblEmployee = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            // Labels
            lblOrderType.Text = "Тип приказа:";
            lblOrderType.Location = new System.Drawing.Point(12, 15);
            lblOrderType.Size = new System.Drawing.Size(80, 13);

            lblEmployee.Text = "Сотрудник:";
            lblEmployee.Location = new System.Drawing.Point(250, 15);
            lblEmployee.Size = new System.Drawing.Size(70, 13);

            // cmbOrderTypeFilter
            this.cmbOrderTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOrderTypeFilter.FormattingEnabled = true;
            this.cmbOrderTypeFilter.Location = new System.Drawing.Point(100, 12);
            this.cmbOrderTypeFilter.Size = new System.Drawing.Size(150, 21);
            this.cmbOrderTypeFilter.SelectedIndexChanged += cmbOrderTypeFilter_SelectedIndexChanged;

            // cmbEmployeeFilter
            this.cmbEmployeeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmployeeFilter.FormattingEnabled = true;
            this.cmbEmployeeFilter.Location = new System.Drawing.Point(330, 12);
            this.cmbEmployeeFilter.Size = new System.Drawing.Size(250, 21);
            this.cmbEmployeeFilter.SelectedIndexChanged += cmbEmployeeFilter_SelectedIndexChanged;

            // dgvOrders
            this.dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location = new System.Drawing.Point(12, 50);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Size = new System.Drawing.Size(1000, 500);
            this.dgvOrders.TabIndex = 0;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(12, 560);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 30);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Создать приказ";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += btnAdd_Click;

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(892, 560);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += btnRefresh_Click;

            // OrdersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbEmployeeFilter);
            this.Controls.Add(this.cmbOrderTypeFilter);
            this.Controls.Add(lblEmployee);
            this.Controls.Add(lblOrderType);
            this.Controls.Add(this.dgvOrders);
            this.Name = "OrdersForm";
            this.Text = "Кадровые приказы";
            this.WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadFilters()
        {
            cmbOrderTypeFilter.Items.Clear();
            cmbOrderTypeFilter.Items.Add("Все типы");
            cmbOrderTypeFilter.Items.AddRange(new string[] { "Прием", "Перевод", "Увольнение", "Отпуск", "Командировка", "Поощрение", "Взыскание" });
            cmbOrderTypeFilter.SelectedIndex = 0;

            cmbEmployeeFilter.Items.Clear();
            cmbEmployeeFilter.Items.Add("Все сотрудники");
            var employees = DatabaseHelper.GetEmployees();
            foreach (var emp in employees)
            {
                cmbEmployeeFilter.Items.Add($"{emp.FullName} (ID: {emp.Id})");
            }
            cmbEmployeeFilter.SelectedIndex = 0;
        }

        private void LoadOrders()
        {
            int? employeeId = null;
            if (cmbEmployeeFilter.SelectedIndex > 0)
            {
                var selected = cmbEmployeeFilter.SelectedItem.ToString();
                var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
                if (int.TryParse(idPart, out int id))
                    employeeId = id;
            }

            var orders = DatabaseHelper.GetOrders(employeeId);
            
            if (cmbOrderTypeFilter.SelectedIndex > 0)
            {
                var filterType = cmbOrderTypeFilter.SelectedItem.ToString();
                orders = orders.Where(o => o.OrderType == filterType).ToList();
            }

            dgvOrders.DataSource = orders.Select(o => new
            {
                o.Id,
                Номер = o.OrderNumber,
                Дата = o.OrderDate.ToShortDateString(),
                Тип = o.OrderType,
                Сотрудник = GetEmployeeName(o.EmployeeId),
                Содержание = o.Content,
                Дата_вступления = o.EffectiveDate?.ToShortDateString() ?? ""
            }).ToList();
        }

        private string GetEmployeeName(int employeeId)
        {
            var emp = DatabaseHelper.GetEmployee(employeeId);
            return emp?.FullName ?? "";
        }

        private void cmbOrderTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void cmbEmployeeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
            LoadFilters();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new OrderForm(null, currentUser);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadOrders();
            }
        }
    }
}
