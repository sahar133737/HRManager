using System;
using System.Text.RegularExpressions;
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
        private MaskedTextBox txtPassportSeries;
        private MaskedTextBox txtPassportNumber;
        private DateTimePicker dtpPassportIssueDate;
        private TextBox txtPassportIssuedBy;
        private MaskedTextBox txtINN;
        private MaskedTextBox txtSNILS;
        private MaskedTextBox txtPhone;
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
            this.txtPassportSeries = new MaskedTextBox();
            this.txtPassportNumber = new MaskedTextBox();
            this.dtpPassportIssueDate = new DateTimePicker();
            this.txtPassportIssuedBy = new TextBox();
            this.txtINN = new MaskedTextBox();
            this.txtSNILS = new MaskedTextBox();
            this.txtPhone = new MaskedTextBox();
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
            txtLastName.MaxLength = 100;
            txtLastName.KeyPress += LettersOnly_KeyPress;
            this.Controls.Add(txtLastName);
            yPos += 30;

            AddLabel("Имя:", 20, yPos, labelWidth);
            txtFirstName.Location = new System.Drawing.Point(210, yPos);
            txtFirstName.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtFirstName.MaxLength = 100;
            txtFirstName.KeyPress += LettersOnly_KeyPress;
            this.Controls.Add(txtFirstName);
            yPos += 30;

            AddLabel("Отчество:", 20, yPos, labelWidth);
            txtMiddleName.Location = new System.Drawing.Point(210, yPos);
            txtMiddleName.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtMiddleName.MaxLength = 100;
            txtMiddleName.KeyPress += LettersOnly_KeyPress;
            this.Controls.Add(txtMiddleName);
            yPos += 30;

            // Основная информация
            AddLabel("Должность:", 20, yPos, labelWidth);
            txtPosition.Location = new System.Drawing.Point(210, yPos);
            txtPosition.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtPosition.MaxLength = 200;
            this.Controls.Add(txtPosition);
            yPos += 30;

            AddLabel("Подразделение:", 20, yPos, labelWidth);
            txtDepartment.Location = new System.Drawing.Point(210, yPos);
            txtDepartment.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtDepartment.MaxLength = 200;
            this.Controls.Add(txtDepartment);
            yPos += 30;

            AddLabel("Оклад:", 20, yPos, labelWidth);
            txtSalary.Location = new System.Drawing.Point(210, yPos);
            txtSalary.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtSalary.KeyPress += NumericOnly_KeyPress;
            this.Controls.Add(txtSalary);
            yPos += 30;

            // Паспортные данные
            AddLabel("Серия паспорта:", 20, yPos, labelWidth);
            txtPassportSeries.Location = new System.Drawing.Point(210, yPos);
            txtPassportSeries.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtPassportSeries.Mask = "0000";
            txtPassportSeries.PromptChar = ' ';
            txtPassportSeries.BeepOnError = true;
            this.Controls.Add(txtPassportSeries);
            yPos += 30;

            AddLabel("Номер паспорта:", 20, yPos, labelWidth);
            txtPassportNumber.Location = new System.Drawing.Point(210, yPos);
            txtPassportNumber.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtPassportNumber.Mask = "000000";
            txtPassportNumber.PromptChar = ' ';
            txtPassportNumber.BeepOnError = true;
            this.Controls.Add(txtPassportNumber);
            yPos += 30;

            AddLabel("Дата выдачи:", 20, yPos, labelWidth);
            dtpPassportIssueDate.Location = new System.Drawing.Point(210, yPos);
            dtpPassportIssueDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpPassportIssueDate.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpPassportIssueDate);
            yPos += 30;

            AddLabel("Кем выдан:", 20, yPos, labelWidth);
            txtPassportIssuedBy.Location = new System.Drawing.Point(210, yPos);
            txtPassportIssuedBy.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(txtPassportIssuedBy);
            yPos += 30;

            // ИНН, СНИЛС
            AddLabel("ИНН:", 20, yPos, labelWidth);
            txtINN.Location = new System.Drawing.Point(210, yPos);
            txtINN.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtINN.Mask = "000000000000"; // 12 цифр, можно вводить 9 или 12
            txtINN.PromptChar = ' ';
            txtINN.BeepOnError = true;
            this.Controls.Add(txtINN);
            yPos += 30;

            AddLabel("СНИЛС:", 20, yPos, labelWidth);
            txtSNILS.Location = new System.Drawing.Point(210, yPos);
            txtSNILS.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtSNILS.Mask = "000-000-000 00";
            txtSNILS.PromptChar = ' ';
            txtSNILS.BeepOnError = true;
            this.Controls.Add(txtSNILS);
            yPos += 30;

            // Контакты
            AddLabel("Телефон:", 20, yPos, labelWidth);
            txtPhone.Location = new System.Drawing.Point(210, yPos);
            txtPhone.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtPhone.Mask = "+7 (000) 000-00-00";
            txtPhone.PromptChar = ' ';
            txtPhone.BeepOnError = true;
            this.Controls.Add(txtPhone);
            yPos += 30;

            AddLabel("Email:", 20, yPos, labelWidth);
            txtEmail.Location = new System.Drawing.Point(210, yPos);
            txtEmail.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtEmail.Leave += Email_Leave;
            this.Controls.Add(txtEmail);
            yPos += 30;

            AddLabel("Адрес:", 20, yPos, labelWidth);
            txtAddress.Location = new System.Drawing.Point(210, yPos);
            txtAddress.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(txtAddress);
            yPos += 30;

            // Дополнительная информация
            AddLabel("Образование:", 20, yPos, labelWidth);
            txtEducation.Location = new System.Drawing.Point(210, yPos);
            txtEducation.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(txtEducation);
            yPos += 30;

            AddLabel("Семейное положение:", 20, yPos, labelWidth);
            txtMaritalStatus.Location = new System.Drawing.Point(210, yPos);
            txtMaritalStatus.Size = new System.Drawing.Size(textBoxWidth, 20);
            this.Controls.Add(txtMaritalStatus);
            yPos += 30;

            AddLabel("Дата рождения:", 20, yPos, labelWidth);
            dtpBirthDate.Location = new System.Drawing.Point(210, yPos);
            dtpBirthDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpBirthDate);
            yPos += 30;

            AddLabel("Дата приема:", 20, yPos, labelWidth);
            dtpHireDate.Location = new System.Drawing.Point(210, yPos);
            dtpHireDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpHireDate);
            yPos += 30;

            AddLabel("Статус:", 20, yPos, labelWidth);
            cmbStatus.Location = new System.Drawing.Point(210, yPos);
            cmbStatus.Size = new System.Drawing.Size(textBoxWidth, 21);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new string[] { "Работает", "Уволен", "В отпуске", "Больничный" });
            this.Controls.Add(cmbStatus);
            yPos += 40;

            // Кнопки
            btnSave.Location = new System.Drawing.Point(210, yPos);
            btnSave.Size = new System.Drawing.Size(100, 30);
            btnSave.Text = "Сохранить";
            btnSave.Click += btnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel.Location = new System.Drawing.Point(320, yPos);
            btnCancel.Size = new System.Drawing.Size(100, 30);
            btnCancel.Text = "Отмена";
            btnCancel.Click += btnCancel_Click;
            this.Controls.Add(btnCancel);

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
                if (!string.IsNullOrEmpty(employee.PassportSeries))
                {
                    txtPassportSeries.Text = employee.PassportSeries.PadLeft(4, '0');
                }
                if (!string.IsNullOrEmpty(employee.PassportNumber))
                {
                    txtPassportNumber.Text = employee.PassportNumber.PadLeft(6, '0');
                }
                dtpPassportIssueDate.Value = employee.PassportIssueDate ?? DateTime.Now;
                dtpPassportIssueDate.Checked = employee.PassportIssueDate.HasValue;
                txtPassportIssuedBy.Text = employee.PassportIssuedBy ?? "";
                if (!string.IsNullOrEmpty(employee.INN))
                {
                    txtINN.Text = employee.INN.PadLeft(12, '0');
                }
                if (!string.IsNullOrEmpty(employee.SNILS))
                {
                    string snils = employee.SNILS.Replace("-", "").Replace(" ", "");
                    if (snils.Length == 11)
                    {
                        txtSNILS.Text = $"{snils.Substring(0, 3)}-{snils.Substring(3, 3)}-{snils.Substring(6, 3)} {snils.Substring(9, 2)}";
                    }
                    else
                    {
                        txtSNILS.Text = employee.SNILS;
                    }
                }
                if (!string.IsNullOrEmpty(employee.Phone))
                {
                    string phone = employee.Phone.Replace("+", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "");
                    if (phone.Length == 11 && phone.StartsWith("7"))
                    {
                        txtPhone.Text = $"+7 ({phone.Substring(1, 3)}) {phone.Substring(4, 3)}-{phone.Substring(7, 2)}-{phone.Substring(9, 2)}";
                    }
                    else if (phone.Length == 10)
                    {
                        txtPhone.Text = $"+7 ({phone.Substring(0, 3)}) {phone.Substring(3, 3)}-{phone.Substring(6, 2)}-{phone.Substring(8, 2)}";
                    }
                    else
                    {
                        txtPhone.Text = employee.Phone;
                    }
                }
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

            // Валидация паспорта
            if (!string.IsNullOrWhiteSpace(txtPassportSeries.Text.Replace(" ", "")) && txtPassportSeries.Text.Replace(" ", "").Length != 4)
            {
                MessageBox.Show("Серия паспорта должна содержать 4 цифры", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassportSeries.Focus();
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPassportNumber.Text.Replace(" ", "")) && txtPassportNumber.Text.Replace(" ", "").Length != 6)
            {
                MessageBox.Show("Номер паспорта должен содержать 6 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassportNumber.Focus();
                return;
            }

            // Валидация ИНН
            if (!string.IsNullOrWhiteSpace(txtINN.Text.Replace(" ", "")))
            {
                string inn = txtINN.Text.Replace(" ", "");
                if (inn.Length != 9 && inn.Length != 12)
                {
                    MessageBox.Show("ИНН должен содержать 9 или 12 цифр", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtINN.Focus();
                    return;
                }
            }

            // Валидация СНИЛС
            if (!string.IsNullOrWhiteSpace(txtSNILS.Text.Replace(" ", "").Replace("-", "")))
            {
                string snils = txtSNILS.Text.Replace(" ", "").Replace("-", "");
                if (snils.Length != 11)
                {
                    MessageBox.Show("СНИЛС должен содержать 11 цифр в формате XXX-XXX-XXX XX", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSNILS.Focus();
                    return;
                }
            }

            employee.LastName = txtLastName.Text.Trim();
            employee.FirstName = txtFirstName.Text.Trim();
            employee.MiddleName = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? null : txtMiddleName.Text.Trim();
            employee.Position = string.IsNullOrWhiteSpace(txtPosition.Text) ? null : txtPosition.Text.Trim();
            employee.Department = string.IsNullOrWhiteSpace(txtDepartment.Text) ? null : txtDepartment.Text.Trim();
            
            if (decimal.TryParse(txtSalary.Text, out decimal salary))
                employee.Salary = salary;

            employee.PassportSeries = string.IsNullOrWhiteSpace(txtPassportSeries.Text.Replace(" ", "")) ? null : txtPassportSeries.Text.Replace(" ", "").Trim();
            employee.PassportNumber = string.IsNullOrWhiteSpace(txtPassportNumber.Text.Replace(" ", "")) ? null : txtPassportNumber.Text.Replace(" ", "").Trim();
            employee.PassportIssueDate = dtpPassportIssueDate.Checked ? (DateTime?)dtpPassportIssueDate.Value : null;
            employee.PassportIssuedBy = string.IsNullOrWhiteSpace(txtPassportIssuedBy.Text) ? null : txtPassportIssuedBy.Text.Trim();
            employee.INN = string.IsNullOrWhiteSpace(txtINN.Text.Replace(" ", "")) ? null : txtINN.Text.Replace(" ", "").Trim();
            employee.SNILS = string.IsNullOrWhiteSpace(txtSNILS.Text.Replace(" ", "").Replace("-", "")) ? null : txtSNILS.Text.Replace(" ", "").Replace("-", "").Trim();
            employee.Phone = string.IsNullOrWhiteSpace(txtPhone.Text.Replace(" ", "").Replace("(", "").Replace(")", "").Replace("-", "").Replace("+", "")) ? null : txtPhone.Text.Trim();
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

        // Валидация: только цифры (для оклада)
        private void NumericOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true;
            }
            // Разрешаем только одну запятую
            if (e.KeyChar == ',' && ((TextBox)sender).Text.IndexOf(',') > -1)
            {
                e.Handled = true;
            }
        }

        // Валидация: только буквы (для ФИО)
        private void LettersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем буквы (русские и английские), пробелы, дефисы и управляющие символы
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        // Валидация email
        private void Email_Leave(object sender, EventArgs e)
        {
            var textBox = (TextBox)sender;
            if (!string.IsNullOrWhiteSpace(textBox.Text))
            {
                string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
                if (!Regex.IsMatch(textBox.Text, emailPattern))
                {
                    MessageBox.Show("Неверный формат email адреса", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox.Focus();
                }
            }
        }
    }
}
