using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class OrdersForm : Form
    {
        private User currentUser;
        private DataGridView dgvOrders;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private ComboBox cmbOrderTypeFilter;
        private ComboBox cmbEmployeeFilter;
        private TextBox txtSearch;
        private Label lblSearch;
        private Label lblOrderType;
        private Label lblEmployee;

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
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnRefresh = new Button();
            this.cmbOrderTypeFilter = new ComboBox();
            this.cmbEmployeeFilter = new ComboBox();
            this.txtSearch = new TextBox();
            this.lblSearch = new Label();
            this.lblOrderType = new Label();
            this.lblEmployee = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(240, 244, 248);

            // Labels
            lblOrderType.Text = "Тип приказа:";
            lblOrderType.Location = new System.Drawing.Point(20, 20);
            lblOrderType.Size = new System.Drawing.Size(100, 20);
            lblOrderType.Font = new Font("Segoe UI", 10F);
            lblOrderType.ForeColor = Color.FromArgb(74, 85, 104);

            lblEmployee.Text = "Сотрудник:";
            lblEmployee.Location = new System.Drawing.Point(20, 50);
            lblEmployee.Size = new System.Drawing.Size(100, 20);
            lblEmployee.Font = new Font("Segoe UI", 10F);
            lblEmployee.ForeColor = Color.FromArgb(74, 85, 104);

            lblSearch.Text = "Поиск:";
            lblSearch.Location = new System.Drawing.Point(20, 80);
            lblSearch.Size = new System.Drawing.Size(100, 20);
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.ForeColor = Color.FromArgb(74, 85, 104);

            // cmbOrderTypeFilter
            this.cmbOrderTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbOrderTypeFilter.FormattingEnabled = true;
            this.cmbOrderTypeFilter.Location = new System.Drawing.Point(130, 18);
            this.cmbOrderTypeFilter.Size = new System.Drawing.Size(200, 25);
            this.cmbOrderTypeFilter.Font = new Font("Segoe UI", 10F);
            this.cmbOrderTypeFilter.SelectedIndexChanged += cmbOrderTypeFilter_SelectedIndexChanged;

            // cmbEmployeeFilter
            this.cmbEmployeeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmployeeFilter.FormattingEnabled = true;
            this.cmbEmployeeFilter.Location = new System.Drawing.Point(130, 48);
            this.cmbEmployeeFilter.Size = new System.Drawing.Size(300, 25);
            this.cmbEmployeeFilter.Font = new Font("Segoe UI", 10F);
            this.cmbEmployeeFilter.SelectedIndexChanged += cmbEmployeeFilter_SelectedIndexChanged;

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(130, 78);
            this.txtSearch.Size = new System.Drawing.Size(300, 25);
            this.txtSearch.Font = new Font("Segoe UI", 10F);
            this.txtSearch.TextChanged += TxtSearch_TextChanged;

            // dgvOrders
            this.dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrders.Location = new System.Drawing.Point(20, 110);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.ReadOnly = true;
            this.dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvOrders.Size = new System.Drawing.Size(1000, 500);
            this.dgvOrders.BackgroundColor = Color.White;
            this.dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            this.dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            this.dgvOrders.DoubleClick += dgvOrders_DoubleClick;
            this.dgvOrders.TabIndex = 0;

            // btnAdd
            this.btnAdd.BackColor = Color.FromArgb(72, 187, 120);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.Location = new System.Drawing.Point(20, 620);
            this.btnAdd.Size = new Size(120, 35);
            this.btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnAdd.Text = "+ Добавить";
            this.btnAdd.Cursor = Cursors.Hand;
            this.btnAdd.Click += btnAdd_Click;

            // btnEdit
            this.btnEdit.BackColor = Color.FromArgb(66, 153, 225);
            this.btnEdit.FlatStyle = FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnEdit.ForeColor = Color.White;
            this.btnEdit.Location = new System.Drawing.Point(150, 620);
            this.btnEdit.Size = new Size(120, 35);
            this.btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnEdit.Text = "✎ Редактировать";
            this.btnEdit.Cursor = Cursors.Hand;
            this.btnEdit.Click += btnEdit_Click;

            // btnDelete
            this.btnDelete.BackColor = Color.FromArgb(245, 101, 101);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new System.Drawing.Point(280, 620);
            this.btnDelete.Size = new Size(120, 35);
            this.btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnDelete.Text = "✗ Удалить";
            this.btnDelete.Cursor = Cursors.Hand;
            this.btnDelete.Click += btnDelete_Click;

            // btnRefresh
            this.btnRefresh.BackColor = Color.FromArgb(160, 174, 192);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(900, 620);
            this.btnRefresh.Size = new Size(120, 35);
            this.btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnRefresh.Text = "↻ Обновить";
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.Click += btnRefresh_Click;

            // OrdersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.cmbEmployeeFilter);
            this.Controls.Add(this.cmbOrderTypeFilter);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.lblOrderType);
            this.Controls.Add(this.dgvOrders);
            this.Name = "OrdersForm";
            this.Text = "Кадровые приказы";
            this.WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            
            this.Resize += OrdersForm_Resize;
        }

        private void OrdersForm_Resize(object sender, EventArgs e)
        {
            if (this.WindowState != FormWindowState.Minimized && this.dgvOrders != null)
            {
                int bottomMargin = 80;
                int topMargin = 110;
                this.dgvOrders.Height = this.ClientSize.Height - topMargin - bottomMargin;
                this.dgvOrders.Width = this.ClientSize.Width - 40;
                
                if (this.btnAdd != null)
                {
                    this.btnAdd.Top = this.ClientSize.Height - 50;
                    this.btnEdit.Top = this.ClientSize.Height - 50;
                    this.btnDelete.Top = this.ClientSize.Height - 50;
                    this.btnRefresh.Top = this.ClientSize.Height - 50;
                    this.btnRefresh.Left = this.ClientSize.Width - 140;
                }
            }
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

            // Применение поиска
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var searchText = txtSearch.Text.ToLower();
                orders = orders.Where(o =>
                    o.OrderNumber.ToLower().Contains(searchText) ||
                    o.OrderType.ToLower().Contains(searchText) ||
                    (o.Content != null && o.Content.ToLower().Contains(searchText)) ||
                    GetEmployeeName(o.EmployeeId).ToLower().Contains(searchText)
                ).ToList();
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

        private void TxtSearch_TextChanged(object sender, EventArgs e)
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
                LoadFilters();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedOrder();
        }

        private void dgvOrders_DoubleClick(object sender, EventArgs e)
        {
            EditSelectedOrder();
        }

        private void EditSelectedOrder()
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                try
                {
                    var row = dgvOrders.SelectedRows[0];
                    int orderId = (int)row.Cells["Id"].Value;
                    var orders = DatabaseHelper.GetOrders(null);
                    var order = orders.FirstOrDefault(o => o.Id == orderId);
                    if (order != null)
                    {
                        var form = new OrderForm(order, currentUser);
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            LoadOrders();
                            LoadFilters();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при редактировании приказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите приказ для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этот приказ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var row = dgvOrders.SelectedRows[0];
                        int orderId = (int)row.Cells["Id"].Value;
                        DatabaseHelper.DeleteOrder(orderId);
                        LoadOrders();
                        MessageBox.Show("Приказ успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении приказа: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите приказ для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
