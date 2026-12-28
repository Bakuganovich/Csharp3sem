using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace StudentsAndUniversity
{
    // 1, 3. Класс Person с авто-инкрементным персональным номером
    public class Person
    {
        private static int _nextPersonalNumber = 1;

        private readonly int _personalNumber;
        private string _name;
        private string _surname;
        private DateTime _dateOfBirth;

        public Person(string name, string surname, DateTime dateOfBirth)
        {
            _personalNumber = _nextPersonalNumber++;
            Name = name;
            Surname = surname;
            DateOfBirth = dateOfBirth;

            // 2. Автоматически регистрируем в статическом хранилище
            PeopleRegistry.Register(this);
        }

        public int PersonalNumber => _personalNumber;

        public string Name
        {
            get => _name;
            set => _name = value ?? throw new ArgumentNullException(nameof(value));
        }

        public string Surname
        {
            get => _surname;
            set => _surname = value ?? throw new ArgumentNullException(nameof(value));
        }

        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentException("Дата рождения не может быть в будущем.");
                _dateOfBirth = value;
            }
        }

        public string FullName => $"{Surname} {Name}";

        // Возраст вычисляется из даты рождения
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                int age = today.Year - _dateOfBirth.Year;
                if (_dateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public override string ToString()
            => $"#{_personalNumber} {FullName}, {_dateOfBirth:dd.MM.yyyy} ({Age} лет)";
    }

    // 2. Статический класс-реестр всех людей
    public static class PeopleRegistry
    {
        private static readonly Dictionary<int, Person> _people = new Dictionary<int, Person>();
        private static readonly object _lock = new object();

        public static void Register(Person person)
        {
            if (person == null) throw new ArgumentNullException(nameof(person));
            lock (_lock)
            {
                _people[person.PersonalNumber] = person;
            }
        }

        public static Person GetByPersonalNumber(int personalNumber)
        {
            lock (_lock)
            {
                return _people.TryGetValue(personalNumber, out var p) ? p : null;
            }
        }

        public static bool TryGetByPersonalNumber(int personalNumber, out Person person)
        {
            lock (_lock)
            {
                return _people.TryGetValue(personalNumber, out person);
            }
        }

        public static IReadOnlyCollection<Person> All
        {
            get { lock (_lock) return _people.Values.ToList(); }
        }

        public static int Count
        {
            get { lock (_lock) return _people.Count; }
        }
    }

    // 4. Студент наследуется от Person
    public class Student : Person
    {
        private double _averageScore;

        public Student(string name, string surname, DateTime dateOfBirth, double averageScore)
            : base(name, surname, dateOfBirth)
        {
            AverageScore = averageScore;
        }

        // Номер зачётки присваивается Университетом (см. University)
        // Может повторяться в разных университетах — не глобально уникален.
        public int RecordBookNumber { get; internal set; }

        public double AverageScore
        {
            get => _averageScore;
            set
            {
                if (value < 0 || value > 10)
                    throw new ArgumentOutOfRangeException(nameof(value), "Средний балл должен быть от 0 до 10.");
                _averageScore = value;
            }
        }

        public override string ToString()
            => $"{base.ToString()}, зачётка: {RecordBookNumber}, средний балл: {_averageScore:F2}";
    }

    // 5. Университет
    public class University
    {
        private readonly List<Student> _students = new List<Student>();
        private int _nextRecordBookNumber;
        private readonly object _lock = new object();

        public string Name { get; }

        // startRecordBook — начальный номер зачёток этого университета
        public University(string name, int startRecordBook = 100000)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            _nextRecordBookNumber = startRecordBook;
        }

        // 5a. Автоматическое присвоение номера зачётки при добавлении
        public void AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            lock (_lock)
            {
                student.RecordBookNumber = _nextRecordBookNumber++;
                _students.Add(student);
            }
        }

        public void ShowStudents()
        {
            foreach (var student in _students)
                Console.WriteLine(student);
        }

        public List<Student> GetStudents()
        {
            lock (_lock) return new List<Student>(_students);
        }

        // 5b. Поиск/взаимодействие по личному номеру
        public Student FindByPersonalNumber(int personalNumber)
        {
            lock (_lock)
                return _students.FirstOrDefault(s => s.PersonalNumber == personalNumber);
        }

        // 5b. Поиск по номеру зачётки
        public Student FindByRecordBookNumber(int recordBookNumber)
        {
            lock (_lock)
                return _students.FirstOrDefault(s => s.RecordBookNumber == recordBookNumber);
        }

        public bool RemoveByPersonalNumber(int personalNumber)
        {
            lock (_lock)
            {
                var s = _students.FirstOrDefault(x => x.PersonalNumber == personalNumber);
                return s != null && _students.Remove(s);
            }
        }

        public bool RemoveByRecordBookNumber(int recordBookNumber)
        {
            lock (_lock)
            {
                var s = _students.FirstOrDefault(x => x.RecordBookNumber == recordBookNumber);
                return s != null && _students.Remove(s);
            }
        }

        // Удаление по объекту (сохраняем старое поведение)
        public void RemoveStudent(Student student)
        {
            lock (_lock) _students.Remove(student);
        }
    }
}

