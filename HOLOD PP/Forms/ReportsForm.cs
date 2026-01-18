using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using HOLOD_PP.Database;
using HOLOD_PP.Models;
using HOLOD_PP.Utils;
using HOLOD_PP.Forms;

namespace HOLOD_PP.Forms
{
    public partial class ReportsForm : Form
    {
        private User currentUser;
        private DataGridView dgvReport;
        private ComboBox cmbReportType;
        private Button btnGenerate;
        private Button btnExport;
        private Label lblReportType;
        private Panel panelFilters;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label lblStartDate;
        private Label lblEndDate;
        private DataTable currentReportData;

        public ReportsForm(User user)
        {
            currentUser = user;
            InitializeComponent();
            LoadReportTypes();
            this.KeyPreview = true;
            this.KeyDown += ReportsForm_KeyDown;
        }

        private void ReportsForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Отчеты", HelpContent.GetHelpForForm("Отчеты"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dgvReport = new DataGridView();
            this.cmbReportType = new ComboBox();
            this.btnGenerate = new Button();
            this.btnExport = new Button();
            this.lblReportType = new Label();
            this.panelFilters = new Panel();
            this.dtpStartDate = new DateTimePicker();
            this.dtpEndDate = new DateTimePicker();
            this.lblStartDate = new Label();
            this.lblEndDate = new Label();

            this.SuspendLayout();

            // Заголовок формы
            this.Text = "Отчеты и статистика";
            this.BackColor = Color.FromArgb(240, 244, 248);
            this.WindowState = FormWindowState.Maximized;

            // lblReportType
            this.lblReportType.AutoSize = true;
            this.lblReportType.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblReportType.Location = new Point(20, 20);
            this.lblReportType.Text = "Тип отчета:";
            this.lblReportType.ForeColor = Color.FromArgb(45, 55, 72);

            // cmbReportType
            this.cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbReportType.Font = new Font("Segoe UI", 10F);
            this.cmbReportType.Location = new Point(120, 18);
            this.cmbReportType.Size = new Size(300, 25);
            this.cmbReportType.SelectedIndexChanged += CmbReportType_SelectedIndexChanged;

            // lblStartDate
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Font = new Font("Segoe UI", 9F);
            this.lblStartDate.Location = new Point(450, 22);
            this.lblStartDate.Text = "С:";
            this.lblStartDate.ForeColor = Color.FromArgb(74, 85, 104);

            // dtpStartDate
            this.dtpStartDate.Font = new Font("Segoe UI", 9F);
            this.dtpStartDate.Format = DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new Point(480, 18);
            this.dtpStartDate.Size = new Size(130, 23);
            this.dtpStartDate.Value = DateTime.Now.AddMonths(-1);

            // lblEndDate
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Font = new Font("Segoe UI", 9F);
            this.lblEndDate.Location = new Point(630, 22);
            this.lblEndDate.Text = "По:";
            this.lblEndDate.ForeColor = Color.FromArgb(74, 85, 104);

            // dtpEndDate
            this.dtpEndDate.Font = new Font("Segoe UI", 9F);
            this.dtpEndDate.Format = DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new Point(660, 18);
            this.dtpEndDate.Size = new Size(130, 23);
            this.dtpEndDate.Value = DateTime.Now;

            // btnGenerate
            this.btnGenerate.BackColor = Color.FromArgb(66, 153, 225);
            this.btnGenerate.FlatStyle = FlatStyle.Flat;
            this.btnGenerate.FlatAppearance.BorderSize = 0;
            this.btnGenerate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGenerate.ForeColor = Color.White;
            this.btnGenerate.Location = new Point(820, 15);
            this.btnGenerate.Size = new Size(150, 30);
            this.btnGenerate.Text = "Сформировать";
            this.btnGenerate.Cursor = Cursors.Hand;
            this.btnGenerate.Click += BtnGenerate_Click;

            // btnExport
            this.btnExport.BackColor = Color.FromArgb(72, 187, 120);
            this.btnExport.FlatStyle = FlatStyle.Flat;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnExport.ForeColor = Color.White;
            this.btnExport.Location = new Point(990, 15);
            this.btnExport.Size = new Size(150, 30);
            this.btnExport.Text = "Экспорт в PDF";
            this.btnExport.Cursor = Cursors.Hand;
            this.btnExport.Click += BtnExport_Click;

