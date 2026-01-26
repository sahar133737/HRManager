using System;
using System.Drawing;
using System.Windows.Forms;
using HOLOD_PP.Auth;
using HOLOD_PP.Models;
using HOLOD_PP.Utils;
using HOLOD_PP.Forms;
using HOLOD_PP.Database;
using static HOLOD_PP.Forms.HelpContent;

namespace HOLOD_PP
{
    public partial class MainForm : Form
    {
        private User currentUser;
        private BackupScheduler backupScheduler;
        private Panel panelDashboard;
        private Panel panelSidebar;
        private Label lblWelcome;
        private Label lblUserInfo;
        private Panel panelModules;
        private Timer timer;
        private bool isClosingForms = false;

        // Флаги доступа
        private bool canAccessEmployees = false;
        private bool canAccessOrders = false;
        private bool canAccessWorkTime = false;
        private bool canAccessVacations = false;
        private bool canAccessReports = false;
        private bool canAccessUsers = false;
        private bool canAccessBackup = false;
        private bool canAccessTestData = false;

        public MainForm(User user)
        {
            InitializeComponent();
            currentUser = user;
            SetupAccessRights();
            InitializeUI();
            StartBackupScheduler();
            CreateSidebar();
            ShowDashboard();
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                ShowHelp();
            }
        }

        private void ShowHelp()
        {
            var helpForm = new HelpForm("Главное меню", HelpContent.GetHelpForForm("Главное меню"));
            helpForm.ShowDialog(this);
        }

        private void InitializeUI()
        {
            this.Text = $"Система управления персоналом - {currentUser.Login} ({currentUser.Role})";
            this.BackColor = Color.FromArgb(240, 244, 248);
            
            // Инициализация таймера для обновления времени
            timer = new Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateTime();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateTime();
        }

        private void UpdateTime()
        {
            if (statusStrip1 != null && statusStrip1.Items.Count > 2)
            {
                var timeLabel = statusStrip1.Items[2] as ToolStripStatusLabel;
                if (timeLabel != null)
                {
                    timeLabel.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
                }
                
                var statusLabel = statusStrip1.Items[0] as ToolStripStatusLabel;
                if (statusLabel != null)
                {
                    statusLabel.Text = $"Готово к работе | Пользователь: {currentUser.Login} ({currentUser.Role})";
                }
            }
        }

        private void SetupAccessRights()
        {
            // Руководитель видит только своих сотрудников
            if (currentUser.Role == "Руководитель")
            {
                canAccessEmployees = true;
                canAccessOrders = true;
                canAccessWorkTime = true;
                canAccessVacations = true;
                canAccessReports = true;
                canAccessUsers = false;
                canAccessBackup = false;
                canAccessTestData = false;
            }
            // Бухгалтер - только данные для расчета ЗП
            else if (currentUser.Role == "Бухгалтер")
            {
                canAccessEmployees = true;
                canAccessOrders = false;
                canAccessWorkTime = true;
                canAccessVacations = true;
                canAccessReports = true;
                canAccessUsers = false;
                canAccessBackup = false;
                canAccessTestData = false;
            }
            // Кадровик и Администратор - полный доступ
            else if (currentUser.Role == "Кадровик" || currentUser.Role == "Администратор")
            {
                canAccessEmployees = true;
                canAccessOrders = true;
                canAccessWorkTime = true;
                canAccessVacations = true;
                canAccessReports = true;
                canAccessUsers = (currentUser.Role == "Администратор");
                canAccessBackup = true;
                canAccessTestData = (currentUser.Role == "Администратор");
            }
        }

        private void StartBackupScheduler()
        {
            if (currentUser.Role == "Администратор" || currentUser.Role == "Кадровик")
            {
                backupScheduler = new BackupScheduler();
                backupScheduler.StartDailyBackup();
            }
        }

