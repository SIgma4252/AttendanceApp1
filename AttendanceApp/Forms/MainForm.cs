using System;
using System.Linq;
using System.Windows.Forms;
using AttendanceApp.Models;

namespace AttendanceApp.Forms
{
    public class MainForm : Form
    {
        private AppDbContext db;
        private int currentUserId = 2;

        // Элементы управления
        private ComboBox comboBoxModules;
        private DataGridView dataGridViewStudents;
        private Button btnSave;
        private Button btnRefresh;
        private Label lblStatus;
        private Label lblModule;

        public MainForm()
        {
            // Инициализация элементов
            InitializeComponents();

            // Подписка на события
            this.FormClosing += MainForm_FormClosing;
            comboBoxModules.SelectedIndexChanged += comboBoxModules_SelectedIndexChanged;
            btnSave.Click += btnSave_Click;
            btnRefresh.Click += btnRefresh_Click;

            // Загрузка данных
            db = new AppDbContext();
            LoadModules();
            SetupDataGridView();
        }

        private void InitializeComponents()
        {
            // Настройка формы
            this.Text = "Учёт посещаемости студентов";
            this.Size = new System.Drawing.Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(800, 450);

            // Label "Модуль:"
            lblModule = new Label();
            lblModule.Text = "Модуль:";
            lblModule.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            lblModule.Location = new System.Drawing.Point(20, 20);
            lblModule.AutoSize = true;

            // ComboBox (выбор модуля)
            comboBoxModules = new ComboBox();
            comboBoxModules.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxModules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            comboBoxModules.Location = new System.Drawing.Point(100, 17);
            comboBoxModules.Size = new System.Drawing.Size(300, 28);

            // DataGridView (таблица студентов)
            dataGridViewStudents = new DataGridView();
            dataGridViewStudents.AllowUserToAddRows = false;
            dataGridViewStudents.AllowUserToDeleteRows = false;
            dataGridViewStudents.Location = new System.Drawing.Point(20, 60);
            dataGridViewStudents.Size = new System.Drawing.Size(850, 380);
            dataGridViewStudents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewStudents.AutoGenerateColumns = false;

            // Кнопка "Обновить"
            btnRefresh = new Button();
            btnRefresh.Text = "🔄 Обновить";
            btnRefresh.Location = new System.Drawing.Point(680, 450);
            btnRefresh.Size = new System.Drawing.Size(100, 35);
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRefresh.BackColor = System.Drawing.Color.LightGray;
            btnRefresh.FlatStyle = FlatStyle.Flat;

            // Кнопка "Сохранить"
            btnSave = new Button();
            btnSave.Text = "💾 Сохранить";
            btnSave.BackColor = System.Drawing.Color.LightGreen;
            btnSave.Location = new System.Drawing.Point(790, 450);
            btnSave.Size = new System.Drawing.Size(100, 35);
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.FlatStyle = FlatStyle.Flat;

            // Label статуса
            lblStatus = new Label();
            lblStatus.Text = "✅ Готов к работе";
            lblStatus.Location = new System.Drawing.Point(20, 460);
            lblStatus.AutoSize = true;
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);

