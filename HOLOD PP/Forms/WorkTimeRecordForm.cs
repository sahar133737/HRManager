using System;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class WorkTimeRecordForm : Form
    {
        private WorkTimeRecord record;
        private int employeeId;
        private DateTimePicker dtpDate;
        private ComboBox cmbAttendanceStatus;
        private TextBox txtHoursWorked;
        private TextBox txtOvertimeHours;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;

        public WorkTimeRecordForm(WorkTimeRecord rec, int empId)
        {
            record = rec ?? new WorkTimeRecord { EmployeeId = empId };
            employeeId = empId;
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
            this.txtHoursWorked = new TextBox();
            this.txtOvertimeHours = new TextBox();
            this.txtNotes = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            int yPos = 20;
            int labelWidth = 150;
            int textBoxWidth = 250;

            // Дата
            AddLabel("Дата:", 20, yPos, labelWidth);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new System.Drawing.Point(180, yPos);
            dtpDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Статус явки
            AddLabel("Статус явки:", 20, yPos, labelWidth);
            cmbAttendanceStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAttendanceStatus.Items.AddRange(new string[] { "Явка", "Неявка", "Больничный", "Отпуск" });
            cmbAttendanceStatus.Location = new System.Drawing.Point(180, yPos);
            cmbAttendanceStatus.Size = new System.Drawing.Size(textBoxWidth, 21);
            yPos += 30;

            // Отработано часов
            AddLabel("Отработано часов:", 20, yPos, labelWidth);
            txtHoursWorked.Location = new System.Drawing.Point(180, yPos);
            txtHoursWorked.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Сверхурочные часы
            AddLabel("Сверхурочные часы:", 20, yPos, labelWidth);
            txtOvertimeHours.Location = new System.Drawing.Point(180, yPos);
            txtOvertimeHours.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Примечания
            AddLabel("Примечания:", 20, yPos, labelWidth);
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Location = new System.Drawing.Point(180, yPos);
            txtNotes.Size = new System.Drawing.Size(textBoxWidth, 80);
            yPos += 90;

            // Кнопки
            btnSave.Location = new System.Drawing.Point(180, yPos);
            btnSave.Size = new System.Drawing.Size(100, 30);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;

            btnCancel.Location = new System.Drawing.Point(290, yPos);
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;

            this.ClientSize = new System.Drawing.Size(470, yPos + 60);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Учет рабочего времени";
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
            record.EmployeeId = employeeId;
            record.Date = dtpDate.Value;
            record.AttendanceStatus = cmbAttendanceStatus.Text;

            if (int.TryParse(txtHoursWorked.Text, out int hours))
                record.HoursWorked = hours;
            else
                record.HoursWorked = null;

            if (int.TryParse(txtOvertimeHours.Text, out int overtime))
                record.OvertimeHours = overtime;
            else
                record.OvertimeHours = null;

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
    }
}
