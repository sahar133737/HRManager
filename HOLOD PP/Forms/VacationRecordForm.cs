using System;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class VacationRecordForm : Form
    {
        private Vacation vacation;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private TextBox txtDaysCount;
        private ComboBox cmbVacationType;
        private ComboBox cmbStatus;
        private ComboBox cmbEmployee;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
        private Label lblDaysCount;

        public VacationRecordForm(Vacation vac)
        {
            vacation = vac ?? new Vacation();
            InitializeComponent();
            LoadVacationData();
            dtpStartDate.ValueChanged += DateChanged;
            dtpEndDate.ValueChanged += DateChanged;
            this.KeyPreview = true;
            this.KeyDown += VacationRecordForm_KeyDown;
        }

        private void VacationRecordForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Отпуска", HelpContent.GetHelpForForm("Отпуска"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.dtpStartDate = new DateTimePicker();
            this.dtpEndDate = new DateTimePicker();
            this.txtDaysCount = new TextBox();
            this.cmbVacationType = new ComboBox();
            this.cmbStatus = new ComboBox();
            this.cmbEmployee = new ComboBox();
            this.txtNotes = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.lblDaysCount = new Label();

            int yPos = 20;
            int labelWidth = 150;
            int textBoxWidth = 250;

            // Сотрудник
            AddLabel("Сотрудник:", 20, yPos, labelWidth);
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

            // Дата начала
            AddLabel("Дата начала:", 20, yPos, labelWidth);
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new System.Drawing.Point(180, yPos);
            dtpStartDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(dtpStartDate);
            yPos += 30;

            // Дата окончания
            AddLabel("Дата окончания:", 20, yPos, labelWidth);
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new System.Drawing.Point(180, yPos);
            dtpEndDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(dtpEndDate);
            yPos += 30;

            // Количество дней
            lblDaysCount.Text = "Количество дней:";
            lblDaysCount.Location = new System.Drawing.Point(20, yPos);
            lblDaysCount.Size = new System.Drawing.Size(labelWidth, 20);
            this.Controls.Add(lblDaysCount);
            txtDaysCount.Location = new System.Drawing.Point(180, yPos);
            txtDaysCount.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtDaysCount.ReadOnly = true;
            this.Controls.Add(txtDaysCount);
            yPos += 30;

            // Тип отпуска
            AddLabel("Тип отпуска:", 20, yPos, labelWidth);
            cmbVacationType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVacationType.Items.AddRange(new string[] { "Основной", "Дополнительный" });
            cmbVacationType.Location = new System.Drawing.Point(180, yPos);
            cmbVacationType.Size = new System.Drawing.Size(textBoxWidth, 21);
            this.Controls.Add(cmbVacationType);
            yPos += 30;

            // Статус
            AddLabel("Статус:", 20, yPos, labelWidth);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new string[] { "Запланирован", "Утвержден", "Использован" });
            cmbStatus.Location = new System.Drawing.Point(180, yPos);
            cmbStatus.Size = new System.Drawing.Size(textBoxWidth, 21);
            this.Controls.Add(cmbStatus);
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
            this.Text = vacation.Id > 0 ? "Редактирование отпуска" : "Добавление отпуска";
        }

        private void AddLabel(string text, int x, int y, int width)
        {
            var label = new Label();
            label.Text = text;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(width, 20);
            this.Controls.Add(label);
        }

        private void LoadVacationData()
        {
            if (vacation.Id > 0)
            {
                var employees = DatabaseHelper.GetEmployees();
                var emp = employees.FirstOrDefault(e => e.Id == vacation.EmployeeId);
                if (emp != null)
                    cmbEmployee.Text = $"{emp.FullName} (ID: {emp.Id})";

                dtpStartDate.Value = vacation.StartDate;
                dtpEndDate.Value = vacation.EndDate;
                txtDaysCount.Text = vacation.DaysCount.ToString();
                cmbVacationType.Text = vacation.VacationType ?? "Основной";
                cmbStatus.Text = vacation.Status ?? "Запланирован";
                txtNotes.Text = vacation.Notes ?? "";
            }
            else
            {
                dtpStartDate.Value = DateTime.Now;
                dtpEndDate.Value = DateTime.Now.AddDays(14);
                CalculateDays();
                cmbVacationType.Text = "Основной";
                cmbStatus.Text = "Запланирован";
            }
        }

        private void DateChanged(object sender, EventArgs e)
        {
            CalculateDays();
        }

        private void CalculateDays()
        {
            if (dtpEndDate.Value >= dtpStartDate.Value)
            {
                var days = (dtpEndDate.Value - dtpStartDate.Value).Days + 1;
                txtDaysCount.Text = days.ToString();
            }
            else
            {
                txtDaysCount.Text = "0";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpEndDate.Value < dtpStartDate.Value)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selected = cmbEmployee.SelectedItem.ToString();
            var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
            if (!int.TryParse(idPart, out int employeeId))
            {
                MessageBox.Show("Ошибка определения сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            vacation.EmployeeId = employeeId;
            vacation.StartDate = dtpStartDate.Value;
            vacation.EndDate = dtpEndDate.Value;
            vacation.DaysCount = int.Parse(txtDaysCount.Text);
            vacation.VacationType = cmbVacationType.Text;
            vacation.Status = cmbStatus.Text;
            vacation.Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim();

            try
            {
                if (vacation.Id > 0)
                {
                    DatabaseHelper.UpdateVacation(vacation);
                }
                else
                {
                    DatabaseHelper.AddVacation(vacation);
                }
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
