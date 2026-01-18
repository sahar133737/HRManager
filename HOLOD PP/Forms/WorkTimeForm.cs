using System;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class WorkTimeForm : Form
    {
        private User currentUser;
        private DataGridView dgvWorkTime;
        private Button btnAdd;
        private Button btnRefresh;
        private ComboBox cmbEmployee;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label lblEmployee;
        private Label lblStartDate;
        private Label lblEndDate;

        public WorkTimeForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadEmployees();
            LoadWorkTimeRecords();
            this.KeyPreview = true;
            this.KeyDown += WorkTimeForm_KeyDown;
        }

        private void WorkTimeForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Учет рабочего времени", HelpContent.GetHelpForForm("Учет рабочего времени"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dgvWorkTime = new DataGridView();
            this.btnAdd = new Button();
            this.btnRefresh = new Button();
            this.cmbEmployee = new ComboBox();
            this.dtpStartDate = new DateTimePicker();
            this.dtpEndDate = new DateTimePicker();
            this.lblEmployee = new Label();
            this.lblStartDate = new Label();
            this.lblEndDate = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkTime)).BeginInit();
            this.SuspendLayout();

            // Labels
            lblEmployee.Text = "Сотрудник:";
            lblEmployee.Location = new System.Drawing.Point(12, 15);
            lblEmployee.Size = new System.Drawing.Size(70, 13);

            lblStartDate.Text = "С:";
            lblStartDate.Location = new System.Drawing.Point(320, 15);
            lblStartDate.Size = new System.Drawing.Size(20, 13);

            lblEndDate.Text = "По:";
            lblEndDate.Location = new System.Drawing.Point(480, 15);
            lblEndDate.Size = new System.Drawing.Size(25, 13);

            // cmbEmployee
            this.cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEmployee.FormattingEnabled = true;
            this.cmbEmployee.Location = new System.Drawing.Point(90, 12);
            this.cmbEmployee.Size = new System.Drawing.Size(220, 21);
            this.cmbEmployee.SelectedIndexChanged += cmbEmployee_SelectedIndexChanged;

            // dtpStartDate
            this.dtpStartDate.Format = DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(350, 12);
            this.dtpStartDate.Size = new System.Drawing.Size(120, 20);
            this.dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            this.dtpStartDate.ValueChanged += DateChanged;

            // dtpEndDate
            this.dtpEndDate.Format = DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(510, 12);
            this.dtpEndDate.Size = new System.Drawing.Size(120, 20);
            this.dtpEndDate.Value = DateTime.Now;
            this.dtpEndDate.ValueChanged += DateChanged;

            // dgvWorkTime
            this.dgvWorkTime.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWorkTime.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkTime.Location = new System.Drawing.Point(12, 50);
            this.dgvWorkTime.Name = "dgvWorkTime";
            this.dgvWorkTime.ReadOnly = true;
            this.dgvWorkTime.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvWorkTime.Size = new System.Drawing.Size(1000, 500);
            this.dgvWorkTime.TabIndex = 0;

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(12, 560);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 30);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить запись";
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

            // WorkTimeForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.cmbEmployee);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.dgvWorkTime);
            this.Name = "WorkTimeForm";
            this.Text = "Учет рабочего времени";
            this.WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkTime)).EndInit();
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

        private void LoadWorkTimeRecords()
        {
            int? employeeId = null;
            if (cmbEmployee.SelectedIndex > 0)
            {
                var selected = cmbEmployee.SelectedItem.ToString();
                var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
                if (int.TryParse(idPart, out int id))
                    employeeId = id;
            }

            var records = DatabaseHelper.GetWorkTimeRecords(employeeId, dtpStartDate.Value, dtpEndDate.Value);

            dgvWorkTime.DataSource = records.Select(r => new
            {
                r.Id,
                Сотрудник = GetEmployeeName(r.EmployeeId),
                Дата = r.Date.ToShortDateString(),
                Статус = r.AttendanceStatus ?? "",
                Отработано_часов = r.HoursWorked?.ToString() ?? "",
                Сверхурочно = r.OvertimeHours?.ToString() ?? "",
                Примечания = r.Notes ?? ""
            }).ToList();
        }

        private string GetEmployeeName(int employeeId)
        {
            var emp = DatabaseHelper.GetEmployee(employeeId);
            return emp?.FullName ?? "";
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadWorkTimeRecords();
        }

        private void DateChanged(object sender, EventArgs e)
        {
            LoadWorkTimeRecords();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadWorkTimeRecords();
            LoadEmployees();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = cmbEmployee.SelectedItem.ToString();
            var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
            if (!int.TryParse(idPart, out int employeeId))
            {
                MessageBox.Show("Ошибка определения сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var form = new WorkTimeRecordForm(null, employeeId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadWorkTimeRecords();
            }
        }
    }
}