namespace DataAccess
{
    using StudentsAndUniversity;

    public class StudentsRepository
    {
        public string FilePath { get; }

        public StudentsRepository(string filePath)
        {
            FilePath = filePath;
        }

        public void Save(List<Student> students)
        {
            using (var sw = new StreamWriter(FilePath, append: true))
            {
                foreach (var s in students)
                {
                    sw.WriteLine($"{s.Name};{s.Surname};{s.DateOfBirth:yyyy-MM-dd};{s.AverageScore.ToString(CultureInfo.InvariantCulture)}");
                }
            }
        }

        public List<Student> Load()
        {
            var students = new List<Student>();
            if (!File.Exists(FilePath)) return students;

            using (var sr = new StreamReader(FilePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var p = line.Split(';');
                    if (p.Length < 4) continue;

                    // Поддержка нового (ДатаРождения) и старого (Возраст) форматов
                    DateTime dob;
                    if (!DateTime.TryParseExact(p[2], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                                DateTimeStyles.None, out dob))
                    {
                        // Backward compatibility: возраст -> примерная дата рождения
                        if (int.TryParse(p[2], out int age))
                            dob = DateTime.Today.AddYears(-age);
                        else
                            continue;
                    }

                    double score = double.Parse(p[3], CultureInfo.InvariantCulture);
                    students.Add(new Student(p[0], p[1], dob, score));
                }
            }
            return students;
        }
    }
}

namespace StudentsAndUniversity
{
    using DataAccess;  
    class Program
    {
        static void Main()
        {
            string filePath = "D:/projects_C#/3semestr/lab3/list_students.txt";
            var repository = new StudentsRepository(filePath);

            var student1 = new Student("Иван", "Иванов", new DateTime(2004, 3, 15), 4.5);
            var student2 = new Student("Петр", "Петров", new DateTime(2003, 7, 2), 4.0);
            var student3 = new Student("Петр", "Петров", new DateTime(2003, 7, 2), 4.0);
            var student4 = new Student("Сергей", "Сергеев", new DateTime(2005, 11, 20), 4.8);

            var university = new University("МГУ", startRecordBook: 100000);
            university.AddStudent(student1);
            university.AddStudent(student2);
            university.AddStudent(student3);
            university.AddStudent(student4);

            Console.WriteLine("\nПосле добавления студентов:");
            university.ShowStudents();

            Console.WriteLine("\nПоиск по личному номеру 2:");
            Console.WriteLine(PeopleRegistry.GetByPersonalNumber(2)?.ToString() ?? "не найден");

            Console.WriteLine("\nПоиск по номеру зачётки 100001:");
            var byRb = university.FindByRecordBookNumber(100001);
            Console.WriteLine(byRb?.ToString() ?? "не найден");

            Console.WriteLine("\nУдаление студента с личным номером 1:");
            university.RemoveByPersonalNumber(1);
            university.ShowStudents();

            Console.WriteLine("\nБыло в репозитории:");
            foreach (var s in repository.Load()) Console.WriteLine(s);

            repository.Save(university.GetStudents());

            Console.WriteLine("\nСтало в репозитории:");
            foreach (var s in repository.Load()) Console.WriteLine(s);

            Console.WriteLine($"\nВсего людей в реестре: {PeopleRegistry.Count}");
        }
    }
}
