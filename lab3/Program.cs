using System;
using System.Collections.Generic;
using StudentsAndUniversity;
using DataAccess;

namespace DataAccess
{
    class StudentsRepository
    {
        public string filePath;

        public StudentsRepository(string filePath)
        {
            this.filePath = filePath;
        }
        public void Save(List<Student> students)
        {
            using (StreamWriter sw = new StreamWriter(filePath,  append: true))
            {
                foreach (var s in students)
                {
                    sw.WriteLine($"{s.Name};{s.Surname};{s.Age};{s.AverageScore}");
                }
            }
        }
        public List<Student> Load()
        {
            List<Student> students = new List<Student>();

            if (!File.Exists(filePath))
                return students;

            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] p = line.Split(';');
                    students.Add(new Student(p[0], p[1], int.Parse(p[2]), double.Parse(p[3])));
                }
            }
            return students;
        }
    }
}


namespace StudentsAndUniversity
{
    class Student {
        private string name;
        private string surname;
        private int age;
        private double average_score;
        public Student(string name, string surname, int age, double average_score)
        {
            this.name = name;
            this.surname = surname;
            this.age = age;
            this.average_score = average_score;
        }

        public string Name
        {
            get {return name;}
            set {name = value;}
        }

        public string Surname{
            get {return surname;}
            set {surname = value;}
        }

        public int Age{
            get {return age;}
            set {age = value;}
        }

        public double AverageScore{
            get {return average_score;}
            set {average_score = value;}
        }
                                                                                                                                         
           public override string ToString()
        {
            return $"{name} {surname}, {age} лет, средний балл: {average_score:F2}";
        }
    }
        
    
    class University{
        private List<Student> students = new List<Student>();        

        public void AddStudent(Student student)
        {
            this.students.Add(student);
        }

        public void ShowStudents()
        {
            foreach (var student in students)
            {
                Console.WriteLine(student.ToString());
            }
        }

        public void RemoveStudent(Student student)
        {
            foreach (Student s in students)
            {
                if (s.Name == student.Name && s.Surname == student.Surname && s.Age == student.Age && s.AverageScore == student.AverageScore)
                {
                    students.Remove(s);
                    break;
                }
            }
        }
        public List<Student> GetStudents()
        {
            return students;
        }
    }

    class Program
    {       
        static void Main()
        {   
            string filePath = "D:/projects_C#/3semestr/lab3/list_students.txt";
            StudentsRepository repository = new StudentsRepository(filePath);

            Student student1 = new Student("Иван", "Иванов", 20, 4.5);
            Student student2 = new Student("Петр", "Петров", 21, 4.0);
            Student student3 = new Student("Петр", "Петров", 21, 4.0);
            Student student4 = new Student("Сергей", "Сергеев", 19, 4.8);

            University university = new University();
            university.AddStudent(student1);
            university.AddStudent(student2);
            university.AddStudent(student3);
            university.AddStudent(student4);
            Console.WriteLine("\n После добавления студента:");
            university.ShowStudents();

            university.RemoveStudent(student1);
            Console.WriteLine("\n После удаления студента:");
            university.ShowStudents();

            Console.WriteLine("\n Было в репозитории:");
            foreach (Student s in repository.Load()){
                Console.WriteLine(s);
            }
            repository.Save(university.GetStudents());
            Console.WriteLine("\n Стало в репозитории:");
            foreach (Student s in repository.Load()){
                Console.WriteLine(s);
            }

        

            
        }
    }
}

