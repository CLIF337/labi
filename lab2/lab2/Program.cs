using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1_variant_cadry
{
    
    abstract class Personnel
    {
        private string fullName;
        private int salary;
        private string position;
        private string department;

        public Personnel(string fullName, int salary, string position, string department)
        {
            this.fullName = fullName;
            this.salary = salary;
            this.position = position;
            this.department = department;
        }

        public string FullName
        {
            get { return this.fullName; }
            set { this.fullName = value; }
        }

        public int Salary
        {
            get { return this.salary; }
            set
            {
                if (value > 0) 
                {
                    this.salary = value;
                }
            }
        }

        public string Position
        {
            get { return this.position; }
            set { this.position = value; }
        }

        public string Department
        {
            get { return this.department; }
            set { this.department = value; }
        }

        public virtual void Display()
        {
            Console.WriteLine($"Сотрудник: {fullName}, Должность: {position}, Отдел: {department}, Зарплата: {salary} руб.");
        }
    }

    
    class Worker : Personnel
    {
        private int workExperience; 

        public Worker(string fullName, int salary, string position, string department, int workExperience)
            : base(fullName, salary, position, department)
        {
            this.workExperience = workExperience;
        }

        public int WorkExperience
        {
            get { return this.workExperience; }
            set
            {
                if (value >= 0) 
                    this.workExperience = value;
            }
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Стаж: {workExperience} лет");
        }
    }

    class Engineer : Worker
    {
        private string educationLevel;
        private string specialization;
        private int projectCount;

        public Engineer(string fullName, int salary, string position, string department,
                       string educationLevel, string specialization, int projectCount)
            : base(fullName, salary, position, department, 0) 
        {
            this.educationLevel = educationLevel;
            this.specialization = specialization;
            this.projectCount = projectCount;
        }

        public string EducationLevel
        {
            get { return educationLevel; }
            set { educationLevel = value; }
        }

        public string Specialization
        {
            get { return specialization; }
            set { specialization = value; }
        }

        public int ProjectCount
        {
            get { return projectCount; }
            set
            {
                if (value >= 0)
                    projectCount = value;
            }
        }

        public override void Display()
        {
            Console.Write($"Инженер: {FullName}, Должность: {Position}, Отдел: {Department}, ");
            Console.Write($"Зарплата: {Salary} руб., Образование: {educationLevel}, ");
            Console.WriteLine($"Специализация: {specialization}, Проектов: {projectCount}");
        }
    }

    class Administration : Personnel
    {
        private string managementLevel;
        private string responsibilityArea;

        public Administration(string fullName, int salary, string position, string department,
                             string managementLevel, string responsibilityArea)
            : base(fullName, salary, position, department)
        {
            this.managementLevel = managementLevel;
            this.responsibilityArea = responsibilityArea;
        }

        public string ManagementLevel
        {
            get { return managementLevel; }
            set { managementLevel = value; }
        }

        public string ResponsibilityArea
        {
            get { return responsibilityArea; }
            set { responsibilityArea = value; }
        }

        public override void Display()
        {
            Console.Write($"Администрация: {FullName}, Должность: {Position}, Отдел: {Department}, ");
            Console.Write($"Зарплата: {Salary} руб., Уровень управления: {managementLevel}, ");
            Console.WriteLine($"Область ответственности: {responsibilityArea}");
        }
    }
    class Programm
    {
        static void Main()
        {
            Worker worker = new Worker("Петров Сергей Иванович", 35000, "Слесарь", "Цех №2", 3);
            Engineer engineer = new Engineer("Иванов Петр Сидорович", 45000, "Инженер-конструктор", "Цех №1", "Высшее", "Машиностроение", 5);
            Administration admin = new Administration("Смирнова Анна Владимировна", 55000, "Начальник отдела", "Отдел кадров", "MBA", "Стратегическое управление");

            worker.Display();
            engineer.Display();
            admin.Display();

            Console.ReadKey();
        }
    }
}