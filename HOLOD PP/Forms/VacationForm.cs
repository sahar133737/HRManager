using System;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class VacationForm : Form
    {
        private User currentUser;
        private DataGridView dgvVacations;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnRefresh;
        private ComboBox cmbEmployee;
        private ComboBox cmbStatus;
        private Label lblEmployee;
        private Label lblStatus;

        public VacationForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadEmployees();
            LoadVacations();
            this.KeyPreview = true;
            this.KeyDown += VacationForm_KeyDown;
        }

        private void VacationForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Отпуска", HelpContent.GetHelpForForm("Отпуска"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dgvVacations = new DataGridView();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnRefresh = new Button();
            this.cmbEmployee = new ComboBox();
            this.cmbStatus = new ComboBox();
            this.lblEmployee = new Label();
            this.lblStatus = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvVacations)).BeginInit();
            this.SuspendLayout();

            // Labels
            lblEmployee.Text = "Сотрудник:";
            lblEmployee.Location = new System.Drawing.Point(12, 15);
            lblEmployee.Size = new System.Drawing.Size(70, 13);

            lblStatus.Text = "Статус:";
            lblStatus.Location = new System.Drawing.Point(320, 15);
            lblStatus.Size = new System.Drawing.Size(45, 13);

            // cmbEmployee
            this.cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(90, 12);
            this.cmbEmployee.Size = new System.Drawing.Size(220, 21);
            this.cmbEmployee.SelectedIndexChanged += cmbEmployee_SelectedIndexChanged;

            // cmbStatus
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.Add("Все статусы");
            this.cmbStatus.Items.AddRange(new string[] { "Запланирован", "Утвержден", "Использован" });
            this.cmbStatus.Location = new System.Drawing.Point(375, 12);
            this.cmbStatus.Size = new System.Drawing.Size(150, 21);
            this.cmbStatus.SelectedIndex = 0;
            this.cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;

            // dgvVacations
            this.dgvVacations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVacations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVacations.Location = new System.Drawing.Point(12, 50);
            this.dgvVacations.Name = "dgvVacations";
            this.dgvVacations.ReadOnly = true;
            this.dgvVacations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvVacations.Size = new System.Drawing.Size(1000, 500);
            this.dgvVacations.TabIndex = 0;
            this.dgvVacations.DoubleClick += dgvVacations_DoubleClick;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(12, 560);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 30);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить отпуск";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += btnAdd_Click;

            // btnEdit
            this.btnEdit.Location = new System.Drawing.Point(142, 560);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(120, 30);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "Редактировать";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += btnEdit_Click;

            // btnRefresh
            this.btnRefresh.Location = new System.Drawing.Point(892, 560);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 30);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += btnRefresh_Click;

            // VacationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.dgvVacations);
            this.Name = "VacationForm";
            this.Text = "График отпусков";
            this.WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadEmployees()
        {
            cmbEmployee.Items.Clear();
            cmbEmployee.Items.Add("Все сотрудники");
            var employees = DatabaseHelper.GetEmployees();
            foreach (var emp in employees)
            {
                cmbEmployee.Items.Add($"{emp.FullName} (ID: {emp.Id})");
            }
            cmbEmployee.SelectedIndex = 0;
        }

        private void LoadVacations()
        {
            int? employeeId = null;
            if (cmbEmployee.SelectedIndex > 0)
            {
                var selected = cmbEmployee.SelectedItem.ToString();
                var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
                if (int.TryParse(idPart, out int id))
                    employeeId = id;
            }

            string status = null;
            if (cmbStatus.SelectedIndex > 0)
            {
                status = cmbStatus.SelectedItem.ToString();
            }

            var vacations = DatabaseHelper.GetVacations(employeeId, status);

            dgvVacations.DataSource = vacations.Select(v => new
            {
                v.Id,
                Сотрудник = GetEmployeeName(v.EmployeeId),
                Дата_начала = v.StartDate.ToShortDateString(),
                Дата_окончания = v.EndDate.ToShortDateString(),
                Количество_дней = v.DaysCount,
                Тип = v.VacationType ?? "",
                Статус = v.Status ?? "Запланирован"
            }).ToList();
        }

        private string GetEmployeeName(int employeeId)
        {
            var emp = DatabaseHelper.GetEmployee(employeeId);
            return emp?.FullName ?? "";
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadVacations();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadVacations();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadVacations();
            LoadEmployees();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new VacationRecordForm(null);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadVacations();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedVacation();
        }

        private void dgvVacations_DoubleClick(object sender, EventArgs e)
        {
            EditSelectedVacation();
        }

        private void EditSelectedVacation()
        {
            if (dgvVacations.SelectedRows.Count > 0)
            {
                var row = dgvVacations.SelectedRows[0];
                int vacationId = (int)row.Cells["Id"].Value;
                var vacations = DatabaseHelper.GetVacations(null, null);
                var vacation = vacations.FirstOrDefault(v => v.Id == vacationId);
                if (vacation != null)
                {
                    var form = new VacationRecordForm(vacation);
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadVacations();
                    }
                }
            }
        }
    }
}
