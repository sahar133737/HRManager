using System;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class WorkTimeRecordForm : Form
    {
        private WorkTimeRecord record;
        private int? employeeId;
        private DateTimePicker dtpDate;
        private ComboBox cmbAttendanceStatus;
        private ComboBox cmbEmployee;
        private TextBox txtHoursWorked;
        private TextBox txtOvertimeHours;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
        private Label lblEmployee;

        public WorkTimeRecordForm(WorkTimeRecord rec, int? empId = null)
        {
            record = rec ?? new WorkTimeRecord();
            employeeId = empId;
            if (employeeId.HasValue)
            {
                record.EmployeeId = employeeId.Value;
            }
            InitializeComponent();
            LoadRecordData();
            this.KeyPreview = true;
            this.KeyDown += WorkTimeRecordForm_KeyDown;
        }

        private void WorkTimeRecordForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Учет рабочего времени", HelpContent.GetHelpForForm("Учет рабочего времени"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dtpDate = new DateTimePicker();
            this.cmbAttendanceStatus = new ComboBox();
            this.cmbEmployee = new ComboBox();
            this.txtHoursWorked = new TextBox();
            this.txtOvertimeHours = new TextBox();
            this.txtNotes = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblEmployee = new Label();

            int yPos = 20;
            int labelWidth = 150;
            int textBoxWidth = 250;

            // Сотрудник (показываем только если не передан)
            if (!employeeId.HasValue)
            {
                lblEmployee.Text = "Сотрудник:";
                lblEmployee.Location = new System.Drawing.Point(20, yPos);
                lblEmployee.Size = new System.Drawing.Size(labelWidth, 20);
                this.Controls.Add(lblEmployee);
                
                cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
                var employees = DatabaseHelper.GetEmployees();
                foreach (var emp in employees)
                {
                    cmbEmployee.Items.Add($"{emp.FullName} (ID: {emp.Id})");
                }
                cmbEmployee.Location = new System.Drawing.Point(180, yPos);
                cmbEmployee.Size = new System.Drawing.Size(textBoxWidth, 21);
                this.Controls.Add(cmbEmployee);
                yPos += 30;
            }

            // Дата
            AddLabel("Дата:", 20, yPos, labelWidth);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new System.Drawing.Point(180, yPos);
            dtpDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(dtpDate);
            yPos += 30;

            // Статус явки
            AddLabel("Статус явки:", 20, yPos, labelWidth);
            cmbAttendanceStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAttendanceStatus.Items.AddRange(new string[] { "Явка", "Неявка", "Больничный", "Отпуск" });
            cmbAttendanceStatus.Location = new System.Drawing.Point(180, yPos);
            cmbAttendanceStatus.Size = new System.Drawing.Size(textBoxWidth, 21);
            this.Controls.Add(cmbAttendanceStatus);
            yPos += 30;

            // Отработано часов
            AddLabel("Отработано часов:", 20, yPos, labelWidth);
            txtHoursWorked.Location = new System.Drawing.Point(180, yPos);
            txtHoursWorked.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtHoursWorked.KeyPress += NumericOnly_KeyPress;
            this.Controls.Add(txtHoursWorked);
            yPos += 30;

            // Сверхурочные часы
            AddLabel("Сверхурочные часы:", 20, yPos, labelWidth);
            txtOvertimeHours.Location = new System.Drawing.Point(180, yPos);
            txtOvertimeHours.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtOvertimeHours.KeyPress += NumericOnly_KeyPress;
            this.Controls.Add(txtOvertimeHours);
            yPos += 30;

            // Примечания
            AddLabel("Примечания:", 20, yPos, labelWidth);
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Location = new System.Drawing.Point(180, yPos);
            txtNotes.Size = new System.Drawing.Size(textBoxWidth, 80);
            this.Controls.Add(txtNotes);
            yPos += 90;

            // Кнопки
            btnSave.Location = new System.Drawing.Point(180, yPos);
            btnSave.Size = new System.Drawing.Size(100, 30);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel.Location = new System.Drawing.Point(290, yPos);
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);

            this.ClientSize = new System.Drawing.Size(470, yPos + 60);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = record.Id > 0 ? "Редактирование записи" : (employeeId.HasValue ? "Добавление записи" : "Добавление записи (выберите сотрудника)");
        }

        private void AddLabel(string text, int x, int y, int width)
        {
            var label = new Label();
            label.Text = text;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(width, 20);
            this.Controls.Add(label);
        }

        private void LoadRecordData()
        {
            if (record.Id > 0)
            {
                // При редактировании показываем сотрудника, если он не был выбран
                if (!employeeId.HasValue && record.EmployeeId > 0)
                {
                    var employees = DatabaseHelper.GetEmployees();
                    var emp = employees.FirstOrDefault(e => e.Id == record.EmployeeId);
                    if (emp != null && cmbEmployee != null)
                    {
                        cmbEmployee.Text = $"{emp.FullName} (ID: {emp.Id})";
                    }
                }
                
                dtpDate.Value = record.Date;
                cmbAttendanceStatus.Text = record.AttendanceStatus ?? "Явка";
                txtHoursWorked.Text = record.HoursWorked?.ToString() ?? "";
                txtOvertimeHours.Text = record.OvertimeHours?.ToString() ?? "";
                txtNotes.Text = record.Notes ?? "";
            }
            else
            {
                dtpDate.Value = DateTime.Now;
                cmbAttendanceStatus.Text = "Явка";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Определяем ID сотрудника
            int finalEmployeeId = 0;
            
            if (employeeId.HasValue)
            {
                finalEmployeeId = employeeId.Value;
            }
            else if (cmbEmployee != null && cmbEmployee.SelectedItem != null)
            {
                var selected = cmbEmployee.SelectedItem.ToString();
                if (selected.Contains("ID:"))
                {
                    var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
                    if (!int.TryParse(idPart, out finalEmployeeId))
                    {
                        MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cmbEmployee.Focus();
                        return;
                    }
                }
                else
                {
                    MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbEmployee.Focus();
                    return;
                }
            }
            else if (record.EmployeeId > 0)
            {
                finalEmployeeId = record.EmployeeId;
            }
            else
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (cmbEmployee != null) cmbEmployee.Focus();
                return;
            }

            record.EmployeeId = finalEmployeeId;
            record.Date = dtpDate.Value;
            record.AttendanceStatus = cmbAttendanceStatus.Text;

            if (!string.IsNullOrWhiteSpace(txtHoursWorked.Text))
            {
                if (int.TryParse(txtHoursWorked.Text, out int hours))
                {
                    if (hours < 0 || hours > 24)
                    {
                        MessageBox.Show("Отработанные часы должны быть от 0 до 24", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtHoursWorked.Focus();
                        return;
                    }
                    record.HoursWorked = hours;
                }
                else
                {
                    MessageBox.Show("Введите корректное количество отработанных часов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoursWorked.Focus();
                    return;
                }
            }
            else
            {
                record.HoursWorked = null;
            }

            if (!string.IsNullOrWhiteSpace(txtOvertimeHours.Text))
            {
                if (int.TryParse(txtOvertimeHours.Text, out int overtime))
                {
                    if (overtime < 0)
                    {
                        MessageBox.Show("Сверхурочные часы не могут быть отрицательными", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtOvertimeHours.Focus();
                        return;
                    }
                    record.OvertimeHours = overtime;
                }
                else
                {
                    MessageBox.Show("Введите корректное количество сверхурочных часов", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOvertimeHours.Focus();
                    return;
                }
            }
            else
            {
                record.OvertimeHours = null;
            }

            record.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

            try
            {
                DatabaseHelper.UpsertWorkTimeRecord(record);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Валидация: только цифры
        private void NumericOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