            // dgvReport
            this.dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReport.BackgroundColor = Color.White;
            this.dgvReport.BorderStyle = BorderStyle.None;
            this.dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 55, 72);
            this.dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvReport.EnableHeadersVisualStyles = false;
            this.dgvReport.GridColor = Color.FromArgb(226, 232, 240);
            this.dgvReport.Location = new Point(20, 60);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RowHeadersVisible = false;
            this.dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvReport.Size = new Size(1120, 600);
            this.dgvReport.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);

            // Controls
            this.Controls.Add(this.lblReportType);
            this.Controls.Add(this.cmbReportType);
            this.Controls.Add(this.lblStartDate);
            this.Controls.Add(this.dtpStartDate);
            this.Controls.Add(this.lblEndDate);
            this.Controls.Add(this.dtpEndDate);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvReport);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void LoadReportTypes()
        {
            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new string[] {
                "Список всех сотрудников",
                "Сотрудники по подразделениям",
                "Статистика по кадровым приказам",
                "Учет рабочего времени",
                "График отпусков",
                "Сотрудники с высокой зарплатой",
                "Недавно принятые сотрудники"
            });
            cmbReportType.SelectedIndex = 0;
        }

        private void CmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Логика изменения фильтров в зависимости от типа отчета
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbReportType.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите тип отчета", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string reportType = cmbReportType.SelectedItem.ToString();
                GenerateReport(reportType);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateReport(string reportType)
        {
            DataTable dataTable = new DataTable();

            switch (reportType)
            {
                case "Список всех сотрудников":
                    var employees = DatabaseHelper.GetEmployees();
                    dataTable.Columns.Add("ID", typeof(int));
                    dataTable.Columns.Add("ФИО", typeof(string));
                    dataTable.Columns.Add("Должность", typeof(string));
                    dataTable.Columns.Add("Подразделение", typeof(string));
                    dataTable.Columns.Add("Оклад", typeof(decimal));
                    dataTable.Columns.Add("Дата приема", typeof(string));
                    dataTable.Columns.Add("Статус", typeof(string));
                    foreach (var emp in employees)
                    {
                        dataTable.Rows.Add(emp.Id, emp.FullName, emp.Position, emp.Department, 
                            emp.Salary, emp.HireDate?.ToShortDateString() ?? "", emp.Status);
                    }
                    break;

                case "Статистика по кадровым приказам":
                    var orders = DatabaseHelper.GetOrders();
                    dataTable.Columns.Add("Тип приказа", typeof(string));
                    dataTable.Columns.Add("Количество", typeof(int));
                    var orderStats = orders.GroupBy(o => o.OrderType)
                        .Select(g => new { Type = g.Key, Count = g.Count() });
                    foreach (var stat in orderStats)
                    {
                        dataTable.Rows.Add(stat.Type, stat.Count);
                    }
                    break;

                case "График отпусков":
                    var vacations = DatabaseHelper.GetVacations();
                    dataTable.Columns.Add("Сотрудник", typeof(string));
                    dataTable.Columns.Add("Дата начала", typeof(string));
                    dataTable.Columns.Add("Дата окончания", typeof(string));
                    dataTable.Columns.Add("Дней", typeof(int));
                    dataTable.Columns.Add("Тип", typeof(string));
                    dataTable.Columns.Add("Статус", typeof(string));
                    foreach (var vac in vacations.OrderBy(v => v.StartDate))
                    {
                        var emp = DatabaseHelper.GetEmployee(vac.EmployeeId);
                        dataTable.Rows.Add(emp?.FullName ?? "", vac.StartDate.ToShortDateString(), 
                            vac.EndDate.ToShortDateString(), vac.DaysCount, vac.VacationType, vac.Status);
                    }
                    break;

                case "Сотрудники с высокой зарплатой":
                    var highSalaryEmployees = DatabaseHelper.GetEmployees()
                        .Where(e => e.Salary > 80000).OrderByDescending(e => e.Salary);
                    dataTable.Columns.Add("ФИО", typeof(string));
                    dataTable.Columns.Add("Должность", typeof(string));
                    dataTable.Columns.Add("Подразделение", typeof(string));
                    dataTable.Columns.Add("Оклад", typeof(decimal));
                    foreach (var emp in highSalaryEmployees)
                    {
                        dataTable.Rows.Add(emp.FullName, emp.Position, emp.Department, emp.Salary);
                    }
                    break;
            }

            currentReportData = dataTable;
            dgvReport.DataSource = dataTable;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.DataSource == null || currentReportData == null)
            {
                MessageBox.Show("Сначала сформируйте отчет", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var reportType = cmbReportType.SelectedItem?.ToString() ?? "Отчет";
                var fileName = $"{reportType.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                
                PdfExporter.ExportReportToPdf(currentReportData, reportType, fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в PDF: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
