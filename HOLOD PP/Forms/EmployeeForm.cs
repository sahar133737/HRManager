using System;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class EmployeeForm : Form
    {
        private Employee employee;
        private User currentUser;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtPosition;
        private TextBox txtDepartment;
        private TextBox txtSalary;
        private TextBox txtPassportSeries;
        private TextBox txtPassportNumber;
        private DateTimePicker dtpPassportIssueDate;
        private TextBox txtPassportIssuedBy;
        private TextBox txtINN;
        private TextBox txtSNILS;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private TextBox txtAddress;
        private TextBox txtEducation;
        private TextBox txtMaritalStatus;
        private DateTimePicker dtpBirthDate;
        private DateTimePicker dtpHireDate;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;

        public EmployeeForm(Employee emp, User user)
        {
            employee = emp ?? new Employee();
            currentUser = user;
            InitializeComponent();
            LoadEmployeeData();
            this.KeyPreview = true;
            this.KeyDown += EmployeeForm_KeyDown;
        }

        private void EmployeeForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Список сотрудников", HelpContent.GetHelpForForm("Список сотрудников"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.txtLastName = new TextBox();
            this.txtFirstName = new TextBox();
            this.txtMiddleName = new TextBox();
            this.txtPosition = new TextBox();
            this.txtDepartment = new TextBox();
            this.txtSalary = new TextBox();
            this.txtPassportSeries = new TextBox();
            this.txtPassportNumber = new TextBox();
            this.dtpPassportIssueDate = new DateTimePicker();
            this.txtPassportIssuedBy = new TextBox();
            this.txtINN = new TextBox();
            this.txtSNILS = new TextBox();
            this.txtPhone = new TextBox();
            this.txtEmail = new TextBox();
            this.txtAddress = new TextBox();
            this.txtEducation = new TextBox();
            this.txtMaritalStatus = new TextBox();
            this.dtpBirthDate = new DateTimePicker();
            this.dtpHireDate = new DateTimePicker();
            this.cmbStatus = new ComboBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            int yPos = 20;
            int labelWidth = 180;
            int textBoxWidth = 250;

            // ФИО
            AddLabel("Фамилия:", 20, yPos, labelWidth);
            txtLastName.Location = new System.Drawing.Point(210, yPos);
            txtLastName.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Имя:", 20, yPos, labelWidth);
            txtFirstName.Location = new System.Drawing.Point(210, yPos);
            txtFirstName.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Отчество:", 20, yPos, labelWidth);
            txtMiddleName.Location = new System.Drawing.Point(210, yPos);
            txtMiddleName.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Основная информация
            AddLabel("Должность:", 20, yPos, labelWidth);
            txtPosition.Location = new System.Drawing.Point(210, yPos);
            txtPosition.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Подразделение:", 20, yPos, labelWidth);
            txtDepartment.Location = new System.Drawing.Point(210, yPos);
            txtDepartment.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Оклад:", 20, yPos, labelWidth);
            txtSalary.Location = new System.Drawing.Point(210, yPos);
            txtSalary.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Паспортные данные
            AddLabel("Серия паспорта:", 20, yPos, labelWidth);
            txtPassportSeries.Location = new System.Drawing.Point(210, yPos);
            txtPassportSeries.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Номер паспорта:", 20, yPos, labelWidth);
            txtPassportNumber.Location = new System.Drawing.Point(210, yPos);
            txtPassportNumber.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Дата выдачи:", 20, yPos, labelWidth);
            dtpPassportIssueDate.Location = new System.Drawing.Point(210, yPos);
            dtpPassportIssueDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpPassportIssueDate.Format = DateTimePickerFormat.Short;
            yPos += 30;

            AddLabel("Кем выдан:", 20, yPos, labelWidth);
            txtPassportIssuedBy.Location = new System.Drawing.Point(210, yPos);
            txtPassportIssuedBy.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // ИНН, СНИЛС
            AddLabel("ИНН:", 20, yPos, labelWidth);
            txtINN.Location = new System.Drawing.Point(210, yPos);
            txtINN.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("СНИЛС:", 20, yPos, labelWidth);
            txtSNILS.Location = new System.Drawing.Point(210, yPos);
            txtSNILS.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Контакты
            AddLabel("Телефон:", 20, yPos, labelWidth);
            txtPhone.Location = new System.Drawing.Point(210, yPos);
            txtPhone.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Email:", 20, yPos, labelWidth);
            txtEmail.Location = new System.Drawing.Point(210, yPos);
            txtEmail.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Адрес:", 20, yPos, labelWidth);
            txtAddress.Location = new System.Drawing.Point(210, yPos);
            txtAddress.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            // Дополнительная информация
            AddLabel("Образование:", 20, yPos, labelWidth);
            txtEducation.Location = new System.Drawing.Point(210, yPos);
            txtEducation.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Семейное положение:", 20, yPos, labelWidth);
            txtMaritalStatus.Location = new System.Drawing.Point(210, yPos);
            txtMaritalStatus.Size = new System.Drawing.Size(textBoxWidth, 20);
            yPos += 30;

            AddLabel("Дата рождения:", 20, yPos, labelWidth);
            dtpBirthDate.Location = new System.Drawing.Point(210, yPos);
            dtpBirthDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            yPos += 30;

            AddLabel("Дата приема:", 20, yPos, labelWidth);
            dtpHireDate.Location = new System.Drawing.Point(210, yPos);
            dtpHireDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            yPos += 30;

            AddLabel("Статус:", 20, yPos, labelWidth);
            cmbStatus.Location = new System.Drawing.Point(210, yPos);
            cmbStatus.Size = new System.Drawing.Size(textBoxWidth, 21);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new string[] { "Работает", "Уволен", "В отпуске", "Больничный" });
            yPos += 40;

            // Кнопки
            btnSave.Location = new System.Drawing.Point(210, yPos);
            btnSave.Size = new System.Drawing.Size(100, 30);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;

            btnCancel.Location = new System.Drawing.Point(320, yPos);
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;

            this.ClientSize = new System.Drawing.Size(500, yPos + 60);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = employee.Id > 0 ? "Редактирование сотрудника" : "Добавление сотрудника";
        }

        private void AddLabel(string text, int x, int y, int width)
        {
            var label = new Label();
            label.Text = text;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(width, 20);
            this.Controls.Add(label);
        }

        private void LoadEmployeeData()
        {
            if (employee.Id > 0)
            {
                txtLastName.Text = employee.LastName ?? "";
                txtFirstName.Text = employee.FirstName ?? "";
                txtMiddleName.Text = employee.MiddleName ?? "";
                txtPosition.Text = employee.Position ?? "";
                txtDepartment.Text = employee.Department ?? "";
                txtSalary.Text = employee.Salary.ToString();
                txtPassportSeries.Text = employee.PassportSeries ?? "";
                txtPassportNumber.Text = employee.PassportNumber ?? "";
                dtpPassportIssueDate.Value = employee.PassportIssueDate ?? DateTime.Now;
                dtpPassportIssueDate.Checked = employee.PassportIssueDate.HasValue;
                txtPassportIssuedBy.Text = employee.PassportIssuedBy ?? "";
                txtINN.Text = employee.INN ?? "";
                txtSNILS.Text = employee.SNILS ?? "";
                txtPhone.Text = employee.Phone ?? "";
                txtEmail.Text = employee.Email ?? "";
                txtAddress.Text = employee.Address ?? "";
                txtEducation.Text = employee.Education ?? "";
                txtMaritalStatus.Text = employee.MaritalStatus ?? "";
                dtpBirthDate.Value = employee.BirthDate ?? DateTime.Now;
                dtpBirthDate.Checked = employee.BirthDate.HasValue;
                dtpHireDate.Value = employee.HireDate ?? DateTime.Now;
                dtpHireDate.Checked = employee.HireDate.HasValue;
                cmbStatus.Text = employee.Status ?? "Работает";
            }
            else
            {
                dtpPassportIssueDate.Checked = false;
                dtpBirthDate.Checked = false;
                dtpHireDate.Checked = false;
                cmbStatus.Text = "Работает";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Заполните обязательные поля: Фамилия и Имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            employee.LastName = txtLastName.Text.Trim();
            employee.FirstName = txtFirstName.Text.Trim();
            employee.MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? null : txtMiddleName.Text.Trim();
            employee.Position = string.IsNullOrWhiteSpace(txtPosition.Text) ? null : txtPosition.Text.Trim();
            employee.Department = string.IsNullOrWhiteSpace(txtDepartment.Text) ? null : txtDepartment.Text.Trim();
            
            if (decimal.TryParse(txtSalary.Text, out decimal salary))
                employee.Salary = salary;

            employee.PassportSeries = string.IsNullOrWhiteSpace(txtPassportSeries.Text) ? null : txtPassportSeries.Text.Trim();
            employee.PassportNumber = string.IsNullOrWhiteSpace(txtPassportNumber.Text) ? null : txtPassportNumber.Text.Trim();
            employee.PassportIssueDate = dtpPassportIssueDate.Checked ? (DateTime?)dtpPassportIssueDate.Value : null;
            employee.PassportIssuedBy = string.IsNullOrWhiteSpace(txtPassportIssuedBy.Text) ? null : txtPassportIssuedBy.Text.Trim();
            employee.INN = string.IsNullOrWhiteSpace(txtINN.Text) ? null : txtINN.Text.Trim();
            employee.SNILS = string.IsNullOrWhiteSpace(txtSNILS.Text) ? null : txtSNILS.Text.Trim();
            employee.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            employee.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            employee.Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim();
            employee.Education = string.IsNullOrWhiteSpace(txtEducation.Text) ? null : txtEducation.Text.Trim();
            employee.MaritalStatus = string.IsNullOrWhiteSpace(txtMaritalStatus.Text) ? null : txtMaritalStatus.Text.Trim();
            employee.BirthDate = dtpBirthDate.Checked ? (DateTime?)dtpBirthDate.Value : null;
            employee.HireDate = dtpHireDate.Checked ? (DateTime?)dtpHireDate.Value : null;
            employee.Status = cmbStatus.Text;

            try
            {
                if (employee.Id > 0)
                {
                    DatabaseHelper.UpdateEmployee(employee);
                }
                else
                {
                    DatabaseHelper.AddEmployee(employee);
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