        private void CreateSidebar()
        {
            // Боковая панель навигации
            panelSidebar = new Panel();
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 250;
            panelSidebar.BackColor = Color.FromArgb(45, 55, 72);
            panelSidebar.Padding = new Padding(10);
            panelSidebar.AutoScroll = true; // Включаем прокрутку для большого количества кнопок
            panelSidebar.MinimumSize = new Size(250, 0);

            // Контейнер для кнопок с вертикальным расположением
            var buttonContainer = new Panel();
            buttonContainer.Dock = DockStyle.Top;
            buttonContainer.BackColor = Color.Transparent;
            buttonContainer.AutoSize = true;
            buttonContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelSidebar.Controls.Add(buttonContainer);

            int yPos = 20;

            // Заголовок
            var lblSidebarTitle = new Label();
            lblSidebarTitle.Text = "МЕНЮ";
            lblSidebarTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSidebarTitle.ForeColor = Color.White;
            lblSidebarTitle.Location = new Point(10, yPos);
            lblSidebarTitle.AutoSize = true;
            lblSidebarTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            buttonContainer.Controls.Add(lblSidebarTitle);
            yPos += 40;

            // Кнопка "Главная"
            CreateSidebarButton("🏠 Главная", yPos, ShowDashboard_Click, Color.FromArgb(66, 153, 225), buttonContainer);
            yPos += 45;

            // Кнопка "Сотрудники"
            if (canAccessEmployees)
            {
                CreateSidebarButton("👥 Сотрудники", yPos, () => ShowModuleForm(() => new EmployeeListForm(currentUser)), Color.FromArgb(72, 187, 120), buttonContainer);
                yPos += 45;
            }

            // Кнопка "Кадровые приказы"
            if (canAccessOrders)
            {
                CreateSidebarButton("📋 Кадровые приказы", yPos, () => ShowModuleForm(() => new OrdersForm(currentUser)), Color.FromArgb(237, 137, 54), buttonContainer);
                yPos += 45;
            }

            // Кнопка "Учет рабочего времени"
            if (canAccessWorkTime)
            {
                CreateSidebarButton("⏰ Учет рабочего времени", yPos, () => ShowModuleForm(() => new WorkTimeForm(currentUser)), Color.FromArgb(160, 174, 192), buttonContainer);
                yPos += 45;
            }

            // Кнопка "Отпуска"
            if (canAccessVacations)
            {
                CreateSidebarButton("🏖️ Отпуска", yPos, () => ShowModuleForm(() => new VacationForm(currentUser)), Color.FromArgb(167, 139, 250), buttonContainer);
                yPos += 45;
            }

            // Кнопка "Отчеты"
            if (canAccessReports)
            {
                CreateSidebarButton("📊 Отчеты", yPos, () => ShowModuleForm(() => new ReportsForm(currentUser)), Color.FromArgb(245, 101, 101), buttonContainer);
                yPos += 45;
            }

            // Разделитель
            yPos += 10;
            var separator = new Panel();
            separator.Height = 2;
            separator.Width = panelSidebar.Width - 20;
            separator.BackColor = Color.FromArgb(74, 85, 104);
            separator.Location = new Point(10, yPos);
            separator.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            buttonContainer.Controls.Add(separator);
            yPos += 20;

            // Кнопка "Резервное копирование"
            if (canAccessBackup)
            {
                CreateSidebarButton("💾 Резервное копирование", yPos, ShowBackupMenu_Click, Color.FromArgb(139, 92, 246), buttonContainer);
                yPos += 45;

                if (canAccessTestData)
                {
                    CreateSidebarButton("📝 Тестовые данные", yPos, ShowTestDataDialog, Color.FromArgb(167, 139, 250), buttonContainer);
                    yPos += 45;
                }
            }

            // Кнопка "Выход" - добавляется в контейнер
            CreateSidebarButton("🚪 Выход", yPos, ShowExitDialog, Color.FromArgb(239, 68, 68), buttonContainer);

            this.Controls.Add(panelSidebar);
            panelSidebar.BringToFront();
        }

        private void CreateSidebarButton(string text, int yPos, Action clickAction, Color color, Panel container)
        {
            var btn = new Button();
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10F);
            btn.ForeColor = Color.White;
            btn.BackColor = color;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(15, 0, 0, 0);
            btn.Height = 40;
            btn.Width = panelSidebar.Width - 20;
            btn.Location = new Point(10, yPos);
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btn.Cursor = Cursors.Hand;
            btn.Click += (s, e) => clickAction();

