using System;
namespace lab2
{
    public class JobVacancy { public string Title { get; set; } }
    public class Employees 
    {
        public string Name { get; set; }
        public JobVacancy JobVacancy { get; set; }

        public Employees(string name, JobVacancy jobVacancy)
        {
            Name = name;
            JobVacancy = jobVacancy;
        }
    }
    public class Person { }
    public class Reason 
    { 
        public string Description { get; set; }
        public Reason(string description) { Description = description; }
    }
    public class JobTitle
    {
        public string jobTitle { get; set; }
        public JobTitle(string JobTitle)
        {
            jobTitle = JobTitle;
        }
    }
    public interface IStaff
    {
        List<JobVacancy> getJobVacancies();
        List<Employees> getEmployees();
        List<JobTitle> getJobTitles();
        int addJobTitle(JobTitle jobTitle);
        string printJobVacancies();
        bool delJobTitle(int num);
        int openJobVacancy(JobVacancy jobVacancy);
        bool closeJobVacancy(int num);
        Employees recruit(JobVacancy jobVacancy, Person person);
        bool dismiss(int num, Reason reason);
    }
    public class Organization
    {
        public int id { get; private set; }
        public string name { get; protected internal set; }
        public string shortName { get; protected set; }
        public string address { get; protected set; }
        public DateTime timeStamp { get; protected set; }
        public Organization() { }
        public Organization(Organization org)
        {
            id = org.id;
            name = org.name;
            shortName = org.shortName;
            address = org.address;
            timeStamp = org.timeStamp;
        }
        public Organization(string name, string shortName, string address)
        {
            this.name = name;
            this.shortName = shortName;
            this.address = address;
            this.timeStamp = DateTime.Now;
        }
        public virtual void printInfo()
        {
            Console.WriteLine($"Organization: {name}, Short Name: {shortName}, Address: {address}");
        }
    }
    public class University : Organization
    {
        protected List<Faculty> faculties;
        protected List<JobVacancy> jobVacancies;
        protected List<JobTitle> jobTitles;
        protected List<Employees> employees;
        public University() : base()
        {
            faculties = new List<Faculty>();
            jobVacancies = new List<JobVacancy>();
            jobTitles = new List<JobTitle>();
            employees = new List<Employees>();
        }
        public University(University univ) : base(univ)
        {
            faculties = new List<Faculty>(univ.faculties);
            jobVacancies = new List<JobVacancy>(univ.jobVacancies);
            jobTitles = new List<JobTitle>(univ.jobTitles);
            employees = new List<Employees>(univ.employees);
        }
        public University(string name, string shortName, string address) : base(name, shortName, address)
        {
            faculties = new List<Faculty>();
            jobVacancies = new List<JobVacancy>();
            jobTitles = new List<JobTitle>();
            employees = new List<Employees>();
        }
        public int addFaculty(Faculty faculty)
        {
            faculties.Add(faculty);
            return faculties.Count;
        }
        public bool delFaculty(int num)
        {
            if (num < 0 || num >= faculties.Count) return false;
            faculties.RemoveAt(num);
            return true;
        }
        public bool updFaculty(int num, string newFacultyName)
        {
            if (num < 0 || num >= faculties.Count) return false;
            faculties[num].name = newFacultyName;
            Console.WriteLine($"Обновленный факульетт: {newFacultyName}");
            return true;
        }
        private bool verFaculty(int num)
        {
            int[] validFaculties = { 1, 2, 3 };
            foreach (int faculty in validFaculties)
            {
                if (faculty == num)
                {
                    return true;
                }
            }
            return false;
        }
        public List<Faculty> getFaculties() { return faculties; }
        public override void printInfo()
        {
            Console.WriteLine($"University: {name}, Short Name: {shortName}, Address: {address}");
            Console.WriteLine($"Faculties's count: {faculties.Count}");
            foreach (var faculty in faculties)
            {
                Console.WriteLine($" - Faculty: {faculty.name}, Short Name: {faculty.shortName}, Address: {faculty.address}");
            }
        }
        public List<JobVacancy> getJobVacancies() { return jobVacancies; }
        public int addJobTitle(JobTitle jobTitle)
        {
            jobTitles.Add(jobTitle);
            Console.WriteLine($"added job title: {jobTitle.jobTitle}");
            return jobTitles.Count;
        }
        public bool delJobTitle(int num)
        {
            if (num < 0 || num >= jobTitles.Count) return false;
            jobTitles.RemoveAt(num);
            Console.WriteLine("Job title deleted.");
            return true;
        }
        public int openJobVacancy(JobVacancy jobVacancy)
        {
            jobVacancies.Add(jobVacancy);
            Console.WriteLine($"Открыта вакансия: {jobVacancy.Title}");
            return jobVacancies.Count;
        }
        public bool closeJobVacancy(int num)
        {
            if (num < 0 || num >= jobVacancies.Count) return false;
            Console.WriteLine($"Закрыта вакансия: {jobVacancies[num].Title}");
            jobVacancies.RemoveAt(num);
            return true;
        }
        public Employees recruit(JobVacancy jobVacancy, Person person, string emplName)
        {
            Employees newEmployee = new Employees(emplName, jobVacancy);
            employees.Add(newEmployee);
            Console.WriteLine($"{emplName} нанимается на {jobVacancy.Title}");
            return newEmployee;
        }
        public bool dismiss(int num, Reason reason, JobVacancy jobVacancy, string emplName)
        {

            if (num < 0 || num >= employees.Count) return false;
            Employees newEmployee = new Employees(emplName, jobVacancy);
            employees.RemoveAt(num);
            Console.WriteLine($"Сотрудник {emplName} уволен(а) по причине: {reason.Description}");
            return true;
        }
    }
    public class Department { public string Name { get; set; } }
    public class Faculty : Organization
    {
        protected List<Department> departments;
        protected List<JobVacancy> jobVacancies;
        protected List<JobTitle> jobTitles;
        protected List<Employees> employees;
        public Faculty() : base()
        {
            departments = new List<Department>();
            jobVacancies = new List<JobVacancy>();
            jobTitles = new List<JobTitle>();
            employees = new List<Employees>();
        }
        public Faculty(Faculty faculty) : base(faculty)
        {
            departments = new List<Department>(faculty.departments);
            jobVacancies = new List<JobVacancy>(faculty.jobVacancies);
            jobTitles = new List<JobTitle>(faculty.jobTitles);
            employees = new List<Employees>(faculty.employees);
        }
        public Faculty(string name, string shortName, string address) : base(name, shortName, address)
        {
            departments = new List<Department>();
            jobVacancies = new List<JobVacancy>();
            jobTitles = new List<JobTitle>();
            employees = new List<Employees>();
        }
        public int addDepartment(Department dep)
        {
            departments.Add(dep);
            return departments.Count;
        }
        public bool delDepartment(int num)
        {
            if (num < 0 || num >= departments.Count) return false;
            departments.RemoveAt(num);
            return true;
        }
        public bool updDepartment(int num, string newDepartmentName)
        {
            if (num < 0 || num >= departments.Count) return false;
            departments[num].Name = newDepartmentName;
            Console.WriteLine($"Обновленнвя кафедра: {newDepartmentName}");
            return true;
        }
        private bool verDepartment(int num)
        {
            int[] validDepartments = { 1, 2, 3 };
            foreach (int department in validDepartments)
            {
                if (department == num)
                {
                    return true;
                }
            }
            return false;
        }
        public List<Department> getDepartment() { return departments; }
        public override void printInfo()
        {
            Console.WriteLine($"Faculty: {name}, Short Name: {shortName}, Address: {address}");
            Console.WriteLine($"Departments count: {departments.Count}");
            foreach (var department in departments)
            {
                Console.WriteLine($" - Department: {department.Name}");
            }
        }
        public List<JobVacancy> getJobVacancies() { return jobVacancies; }
        public int addJobTitle(JobTitle jobTitle)
        {
            jobTitles.Add(jobTitle);
            Console.WriteLine($"Job title '{jobTitle.jobTitle}' added to faculty.");
            return 1;
        }
        public bool delJobTitle(int num)
        {
            if (num < 0 || num >= jobTitles.Count) return false;
            jobTitles.RemoveAt(num);
            Console.WriteLine("Job title deleted from faculty.");
            return true;
        }
        public int openJobVacancy(JobVacancy jobVacancy)
        {
            jobVacancies.Add(jobVacancy);
            Console.WriteLine($"Вакансия '{jobVacancy.Title}' открыта на факультете.");
            return jobVacancies.Count;
        }
        public bool closeJobVacancy(int num)
        {
            if (num < 0 || num >= jobVacancies.Count) return false;
            Console.WriteLine($"Вакансия '{jobVacancies[num].Title}' закрыта на факультете.");
            jobVacancies.RemoveAt(num);
            return true;
        }
        public Employees recruit(JobVacancy jobVacancy, string emplName)
        {
            Employees newEmployee = new Employees(emplName, jobVacancy);
            employees.Add(newEmployee);
            Console.WriteLine($"{emplName} нанимается на {jobVacancy.Title}");
            return newEmployee;
        }
        public bool dismiss(int num, Reason reason, JobVacancy jobVacancy, string emplName)
        {

            if (num < 0 || num >= employees.Count) return false;
            Employees newEmployee = new Employees(emplName, jobVacancy);
            employees.RemoveAt(num);
            Console.WriteLine($"Сотрудник {emplName} уволен(а) по причине: {reason.Description}");
            return true;
        }
    }
    public static class Program
    {
        public static void Main()
        {
            University university = new University("Белорусский государственный технологический университет", "БГТУ", "Свердлова, 13а");

            Faculty faculty1 = new Faculty("Факультет информационных технологий", "ФИТ", "Свердлова, 13а");
            Faculty faculty2 = new Faculty("Инженерно-экономический факультет", "ИЭФ", "Свердлова, 13а");
            Faculty faculty3 = new Faculty("Факультет Химической технологии и техники", "ХТиТ", "Свердлова, 13а");

            university.addFaculty(faculty1);
            university.addFaculty(faculty2);
            university.addFaculty(faculty3);
            university.printInfo();
            university.updFaculty(1, "Лесо-хозяйственный факультет");

            Department[] departments = new Department[4];
            departments[0] = new Department { Name = "Кафедра программной инженерии" };
            departments[1] = new Department { Name = "Кафедра информационных систем и технологий" };
            departments[2] = new Department { Name = "Кафедра веб-дизайна" };

            faculty1.addDepartment(departments[0]);
            faculty1.addDepartment(departments[1]);
            faculty1.addDepartment(departments[2]);
            faculty1.printInfo();
            faculty1.updDepartment(0, "Кафедра цифрового дизайна");

            JobVacancy[] jobs = new JobVacancy[5];
            jobs[0] = new JobVacancy { Title = "лектор" };
            jobs[1] = new JobVacancy { Title = "Ассистент лектора" };
            jobs[2] = new JobVacancy { Title = "Декан" };
            jobs[3] = new JobVacancy { Title = "Лаборант" };

            university.openJobVacancy(jobs[1]);
            university.closeJobVacancy(0);

            Person newPerson = new Person();
            university.recruit(jobs[3], newPerson, "Ульяна Дужик");

            Reason reason = new Reason("Плохо проверяет лабораторные работы");
            university.dismiss(0, reason, jobs[3], "Ульяна Дужик");

            faculty2.openJobVacancy(jobs[1]);
            faculty2.closeJobVacancy(0);
        }
    }
}