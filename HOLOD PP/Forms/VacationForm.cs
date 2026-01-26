using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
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
            this.dgvVacations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvVacations.Size = new System.Drawing.Size(1000, 500);
            this.dgvVacations.BackgroundColor = Color.White;
            this.dgvVacations.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            this.dgvVacations.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvVacations.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvVacations.EnableHeadersVisualStyles = false;
            this.dgvVacations.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvVacations.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            this.dgvVacations.DoubleClick += dgvVacations_DoubleClick;
            this.dgvVacations.TabIndex = 0;

            // btnAdd
            this.btnAdd.BackColor = Color.FromArgb(72, 187, 120);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.Location = new System.Drawing.Point(12, 560);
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
            this.btnEdit.Location = new System.Drawing.Point(142, 560);
            this.btnEdit.Size = new Size(120, 35);
            this.btnEdit.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            this.btnEdit.Text = "✎ Редактировать";
            this.btnEdit.Cursor = Cursors.Hand;
            this.btnEdit.Click += btnEdit_Click;

            // btnDelete
            var btnDelete = new Button();
            btnDelete.BackColor = Color.FromArgb(245, 101, 101);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new System.Drawing.Point(272, 560);
            btnDelete.Size = new Size(120, 35);
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDelete.Text = "✗ Удалить";
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Click += btnDelete_Click;

            // btnRefresh
            this.btnRefresh.BackColor = Color.FromArgb(160, 174, 192);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(900, 560);
            this.btnRefresh.Size = new Size(120, 35);
            this.btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            this.btnRefresh.Text = "↻ Обновить";
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.Click += btnRefresh_Click;

            // VacationForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(btnDelete);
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
            this.BackColor = Color.FromArgb(240, 244, 248);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
            
            this.Resize += VacationForm_Resize;
        }

        private void VacationForm_Resize(object sender, EventArgs e)
        {
            if (this.WindowState != FormWindowState.Minimized && this.dgvVacations != null)
            {
                int bottomMargin = 80;
                int topMargin = 50;
                this.dgvVacations.Height = this.ClientSize.Height - topMargin - bottomMargin;
                this.dgvVacations.Width = this.ClientSize.Width - 24;
                
                if (this.btnAdd != null)
                {
                    this.btnAdd.Top = this.ClientSize.Height - 50;
                    this.btnEdit.Top = this.ClientSize.Height - 50;
                    var btnDelete = this.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "✗ Удалить");
                    if (btnDelete != null) btnDelete.Top = this.ClientSize.Height - 50;
                    this.btnRefresh.Top = this.ClientSize.Height - 50;
                    this.btnRefresh.Left = this.ClientSize.Width - 140;
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvVacations.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этот отпуск?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var row = dgvVacations.SelectedRows[0];
                        int vacationId = (int)row.Cells["Id"].Value;
                        DatabaseHelper.DeleteVacation(vacationId);
                        LoadVacations();
                        MessageBox.Show("Отпуск успешно удален", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении отпуска: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите отпуск для удаления", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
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
