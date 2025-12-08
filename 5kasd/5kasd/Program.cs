using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ConsoleApp7
{
    interface IStudentInfo
    {
        string GetInfo();
        bool IsExpelled();
    }

    interface IAcademicEntity
    {
        string EntityName { get; }
        int GetEntityCount();
    }

    interface IReportable
    {
        void GenerateReport();
    }

    class Program
    {
        static List<Institute> institutes = new List<Institute>();

        delegate void StudentActionDelegate(Student student);
        delegate string StudentInfoDelegate(Student student);

        static void Main()
        {
            Console.WriteLine("Программа для учета студентов и институтов");

            // Обработка StackOverflowException и OutOfMemoryException при загрузке данных
            try
            {
                LoadData();
            }
            catch (StackOverflowException ex)
            {
                Console.WriteLine($"Ошибка: Переполнение стека при загрузке данных: {ex.Message}");
                return;
            }
            catch (OutOfMemoryException ex)
            {
                Console.WriteLine($"Ошибка: Недостаточно памяти для загрузки данных: {ex.Message}");
                return;
            }

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": AddInst(); break;
                        case "2": AddCrs(); break;
                        case "3": AddGrp(); break;
                        case "4": AddStud(); break;
                        case "5": DelStud(); break;
                        case "6": ShowAll(); break;
                        case "7": FindWorstCrs(); break;
                        case "8": TestInterfacesAndDelegates(); break;
                        case "9": ShowAllStudentsWithIds(); break;
                        case "10": return;
                        default: Console.WriteLine("Неверный выбор!"); break;
                    }
                }
                catch (Exception ex) when (
                    ex is StackOverflowException ||
                    ex is OutOfMemoryException ||
                    ex is OverflowException)
                {
                    Console.WriteLine($"Критическая ошибка: {ex.GetType().Name}. Программа будет закрыта.");
                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("Меню:");
            Console.WriteLine("1. Добавить институт");
            Console.WriteLine("2. Добавить курс");
            Console.WriteLine("3. Добавить группу");
            Console.WriteLine("4. Добавить студента");
            Console.WriteLine("5. Удалить студента");
            Console.WriteLine("6. Показать все данные");
            Console.WriteLine("7. Найти худший курс");
            Console.WriteLine("8. Тест интерфейсов и делегатов");
            Console.WriteLine("9. Показать список студентов с ID");
            Console.WriteLine("10. Выход");
            Console.Write("Выберите пункт: ");
        }

        static void ShowAllStudentsWithIds()
        {
            Console.WriteLine("\n=== СПИСОК ВСЕХ СТУДЕНТОВ С ID ===");
            bool found = false;

            try
            {
                foreach (var inst in institutes)
                {
                    foreach (var crs in inst.Courses)
                    {
                        foreach (var grp in crs.Groups)
                        {
                            // Обработка IndexOutOfRangeException
                            if (grp.Students == null) continue;

                            foreach (var stud in grp.Students)
                            {
                                found = true;
                                string status = stud.Expelled ? "ОТЧИСЛЕН" : "УЧИТСЯ";
                                Console.WriteLine($"ID: {stud.Id}, {stud.Name}, {inst.Name}, {grp.Name}, {crs.Name} [{status}]");
                            }
                        }
                    }
                }
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: Выход за границы массива: {ex.Message}");
            }

            if (!found)
            {
                Console.WriteLine("Студентов не найдено!");
            }
        }

        static void TestInterfacesAndDelegates()
        {
            Console.WriteLine("\n=== ТЕСТ ИНТЕРФЕЙСОВ И ДЕЛЕГАТОВ ===");

            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет данных для тестирования!");
                return;
            }

            ShowAllStudentsWithIds();
            Console.WriteLine();

            Console.Write("Введите ID студента для тестирования: ");

            // Обработка FormatException и OverflowException
            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("Некорректный ID!");
                return;
            }

            Student testStudent = null;
            Institute studentInstitute = null;
            Course studentCourse = null;
            Group studentGroup = null;

            try
            {
                foreach (var inst in institutes)
                {
                    foreach (var crs in inst.Courses)
                    {
                        foreach (var grp in crs.Groups)
                        {
                            testStudent = grp.Students.FirstOrDefault(s => s.Id == studentId);
                            if (testStudent != null)
                            {
                                studentInstitute = inst;
                                studentCourse = crs;
                                studentGroup = grp;
                                break;
                            }
                        }
                        if (testStudent != null) break;
                    }
                    if (testStudent != null) break;
                }
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine($"Ошибка приведения типа: {ex.Message}");
                return;
            }

            if (testStudent == null)
            {
                Console.WriteLine($"Студент с ID {studentId} не найден!");
                return;
            }

            Console.WriteLine($"\nНайден студент: {testStudent.Name}");
            Console.WriteLine($"Институт: {studentInstitute.Name}, Курс: {studentCourse.Name}, Группа: {studentGroup.Name}");

            Console.WriteLine("\n--- Тестирование интерфейсов ---");
            Console.WriteLine($"IStudentInfo.GetInfo(): {testStudent.GetInfo()}");
            Console.WriteLine($"IStudentInfo.IsExpelled(): {testStudent.IsExpelled()}");
            Console.WriteLine($"IAcademicEntity.GetEntityCount(): {testStudent.GetEntityCount()}");
            Console.WriteLine($"IAcademicEntity.EntityName: {testStudent.EntityName}");

            Console.WriteLine("\n--- Тестирование делегатов ---");

            StudentActionDelegate actionDelegate = DisplayStudentInfo;
            actionDelegate += UpdateStudentStatus;

            Console.WriteLine("Многоадресный делегат StudentActionDelegate:");
            actionDelegate(testStudent);

            StudentInfoDelegate infoDelegate = GetStudentDetailedInfo;
            string detailedInfo = infoDelegate(testStudent);
            Console.WriteLine($"\nStudentInfoDelegate результат: {detailedInfo}");

            Console.WriteLine("\n--- Тестирование класса с двумя интерфейсами ---");
            var reporter = new StudentReporter(testStudent);
            reporter.GenerateReport();
            Console.WriteLine($"IAcademicEntity.EntityName: {reporter.EntityName}");
            Console.WriteLine($"IAcademicEntity.GetEntityCount(): {reporter.GetEntityCount()}");

            Console.WriteLine("\n--- Тестирование других академических сущностей ---");
            if (studentInstitute != null)
            {
                Console.WriteLine($"Институт: {studentInstitute.EntityName}, Студентов: {studentInstitute.GetEntityCount()}");
                Console.WriteLine($"Курс: {studentCourse.EntityName}, Студентов: {studentCourse.GetEntityCount()}");
                Console.WriteLine($"Группа: {studentGroup.EntityName}, Студентов: {studentGroup.GetEntityCount()}");
            }
        }

        static void DisplayStudentInfo(Student student)
        {
            Console.WriteLine($"Делегат: Студент {student.Name}, ID: {student.Id}, Отчислен: {student.Expelled}");
        }

        static void UpdateStudentStatus(Student student)
        {
            Console.WriteLine($"Делегат: Статус студента {student.Name} обновлен");
        }

        static string GetStudentDetailedInfo(Student student)
        {
            return $"Подробная информация: {student.Name}, Возраст: {student.Age}, ID: {student.Id}";
        }

        static void LoadData()
        {
            // Имитация StackOverflowException для демонстрации
            // Раскомментируйте для тестирования:
            // RecursiveMethod(0);

            var inst1 = new Institute("ИТИС");
            var inst2 = new Institute("ИЭ");

            var crs1 = new Course("1 курс");
            var crs2 = new Course("2 курс");
            var crs3 = new Course("3 курс");

            var grp1 = new Group("ИТ-101");
            var grp2 = new Group("ИТ-201");
            var grp3 = new Group("ЭК-101");
            var grp4 = new Group("ЭК-201");

            grp1.Students.AddRange(new[]
            {
                new Student("Иванов", 18, 1) { Expelled = true },
                new Student("Петров", 19, 2) { Expelled = false },
                new Student("Сидоров", 18, 3) { Expelled = true }
            });

            grp2.Students.AddRange(new[]
            {
                new Student("Кузнецов", 20, 4) { Expelled = true },
                new Student("Смирнов", 19, 5) { Expelled = true },
                new Student("Попов", 20, 6) { Expelled = false }
            });

            grp3.Students.AddRange(new[]
            {
                new Student("Орлова", 18, 7) { Expelled = true },
                new Student("Николаева", 19, 8) { Expelled = false },
                new Student("Федорова", 18, 9) { Expelled = true }
            });

            grp4.Students.AddRange(new[]
            {
                new Student("Васильев", 20, 10) { Expelled = false },
                new Student("Морозов", 19, 11) { Expelled = true }
            });

            crs1.Groups.Add(grp1);
            crs1.Groups.Add(grp3);
            crs2.Groups.Add(grp2);
            crs3.Groups.Add(grp4);

            inst1.Courses.Add(crs1);
            inst1.Courses.Add(crs2);
            inst2.Courses.Add(crs1);
            inst2.Courses.Add(crs3);

            institutes.Add(inst1);
            institutes.Add(inst2);
        }

        // Метод для демонстрации StackOverflowException
        static void RecursiveMethod(int counter)
        {
            // Этот метод вызовет StackOverflowException
            Console.WriteLine(counter);
            RecursiveMethod(counter + 1);
        }

        static void FindWorstCrs()
        {
            var stats = new Dictionary<string, int>();

            try
            {
                foreach (var inst in institutes)
                {
                    foreach (var crs in inst.Courses)
                    {
                        int count = 0;

                        foreach (var grp in crs.Groups)
                        {
                            // Проверка на null для избежания NullReferenceException
                            if (grp.Students == null) continue;

                            foreach (var stud in grp.Students)
                            {
                                if (stud.Expelled)
                                {
                                    count++;
                                }
                            }
                        }

                        if (count > 0)
                        {
                            if (stats.ContainsKey(crs.Name))
                            {
                                stats[crs.Name] += count;
                            }
                            else
                            {
                                stats[crs.Name] = count;
                            }
                        }
                    }
                }
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: Выход за границы массива при анализе данных: {ex.Message}");
                return;
            }

            if (stats.Count == 0)
            {
                Console.WriteLine("Нет отчисленных студентов.");
                return;
            }

            var worst = stats.OrderByDescending(x => x.Value).First();

            Console.WriteLine($"\nХудший курс: {worst.Key}");
            Console.WriteLine($"Отчисленных: {worst.Value}");

            Console.WriteLine("\nСтатистика по курсам:");
            foreach (var crs in stats.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"Курс {crs.Key}: {crs.Value} отчисленных");
            }

            SaveToFile(worst, stats);
        }

        static void SaveToFile(KeyValuePair<string, int> worst, Dictionary<string, int> stats)
        {
            string path = "result.txt";

            try
            {
                using (StreamWriter sw = new StreamWriter(path, false, System.Text.Encoding.UTF8))
                {
                    sw.WriteLine("ОТЧЕТ ПО ОТЧИСЛЕННЫМ");
                    sw.WriteLine("====================");
                    sw.WriteLine($"Дата: {DateTime.Now}");
                    sw.WriteLine();
                    sw.WriteLine($"Худший курс: {worst.Key}");
                    sw.WriteLine($"Отчисленных: {worst.Value}");
                    sw.WriteLine();
                    sw.WriteLine("Статистика:");

                    foreach (var crs in stats.OrderByDescending(x => x.Value))
                    {
                        sw.WriteLine($"Курс {crs.Key}: {crs.Value} отчисленных");
                    }

                    sw.WriteLine();
                    sw.WriteLine("Список отчисленных:");

                    foreach (var inst in institutes)
                    {
                        foreach (var crs in inst.Courses)
                        {
                            foreach (var grp in crs.Groups)
                            {
                                if (grp.Students == null) continue;

                                foreach (var stud in grp.Students.Where(s => s.Expelled))
                                {
                                    sw.WriteLine($"{stud.Name} - {inst.Name}, {grp.Name}, {crs.Name}");
                                }
                            }
                        }
                    }
                }

                Console.WriteLine($"\nРезультат сохранен в файл: {path}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка ввода-вывода при сохранении файла: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Ошибка доступа к файлу: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка при сохранении файла: {ex.Message}");
            }
        }

        static void AddInst()
        {
            Console.Write("Введите название института: ");
            string name = Console.ReadLine();

            // Проверка на переполнение памяти
            try
            {
                institutes.Add(new Institute(name));
                Console.WriteLine("Институт добавлен!");
            }
            catch (OutOfMemoryException ex)
            {
                Console.WriteLine($"Ошибка: Недостаточно памяти для добавления института: {ex.Message}");
            }
        }

        static void AddCrs()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Сначала добавьте институт!");
                return;
            }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + institutes[i].Name);
            }

            // Обработка FormatException и IndexOutOfRangeException
            try
            {
                int idx = Convert.ToInt32(Console.ReadLine()) - 1;

                if (idx < 0 || idx >= institutes.Count)
                {
                    Console.WriteLine("Неверный индекс института!");
                    return;
                }

                Console.Write("Введите название курса: ");
                string name = Console.ReadLine();
                institutes[idx].Courses.Add(new Course(name));
                Console.WriteLine("Курс добавлен!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено нечисловое значение!");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: Выбран несуществующий институт!");
            }
        }

        static void AddGrp()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов!");
                return;
            }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + institutes[i].Name);
            }

            try
            {
                int instIdx = Convert.ToInt32(Console.ReadLine()) - 1;

                if (instIdx < 0 || instIdx >= institutes.Count)
                {
                    Console.WriteLine("Неверный индекс института!");
                    return;
                }

                List<Course> crsList = institutes[instIdx].Courses;
                if (crsList.Count == 0)
                {
                    Console.WriteLine("Нет курсов!");
                    return;
                }

                Console.WriteLine("Выберите курс:");
                for (int i = 0; i < crsList.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + crsList[i].Name);
                }

                int crsIdx = Convert.ToInt32(Console.ReadLine()) - 1;

                if (crsIdx < 0 || crsIdx >= crsList.Count)
                {
                    Console.WriteLine("Неверный индекс курса!");
                    return;
                }

                Console.Write("Введите название группы: ");
                string name = Console.ReadLine();
                crsList[crsIdx].Groups.Add(new Group(name));
                Console.WriteLine("Группа добавлена!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено нечисловое значение!");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: Выбран несуществующий элемент!");
            }
        }

        static void AddStud()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов!");
                return;
            }

            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + institutes[i].Name);
            }

            try
            {
                int instIdx = Convert.ToInt32(Console.ReadLine()) - 1;

                if (instIdx < 0 || instIdx >= institutes.Count)
                {
                    Console.WriteLine("Неверный индекс института!");
                    return;
                }

                List<Course> crsList = institutes[instIdx].Courses;
                if (crsList.Count == 0)
                {
                    Console.WriteLine("Нет курсов!");
                    return;
                }

                Console.WriteLine("Выберите курс:");
                for (int i = 0; i < crsList.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + crsList[i].Name);
                }

                int crsIdx = Convert.ToInt32(Console.ReadLine()) - 1;

                if (crsIdx < 0 || crsIdx >= crsList.Count)
                {
                    Console.WriteLine("Неверный индекс курса!");
                    return;
                }

                List<Group> grpList = crsList[crsIdx].Groups;
                if (grpList.Count == 0)
                {
                    Console.WriteLine("Нет групп!");
                    return;
                }

                Console.WriteLine("Выберите группу:");
                for (int i = 0; i < grpList.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + grpList[i].Name);
                }

                int grpIdx = Convert.ToInt32(Console.ReadLine()) - 1;

                if (grpIdx < 0 || grpIdx >= grpList.Count)
                {
                    Console.WriteLine("Неверный индекс группы!");
                    return;
                }

                Console.Write("Введите имя студента: ");
                string name = Console.ReadLine();
                Console.Write("Введите возраст: ");
                int age = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введите ID: ");
                int id = Convert.ToInt32(Console.ReadLine());

                var stud = new Student(name, age, id);
                Console.Write("Студент отчислен? (да/нет): ");
                string input = Console.ReadLine().ToLower();
                stud.Expelled = input == "да";

                grpList[grpIdx].Students.Add(stud);
                Console.WriteLine("Студент добавлен!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено нечисловое значение!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: Введено слишком большое число!");
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Ошибка: Выбран несуществующий элемент!");
            }
        }

        static void DelStud()
        {
            Console.Write("Введите ID студента для удаления: ");

            try
            {
                int id = Convert.ToInt32(Console.ReadLine());

                for (int i = 0; i < institutes.Count; i++)
                {
                    Institute inst = institutes[i];
                    for (int j = 0; j < inst.Courses.Count; j++)
                    {
                        Course crs = inst.Courses[j];
                        for (int k = 0; k < crs.Groups.Count; k++)
                        {
                            Group grp = crs.Groups[k];
                            for (int l = 0; l < grp.Students.Count; l++)
                            {
                                if (grp.Students[l].Id == id)
                                {
                                    string name = grp.Students[l].Name;
                                    grp.Students.RemoveAt(l);
                                    Console.WriteLine("Студент " + name + " удален.");
                                    return;
                                }
                            }
                        }
                    }
                }
                Console.WriteLine("Студент не найден.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: Введено нечисловое значение ID!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: Введено слишком большое число для ID!");
            }
        }

        static void ShowAll()
        {
            Console.WriteLine("\n=== ВСЕ ДАННЫЕ ===");

            try
            {
                for (int i = 0; i < institutes.Count; i++)
                {
                    Institute inst = institutes[i];
                    Console.WriteLine("Институт: " + inst.Name);
                    for (int j = 0; j < inst.Courses.Count; j++)
                    {
                        Course crs = inst.Courses[j];
                        Console.WriteLine("  Курс: " + crs.Name);
                        for (int k = 0; k < crs.Groups.Count; k++)
                        {
                            Group grp = crs.Groups[k];
                            Console.WriteLine("    Группа: " + grp.Name);
                            for (int l = 0; l < grp.Students.Count; l++)
                            {
                                Student stud = grp.Students[l];
                                string status = stud.Expelled ? "ОТЧИСЛЕН" : "УЧИТСЯ";
                                Console.WriteLine("      " + stud.Name + ", " + stud.Age + " лет, ID: " + stud.Id + " [" + status + "]");
                            }
                        }
                    }
                }
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: Выход за границы массива при отображении данных: {ex.Message}");
            }
        }
    }

    // Остальные классы (Student, StudentReporter, Group, Course, Institute) остаются без изменений
    // ...

    class Student : IStudentInfo, IAcademicEntity
    {
        public string Name;
        public int Age;
        public int Id;
        public bool Expelled;

        public Student(string name, int age, int id)
        {
            Name = name;
            Age = age;
            Id = id;
            Expelled = false;
        }

        public string GetInfo()
        {
            return $"Студент: {Name}, Возраст: {Age}, ID: {Id}, Статус: {(Expelled ? "Отчислен" : "Учится")}";
        }

        public bool IsExpelled()
        {
            return Expelled;
        }

        public string EntityName
        {
            get { return Name; }
        }

        public int GetEntityCount()
        {
            return 1;
        }
    }

    class StudentReporter : IAcademicEntity, IReportable
    {
        private Student _student;

        public StudentReporter(Student student)
        {
            _student = student;
        }

        public string EntityName
        {
            get { return $"Reporter для {_student.Name}"; }
        }

        public int GetEntityCount()
        {
            return 1;
        }

        public void GenerateReport()
        {
            Console.WriteLine($"=== ОТЧЕТ ПО СТУДЕНТУ ===");
            Console.WriteLine($"Имя: {_student.Name}");
            Console.WriteLine($"Возраст: {_student.Age}");
            Console.WriteLine($"ID: {_student.Id}");
            Console.WriteLine($"Статус: {(_student.Expelled ? "Отчислен" : "Учится")}");
            Console.WriteLine($"Сгенерирован: {DateTime.Now}");
        }
    }

    class Group : IAcademicEntity
    {
        public string Name;
        public List<Student> Students;

        public Group(string name)
        {
            Name = name;
            Students = new List<Student>();
        }

        public string EntityName
        {
            get { return Name; }
        }

        public int GetEntityCount()
        {
            return Students.Count;
        }
    }

    class Course : IAcademicEntity
    {
        public string Name;
        public List<Group> Groups;

        public Course(string name)
        {
            Name = name;
            Groups = new List<Group>();
        }

        public string EntityName
        {
            get { return Name; }
        }

        public int GetEntityCount()
        {
            int total = 0;
            foreach (var group in Groups)
            {
                total += group.GetEntityCount();
            }
            return total;
        }
    }

    class Institute : IAcademicEntity
    {
        public string Name;
        public List<Course> Courses;

        public Institute(string name)
        {
            Name = name;
            Courses = new List<Course>();
        }

        public string EntityName
        {
            get { return Name; }
        }

        public int GetEntityCount()
        {
            int total = 0;
            foreach (var course in Courses)
            {
                total += course.GetEntityCount();
            }
            return total;
        }
    }
}