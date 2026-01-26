using System;
using System.Linq;
using System.Windows.Forms;
using HOLOD_PP.Database;
using HOLOD_PP.Models;

namespace HOLOD_PP.Forms
{
    public partial class OrderForm : Form
    {
        private Order order;
        private User currentUser;
        private TextBox txtOrderNumber;
        private DateTimePicker dtpOrderDate;
        private ComboBox cmbOrderType;
        private ComboBox cmbEmployee;
        private TextBox txtContent;
        private DateTimePicker dtpEffectiveDate;
        private Button btnSave;
        private Button btnCancel;

        public OrderForm(Order ord, User user)
        {
            order = ord ?? new Order();
            currentUser = user;
            InitializeComponent();
            LoadOrderData();
            this.KeyPreview = true;
            this.KeyDown += OrderForm_KeyDown;
        }

        private void OrderForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                var helpForm = new HelpForm("Кадровые приказы", HelpContent.GetHelpForForm("Кадровые приказы"));
                helpForm.ShowDialog(this);
            }
        }

        private void InitializeComponent()
        {
            this.txtOrderNumber = new TextBox();
            this.dtpOrderDate = new DateTimePicker();
            this.cmbOrderType = new ComboBox();
            this.cmbEmployee = new ComboBox();
            this.txtContent = new TextBox();
            this.dtpEffectiveDate = new DateTimePicker();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            int yPos = 20;
            int labelWidth = 150;
            int textBoxWidth = 300;

            // Номер приказа
            AddLabel("Номер приказа:", 20, yPos, labelWidth);
            txtOrderNumber.Location = new System.Drawing.Point(180, yPos);
            txtOrderNumber.Size = new System.Drawing.Size(textBoxWidth, 20);
            txtOrderNumber.ReadOnly = order.Id > 0;
            this.Controls.Add(txtOrderNumber);
            yPos += 30;

            // Дата приказа
            AddLabel("Дата приказа:", 20, yPos, labelWidth);
            dtpOrderDate.Location = new System.Drawing.Point(180, yPos);
            dtpOrderDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpOrderDate.Format = DateTimePickerFormat.Short;
            this.Controls.Add(dtpOrderDate);
            yPos += 30;

            // Тип приказа
            AddLabel("Тип приказа:", 20, yPos, labelWidth);
            cmbOrderType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOrderType.Items.AddRange(new string[] { "Прием", "Перевод", "Увольнение", "Отпуск", "Командировка", "Поощрение", "Взыскание" });
            cmbOrderType.Location = new System.Drawing.Point(180, yPos);
            cmbOrderType.Size = new System.Drawing.Size(textBoxWidth, 21);
            this.Controls.Add(cmbOrderType);
            yPos += 30;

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

            // Содержание
            AddLabel("Содержание:", 20, yPos, labelWidth);
            txtContent.Multiline = true;
            txtContent.ScrollBars = ScrollBars.Vertical;
            txtContent.Location = new System.Drawing.Point(180, yPos);
            txtContent.Size = new System.Drawing.Size(textBoxWidth, 100);
            this.Controls.Add(txtContent);
            yPos += 110;

            // Дата вступления в силу
            AddLabel("Дата вступления:", 20, yPos, labelWidth);
            dtpEffectiveDate.Location = new System.Drawing.Point(180, yPos);
            dtpEffectiveDate.Size = new System.Drawing.Size(textBoxWidth, 20);
            dtpEffectiveDate.Format = DateTimePickerFormat.Short;
            dtpEffectiveDate.Checked = false;
            this.Controls.Add(dtpEffectiveDate);
            yPos += 40;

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

            this.ClientSize = new System.Drawing.Size(520, yPos + 60);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = order.Id > 0 ? "Редактирование приказа" : "Создание приказа";
        }

        private void AddLabel(string text, int x, int y, int width)
        {
            var label = new Label();
            label.Text = text;
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(width, 20);
            this.Controls.Add(label);
        }

        private void LoadOrderData()
        {
            if (order.Id > 0)
            {
                txtOrderNumber.Text = order.OrderNumber ?? "";
                dtpOrderDate.Value = order.OrderDate;
                cmbOrderType.Text = order.OrderType ?? "";
                txtContent.Text = order.Content ?? "";
                dtpEffectiveDate.Value = order.EffectiveDate ?? DateTime.Now;
                dtpEffectiveDate.Checked = order.EffectiveDate.HasValue;

                var employees = DatabaseHelper.GetEmployees();
                var emp = employees.FirstOrDefault(e => e.Id == order.EmployeeId);
                if (emp != null)
                    cmbEmployee.Text = $"{emp.FullName} (ID: {emp.Id})";
            }
            else
            {
                txtOrderNumber.Text = DatabaseHelper.GetNextOrderNumber();
                dtpOrderDate.Value = DateTime.Now;
                dtpEffectiveDate.Checked = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbOrderType.Text))
            {
                MessageBox.Show("Выберите тип приказа", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmployee.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            order.OrderNumber = txtOrderNumber.Text.Trim();
            order.OrderDate = dtpOrderDate.Value;
            order.OrderType = cmbOrderType.Text;
            order.Content = string.IsNullOrWhiteSpace(txtContent.Text) ? null : txtContent.Text.Trim();
            order.EffectiveDate = dtpEffectiveDate.Checked ? (DateTime?)dtpEffectiveDate.Value : null;
            order.CreatedBy = currentUser.Login;

            var selected = cmbEmployee.SelectedItem.ToString();
            var idPart = selected.Substring(selected.IndexOf("ID:") + 3).Trim(')');
            if (int.TryParse(idPart, out int employeeId))
                order.EmployeeId = employeeId;

            try
            {
                if (order.Id > 0)
                {
                    DatabaseHelper.UpdateOrder(order);
                }
                else
                {
                    order.Id = DatabaseHelper.AddOrder(order);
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