            // Эффект наведения
            Color originalColor = btn.BackColor;
            btn.MouseEnter += (s, e) => 
            {
                btn.BackColor = Color.FromArgb(Math.Min(255, originalColor.R + 20), Math.Min(255, originalColor.G + 20), Math.Min(255, originalColor.B + 20));
            };
            btn.MouseLeave += (s, e) => { btn.BackColor = originalColor; };

            container.Controls.Add(btn);
        }

        private void ShowDashboard_Click()
        {
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            if (isClosingForms) return;

            // Закрыть все открытые дочерние формы
            isClosingForms = true;
            var formsToClose = new System.Collections.Generic.List<Form>();
            foreach (Form childForm in this.MdiChildren)
            {
                formsToClose.Add(childForm);
            }
            
            foreach (var form in formsToClose)
            {
                form.FormClosed -= ChildForm_FormClosed; // Удаляем обработчик чтобы избежать рекурсии
                form.Close();
            }
            isClosingForms = false;

            // Удалить старую панель дашборда если есть
            if (panelDashboard != null)
            {
                this.Controls.Remove(panelDashboard);
                panelDashboard.Dispose();
            }

            // Создать новую панель дашборда
            panelDashboard = new Panel();
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.BackColor = Color.FromArgb(240, 244, 248);
            panelDashboard.AutoScroll = true;
            panelDashboard.Padding = new Padding(250, 0, 0, 0); // Отступ для боковой панели

            // Приветственный заголовок
            lblWelcome = new Label();
            lblWelcome.Text = "Добро пожаловать в систему управления персоналом!";
            lblWelcome.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(45, 55, 72);
            lblWelcome.AutoSize = true;
            lblWelcome.Location = new Point(30, 30);
            panelDashboard.Controls.Add(lblWelcome);

            // Информация о пользователе
            lblUserInfo = new Label();
            lblUserInfo.Text = $"Вы вошли как: {currentUser.Login} | Роль: {currentUser.Role}";
            lblUserInfo.Font = new Font("Segoe UI", 12F);
            lblUserInfo.ForeColor = Color.FromArgb(74, 85, 104);
            lblUserInfo.AutoSize = true;
            lblUserInfo.Location = new Point(30, 80);
            panelDashboard.Controls.Add(lblUserInfo);

            // Панель модулей
            panelModules = new Panel();
            panelModules.Location = new Point(30, 130);
            panelModules.Width = panelDashboard.Width - 60;
            panelModules.AutoSize = true;
            panelModules.BackColor = Color.Transparent;
            panelModules.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            int x = 0, y = 0;
            int buttonWidth = 250;
            int buttonHeight = 120;
            int spacing = 20;

            // Создание кнопок модулей
            if (canAccessEmployees)
            {
                CreateModuleButton("Сотрудники", "Управление личными делами\nсотрудников", x, y, buttonWidth, buttonHeight, 
                    Color.FromArgb(66, 153, 225), () => ShowModuleForm(() => new EmployeeListForm(currentUser)));
                x += buttonWidth + spacing;
                if (x + buttonWidth > panelModules.Width - 50) { x = 0; y += buttonHeight + spacing; }
            }

            if (canAccessOrders)
            {
                CreateModuleButton("Кадровые приказы", "Создание и учет\nкадровых приказов", x, y, buttonWidth, buttonHeight,
                    Color.FromArgb(72, 187, 120), () => ShowModuleForm(() => new OrdersForm(currentUser)));
                x += buttonWidth + spacing;
                if (x + buttonWidth > panelModules.Width - 50) { x = 0; y += buttonHeight + spacing; }
            }

            if (canAccessWorkTime)
            {
                CreateModuleButton("Учет рабочего времени", "Учет явок/неявок\nи рабочего времени", x, y, buttonWidth, buttonHeight,
                    Color.FromArgb(237, 137, 54), () => ShowModuleForm(() => new WorkTimeForm(currentUser)));
                x += buttonWidth + spacing;
                if (x + buttonWidth > panelModules.Width - 50) { x = 0; y += buttonHeight + spacing; }
            }

            if (canAccessVacations)
            {
                CreateModuleButton("Отпуска", "Планирование и учет\nтрудовых отпусков", x, y, buttonWidth, buttonHeight,
                    Color.FromArgb(160, 174, 192), () => ShowModuleForm(() => new VacationForm(currentUser)));
                x += buttonWidth + spacing;
                if (x + buttonWidth > panelModules.Width - 50) { x = 0; y += buttonHeight + spacing; }
            }

            if (canAccessReports)
            {
                CreateModuleButton("Отчеты", "Формирование отчетов\nи статистики", x, y, buttonWidth, buttonHeight,
                    Color.FromArgb(245, 101, 101), () => ShowModuleForm(() => new ReportsForm(currentUser)));
                x += buttonWidth + spacing;
                if (x + buttonWidth > panelModules.Width - 50) { x = 0; y += buttonHeight + spacing; }
            }

            panelModules.Height = y + buttonHeight + spacing;
            panelDashboard.Controls.Add(panelModules);

            this.Controls.Add(panelDashboard);
            panelDashboard.BringToFront();
        }

        private void CreateModuleButton(string title, string description, int x, int y, int width, int height, Color color, Action clickAction)
        {
            Panel btnPanel = new Panel();
            btnPanel.Location = new Point(x, y);
            btnPanel.Size = new Size(width, height);
            btnPanel.BackColor = color;
            btnPanel.Cursor = Cursors.Hand;
            btnPanel.BorderStyle = BorderStyle.None;
            
            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(width - 20, 30);
            lblTitle.Location = new Point(10, 10);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            
            Label lblDesc = new Label();
            lblDesc.Text = description;
            lblDesc.Font = new Font("Segoe UI", 10F);
            lblDesc.ForeColor = Color.White;
            lblDesc.AutoSize = false;
            lblDesc.Size = new Size(width - 20, height - 50);
            lblDesc.Location = new Point(10, 40);
            lblDesc.TextAlign = ContentAlignment.TopLeft;

            btnPanel.Click += (s, e) => clickAction();
            lblTitle.Click += (s, e) => clickAction();
            lblDesc.Click += (s, e) => clickAction();

            btnPanel.Controls.Add(lblTitle);
            btnPanel.Controls.Add(lblDesc);

            // Эффект наведения
            btnPanel.MouseEnter += (s, e) => { btnPanel.BackColor = Color.FromArgb(Math.Min(255, color.R + 20), Math.Min(255, color.G + 20), Math.Min(255, color.B + 20)); };
            btnPanel.MouseLeave += (s, e) => { btnPanel.BackColor = color; };

            panelModules.Controls.Add(btnPanel);
        }

        private void ShowModuleForm(Func<Form> formCreator)
        {
            // Удалить панель дашборда
            if (panelDashboard != null)
            {
                panelDashboard.Visible = false;
                this.Controls.Remove(panelDashboard);
                panelDashboard.Dispose();
                panelDashboard = null;
            }

            var form = formCreator();
            form.MdiParent = this;
            // Устанавливаем правильные размеры с учетом боковой панели
            form.WindowState = FormWindowState.Maximized;
            form.FormClosed += ChildForm_FormClosed;
            form.Show();
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Проверяем, что это не мы закрываем формы программно
            if (!isClosingForms && this.MdiChildren.Length == 0)
            {
                ShowDashboard();
            }
        }

        private void ShowBackupMenu_Click()
        {
            var contextMenu = new ContextMenuStrip();
            var backupItem = new ToolStripMenuItem("Создать резервную копию");
            var restoreItem = new ToolStripMenuItem("Восстановить из копии");
            
            backupItem.Click += (s, e) => menuBackup_Click(s, e);
            restoreItem.Click += (s, e) => menuRestore_Click(s, e);
            
            contextMenu.Items.Add(backupItem);
            contextMenu.Items.Add(restoreItem);
            
            // Безопасное получение позиции для контекстного меню
            Point showLocation;
            if (panelSidebar != null && panelSidebar.Controls.Count > 0)
            {
                // Находим кнопку резервного копирования или используем центр панели
                var buttonContainer = panelSidebar.Controls[0] as Panel;
                if (buttonContainer != null && buttonContainer.Controls.Count > 0)
                {
                    // Ищем кнопку "Резервное копирование"
                    Control backupButton = null;
                    foreach (Control ctrl in buttonContainer.Controls)
                    {
                        if (ctrl is Button btn && btn.Text.Contains("Резервное копирование"))
                        {
                            backupButton = ctrl;
                            break;
                        }
                    }
                    
                    if (backupButton != null)
                    {
                        showLocation = panelSidebar.PointToScreen(new Point(panelSidebar.Width, backupButton.Top + backupButton.Height));
                    }
                    else
                    {
                        // Используем центр панели
                        showLocation = panelSidebar.PointToScreen(new Point(panelSidebar.Width, panelSidebar.Height / 2));
                    }
                }
                else
                {
                    showLocation = panelSidebar.PointToScreen(new Point(panelSidebar.Width, panelSidebar.Height / 2));
                }
            }
            else
            {
                // Если панель недоступна, показываем меню в центре формы
                showLocation = this.PointToScreen(new Point(this.Width / 2, this.Height / 2));
            }
            
            contextMenu.Show(showLocation);
        }

        private void ShowTestDataDialog()
        {
            menuTestData_Click(null, null);
        }

        private void ShowExitDialog()
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                menuExit_Click(null, null);
            }
        }

        private void menuBackup_Click(object sender, EventArgs e)
        {
            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Файл резервной копии SQL Server|*.bak";
                    saveDialog.FileName = $"HRDatabase_backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                    saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                    
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        // Показываем индикатор прогресса
                        Cursor = Cursors.WaitCursor;
                        try
                        {
                            DatabaseHelper.BackupDatabase(saveDialog.FileName);
                            MessageBox.Show($"Резервная копия успешно создана:\n{saveDialog.FileName}", 
                                "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        finally
                        {
                            Cursor = Cursors.Default;
                        }
                    }
                }
            }
            catch (System.UnauthorizedAccessException ex)
            {
                MessageBox.Show($"Ошибка доступа: Нет прав на запись в указанную директорию.\n\n" +
                    $"Попробуйте выбрать другую директорию (например, Документы) или запустите программу от имени администратора.\n\n" +
                    $"Детали: {ex.Message}", 
                    "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (System.IO.DirectoryNotFoundException ex)
            {
                MessageBox.Show($"Ошибка: Указанная директория не найдена.\n\n" +
                    $"Проверьте правильность пути к файлу.\n\n" +
                    $"Детали: {ex.Message}", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания резервной копии:\n\n{ex.Message}\n\n" +
                    $"Убедитесь, что:\n" +
                    $"1. SQL Server запущен\n" +
                    $"2. У вас есть права на запись в указанную директорию\n" +
                    $"3. У службы SQL Server есть права на запись в указанную директорию", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuRestore_Click(object sender, EventArgs e)
        {
            try
            {
                using (var openDialog = new OpenFileDialog())
                {
                    openDialog.Filter = "Файл резервной копии SQL Server|*.bak";
                    if (openDialog.ShowDialog() == DialogResult.OK)
                    {
                        var result = MessageBox.Show(
                            "Восстановление базы данных приведет к потере текущих данных. Продолжить?",
                            "Подтверждение",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes)
                        {
                            DatabaseHelper.RestoreDatabase(openDialog.FileName);
                            MessageBox.Show("База данных восстановлена успешно. Перезапустите приложение.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Application.Restart();
                            Environment.Exit(0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка восстановления базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuTestData_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Это действие добавит тестовые данные в базу данных (по 20 записей в каждую таблицу). Продолжить?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;
                    DatabaseHelper.InsertTestData();
                    Cursor = Cursors.Default;
                    MessageBox.Show("Тестовые данные успешно добавлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Cursor = Cursors.Default;
                    MessageBox.Show($"Ошибка при добавлении тестовых данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            backupScheduler?.Stop();
            Application.Exit();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            backupScheduler?.Stop();
            timer?.Stop();
            timer?.Dispose();
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (panelModules != null && panelDashboard != null)
            {
                panelModules.Width = panelDashboard.Width - 60;
            }
        }
    }
}
