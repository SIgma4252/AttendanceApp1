using AttendanceApp.Forms;
using AttendanceApp.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace AttendanceApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Создаём базу данных перед запуском формы
            EnsureDatabaseExists();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        // Метод для автоматического создания базы данных
        static void EnsureDatabaseExists()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // Проверяем, существует ли база данных
                    if (!db.Database.Exists())
                    {
                        db.Database.Create();
                    }

                    // Проверяем, есть ли пользователи
                    if (!db.Users.Any())
                    {
                        // Добавляем пользователей
                        db.Users.Add(new User { Login = "admin", FullName = "Администратор", IsAdmin = true });
                        db.Users.Add(new User { Login = "ivanov", FullName = "Иванов Иван Иванович", IsAdmin = false });
                        db.Users.Add(new User { Login = "petrova", FullName = "Петрова Мария Сергеевна", IsAdmin = false });

                        db.SaveChanges();

                        // Добавляем группы
                        db.Groups.Add(new Group { Name = "Группа П-41" });
                        db.Groups.Add(new Group { Name = "Группа П-42" });
                        db.Groups.Add(new Group { Name = "Группа П-43" });

                        db.SaveChanges();

                        // Добавляем студентов
                        db.Students.Add(new Student { FullName = "Сидоров Алексей Владимирович", GroupId = 1 });
                        db.Students.Add(new Student { FullName = "Кузнецова Елена Петровна", GroupId = 1 });
                        db.Students.Add(new Student { FullName = "Михайлов Дмитрий Сергеевич", GroupId = 2 });
                        db.Students.Add(new Student { FullName = "Козлова Анна Игоревна", GroupId = 2 });
                        db.Students.Add(new Student { FullName = "Соколов Павел Андреевич", GroupId = 3 });

                        db.SaveChanges();

                        // Добавляем модули
                        db.Modules.Add(new Module { Name = "C# Программирование", StartDate = new DateTime(2025, 1, 15), TeacherId = 2 });
                        db.Modules.Add(new Module { Name = "Базы Данных SQL", StartDate = new DateTime(2025, 4, 20), TeacherId = 3 });
                        db.Modules.Add(new Module { Name = "Web-разработка ASP.NET", StartDate = new DateTime(2025, 6, 1), TeacherId = 2 });
                        db.Modules.Add(new Module { Name = "JavaScript Фронтенд", StartDate = new DateTime(2025, 3, 10), TeacherId = 3 });

                        db.SaveChanges();

                        // Добавляем посещаемость за сегодня
                        DateTime today = DateTime.Today;
                        db.Attendances.Add(new Attendance { StudentId = 1, ModuleId = 1, Date = today, IsPresent = true });
                        db.Attendances.Add(new Attendance { StudentId = 2, ModuleId = 1, Date = today, IsPresent = false });
                        db.Attendances.Add(new Attendance { StudentId = 3, ModuleId = 1, Date = today, IsPresent = true });
                        db.Attendances.Add(new Attendance { StudentId = 4, ModuleId = 1, Date = today, IsPresent = true });

                        db.SaveChanges();

                        MessageBox.Show("База данных успешно создана и заполнена тестовыми данными!",
                                       "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании базы данных: {ex.Message}\n\n" +
                               "Убедитесь, что установлен SQL Server LocalDB.",
                               "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}