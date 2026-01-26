using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;
using HOLOD_PP.Forms;

namespace HOLOD_PP.Forms
{
    public partial class EmployeeListForm : Form
    {
        private User currentUser;
        private DataGridView dgvEmployees;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnSearch;
        private ComboBox cmbDepartmentFilter;
        private TextBox txtSearch;
        private Label lblFilter;
        private Label lblSearch;
        private Label lblTitle;

        public EmployeeListForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadEmployees();
            LoadDepartments();
            this.KeyPreview = true;
            this.KeyDown += EmployeeListForm_KeyDown;
        }

        private void EmployeeListForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Список сотрудников", HelpContent.GetHelpForForm("Список сотрудников"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dgvEmployees = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnRefresh = new Button();
            this.btnSearch = new Button();
            this.cmbDepartmentFilter = new ComboBox();
            this.txtSearch = new TextBox();
            this.lblFilter = new Label();
            this.lblSearch = new Label();
            this.lblTitle = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.SuspendLayout();

            this.BackColor = Color.FromArgb(240, 244, 248);
            this.WindowState = FormWindowState.Maximized;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(45, 55, 72);
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Text = "Управление сотрудниками";

            // lblFilter
            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new Font("Segoe UI", 10F);
            this.lblFilter.Location = new Point(20, 70);
            this.lblFilter.Text = "Подразделение:";
            this.lblFilter.ForeColor = Color.FromArgb(74, 85, 104);

            // cmbDepartmentFilter
            this.cmbDepartmentFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDepartmentFilter.Font = new Font("Segoe UI", 10F);
            this.cmbDepartmentFilter.FormattingEnabled = true;
            this.cmbDepartmentFilter.Location = new Point(140, 68);
            this.cmbDepartmentFilter.Size = new Size(250, 25);
            this.cmbDepartmentFilter.SelectedIndexChanged += cmbDepartmentFilter_SelectedIndexChanged;

            // lblSearch
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new Font("Segoe UI", 10F);
            this.lblSearch.Location = new Point(420, 70);
            this.lblSearch.Text = "Поиск:";
            this.lblSearch.ForeColor = Color.FromArgb(74, 85, 104);

            // txtSearch
            this.txtSearch.Font = new Font("Segoe UI", 10F);
            this.txtSearch.Location = new Point(480, 68);
            this.txtSearch.Size = new Size(300, 25);
            this.txtSearch.TextChanged += TxtSearch_TextChanged;
            // PlaceholderText не поддерживается в .NET Framework 4.8, используем GotFocus/LostFocus

            // btnSearch
            this.btnSearch.BackColor = Color.FromArgb(66, 153, 225);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(790, 65);
            this.btnSearch.Size = new Size(100, 30);
            this.btnSearch.Text = "Найти";
            this.btnSearch.Cursor = Cursors.Hand;
            this.btnSearch.Click += BtnSearch_Click;

            // dgvEmployees
            this.dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.BackgroundColor = Color.White;
            this.dgvEmployees.BorderStyle = BorderStyle.None;
            this.dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            this.dgvEmployees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvEmployees.EnableHeadersVisualStyles = false;
            this.dgvEmployees.GridColor = Color.FromArgb(226, 232, 240);
            this.dgvEmployees.Location = new Point(20, 110);
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.ReadOnly = true;
            this.dgvEmployees.RowHeadersVisible = false;
            this.dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvEmployees.Size = new Size(1120, 550);
            this.dgvEmployees.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvEmployees.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            this.dgvEmployees.DoubleClick += new EventHandler(dgvEmployees_DoubleClick);

            // btnAdd
            this.btnAdd.BackColor = Color.FromArgb(72, 187, 120);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.Location = new Point(20, 670);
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
            this.btnEdit.Location = new Point(150, 670);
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
            this.btnDelete.Location = new Point(280, 670);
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
            this.btnRefresh.Location = new Point(1020, 670);
            this.btnRefresh.Size = new Size(120, 35);
            this.btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnRefresh.Text = "↻ Обновить";
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.Click += btnRefresh_Click;

            // EmployeeListForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1160, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.cmbDepartmentFilter);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.dgvEmployees);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnRefresh);
            this.Name = "EmployeeListForm";
            this.Text = "Список сотрудников";
            this.WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            
            // Обработчик изменения размера для правильного масштабирования
            this.Resize += EmployeeListForm_Resize;
        }

        private void LoadDepartments()
        {
            cmbDepartmentFilter.Items.Clear();
            cmbDepartmentFilter.Items.Add("Все подразделения");
            var departments = DatabaseHelper.GetDepartments();
            foreach (var dept in departments)
            {
                cmbDepartmentFilter.Items.Add(dept);
            }
            if (cmbDepartmentFilter.Items.Count > 0)
                cmbDepartmentFilter.SelectedIndex = 0;
        }

        private void LoadEmployees()
        {
            string departmentFilter = null;
            if (cmbDepartmentFilter.SelectedIndex > 0)
            {
                departmentFilter = cmbDepartmentFilter.SelectedItem.ToString();
            }

            int? managerId = null;
            if (currentUser.Role == "Руководитель")
            {
                managerId = currentUser.DepartmentId;
            }

            var employees = DatabaseHelper.GetEmployees(departmentFilter, managerId);
            
            // Применение поиска
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                var searchText = txtSearch.Text.ToLower();
                employees = employees.Where(e =>
                    e.FullName.ToLower().Contains(searchText) ||
                    (e.Position != null && e.Position.ToLower().Contains(searchText)) ||
                    (e.Department != null && e.Department.ToLower().Contains(searchText))
                ).ToList();
            }

            dgvEmployees.DataSource = employees.Select(e => new
            {
                e.Id,
                ФИО = e.FullName,
                Должность = e.Position ?? "",
                Подразделение = e.Department ?? "",
                Оклад = e.Salary.ToString("N2"),
                Статус = e.Status ?? "Работает"
            }).ToList();
        }

        private void cmbDepartmentFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadDepartments();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new EmployeeForm(null, currentUser);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedEmployee();
        }

        private void dgvEmployees_DoubleClick(object sender, EventArgs e)
        {
            EditSelectedEmployee();
        }

        private void EditSelectedEmployee()
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                var row = dgvEmployees.SelectedRows[0];
                int employeeId = (int)row.Cells["Id"].Value;
                var employee = DatabaseHelper.GetEmployee(employeeId);
                if (employee != null)
                {
                    var form = new EmployeeForm(employee, currentUser);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadEmployees();
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этого сотрудника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var row = dgvEmployees.SelectedRows[0];
                        int employeeId = (int)row.Cells["Id"].Value;
                        DatabaseHelper.DeleteEmployee(employeeId);
                        LoadEmployees();
                        MessageBox.Show("Сотрудник успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении сотрудника: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EmployeeListForm_Resize(object sender, EventArgs e)
        {
            if (this.WindowState != FormWindowState.Minimized)
            {
                // Обновляем размер DataGridView при изменении размера формы
                int bottomMargin = 80;
                int topMargin = 110;
                if (this.dgvEmployees != null)
                {
                    this.dgvEmployees.Height = this.ClientSize.Height - topMargin - bottomMargin;
                    this.dgvEmployees.Width = this.ClientSize.Width - 40;
                    
                    // Обновляем позицию кнопок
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
        }
    }
}
