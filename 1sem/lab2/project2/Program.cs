using System;
using System.Collections.Specialized;
namespace lab2
{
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
        public University() : base()
        {
            faculties = new List<Faculty>();
        }
        public University(University univ) : base(univ)
        {
            faculties = new List<Faculty>(univ.faculties);
        }
        public University(string name, string shortName, string address) : base(name, shortName, address)
        {
            faculties = new List<Faculty>();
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
            Console.WriteLine($"Updated faculty: {newFacultyName}");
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
    }
    public class Department { public string Name { get; set; } }
    public class Faculty : Organization
    {
        protected List<Department> departments;
        public Faculty() : base()
        {
            departments = new List<Department>();
        }
        public Faculty(Faculty faculty) : base(faculty)
        {
            departments = new List<Department>(faculty.departments);
        }
        public Faculty(string name, string shortName, string address) : base(name, shortName, address)
        {
            departments = new List<Department>();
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

            Department[] departments = new Department[4];
            departments[0] = new Department { Name = "Кафедра программной инженерии" };
            departments[1] = new Department { Name = "Кафедра информационных систем и технологий" };
            departments[2] = new Department { Name = "Кафедра веб-дизайна" };

            faculty1.addDepartment(departments[0]);
            faculty1.addDepartment(departments[1]);
            faculty1.addDepartment(departments[2]);
            faculty1.printInfo();
            faculty1.updDepartment(0, "Кафедра цифрового дизайна");
        }
    }
}