            // Добавляем все элементы на форму
            this.Controls.Add(lblStatus);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dataGridViewStudents);
            this.Controls.Add(comboBoxModules);
            this.Controls.Add(lblModule);
        }

        private void SetupDataGridView()
        {
            try
            {
                dataGridViewStudents.Columns.Clear();

                // Колонка "Студент"
                DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
                nameColumn.Name = "StudentName";
                nameColumn.HeaderText = "Студент";
                nameColumn.DataPropertyName = "StudentName";
                nameColumn.Width = 300;
                dataGridViewStudents.Columns.Add(nameColumn);

                // Колонка "Группа"
                DataGridViewTextBoxColumn groupColumn = new DataGridViewTextBoxColumn();
                groupColumn.Name = "GroupName";
                groupColumn.HeaderText = "Группа";
                groupColumn.DataPropertyName = "GroupName";
                groupColumn.Width = 200;
                dataGridViewStudents.Columns.Add(groupColumn);

                // Колонка "Присутствует" (с чекбоксом)
                DataGridViewCheckBoxColumn presentColumn = new DataGridViewCheckBoxColumn();
                presentColumn.Name = "IsPresent";
                presentColumn.HeaderText = "Присутствует";
                presentColumn.DataPropertyName = "IsPresent";
                presentColumn.Width = 100;
                dataGridViewStudents.Columns.Add(presentColumn);

                // Скрытая колонка с ID студента
                DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
                idColumn.Name = "StudentId";
                idColumn.DataPropertyName = "StudentId";
                idColumn.Visible = false;
                dataGridViewStudents.Columns.Add(idColumn);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка настройки таблицы: " + ex.Message);
            }
        }

        private void LoadModules()
        {
            try
            {
                var user = db.Users.Find(currentUserId);

                if (user == null)
                {
                    MessageBox.Show($"Пользователь с ID={currentUserId} не найден!\n" +
                                   "Будет использован режим администратора.\n\n" +
                                   "Чтобы исправить: выполните SQL скрипт для заполнения БД.",
                                   "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    var allModules = db.Modules.ToList();
                    comboBoxModules.DataSource = allModules;
                    comboBoxModules.DisplayMember = "Name";
                    comboBoxModules.ValueMember = "Id";

                    if (comboBoxModules.Items.Count > 0)
                        comboBoxModules.SelectedIndex = 0;
                    return;
                }

                var modules = db.Modules.ToList();

                if (!user.IsAdmin)
                {
                    modules = modules.Where(m => m.TeacherId == currentUserId).ToList();
                }

                comboBoxModules.DataSource = modules;
                comboBoxModules.DisplayMember = "Name";
                comboBoxModules.ValueMember = "Id";

                if (comboBoxModules.Items.Count > 0)
                    comboBoxModules.SelectedIndex = 0;
                else
                    lblStatus.Text = "⚠️ Нет доступных модулей";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки модулей: " + ex.Message);
            }
        }

        private void comboBoxModules_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxModules.SelectedItem == null) return;

                Module selectedModule = (Module)comboBoxModules.SelectedItem;

                // Проверка: начался ли модуль?
                if (selectedModule.StartDate > DateTime.Today)
                {
                    dataGridViewStudents.ReadOnly = true;
                    btnSave.Enabled = false;
                    lblStatus.Text = "⚠️ Модуль ещё не начался! Редактирование запрещено.";
                    return;
                }
                else
                {
                    dataGridViewStudents.ReadOnly = false;
                    btnSave.Enabled = true;
                    lblStatus.Text = "✅ Можно редактировать посещаемость";
                }

                LoadStudentsForModule(selectedModule.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void LoadStudentsForModule(int moduleId)
        {
            try
            {
                DateTime today = DateTime.Today;

                var students = (from s in db.Students
                                join g in db.Groups on s.GroupId equals g.Id
                                select new StudentAttendanceViewModel
                                {
                                    StudentId = s.Id,
                                    StudentName = s.FullName,
                                    GroupName = g.Name,
                                    IsPresent = (from a in db.Attendances
                                                 where a.StudentId == s.Id
                                                    && a.ModuleId == moduleId
                                                    && a.Date == today
                                                 select a.IsPresent).FirstOrDefault()
                                }).ToList();

                dataGridViewStudents.DataSource = students;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки студентов: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Module selectedModule = (Module)comboBoxModules.SelectedItem;
                DateTime today = DateTime.Today;

                foreach (DataGridViewRow row in dataGridViewStudents.Rows)
                {
                    if (row.IsNewRow) continue;

                    int studentId = Convert.ToInt32(row.Cells["StudentId"].Value);
                    bool isPresent = Convert.ToBoolean(row.Cells["IsPresent"].Value);

                    var attendance = db.Attendances
                        .FirstOrDefault(a => a.StudentId == studentId
                                           && a.ModuleId == selectedModule.Id
                                           && a.Date == today);

                    if (attendance == null)
                    {
                        attendance = new Attendance
                        {
                            StudentId = studentId,
                            ModuleId = selectedModule.Id,
                            Date = today,
                            IsPresent = isPresent
                        };
                        db.Attendances.Add(attendance);
                    }
                    else
                    {
                        attendance.IsPresent = isPresent;
                    }
                }

                db.SaveChanges();
                lblStatus.Text = "✅ Данные успешно сохранены!";
                MessageBox.Show("Посещаемость сохранена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "❌ Ошибка при сохранении!";
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadModules();
                if (comboBoxModules.Items.Count > 0)
                    comboBoxModules_SelectedIndexChanged(sender, e);
                lblStatus.Text = "✅ Данные обновлены";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (db != null)
                db.Dispose();
        }
    }
}