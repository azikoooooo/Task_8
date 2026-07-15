using System;
using System.Collections.Generic;
using System.Linq;

namespace AzerAcademySystem
{
    class Academy
    {
        public string Name { get; set; }
        public List<Group> Groups { get; } = new List<Group>();
        public List<Teacher> Teachers { get; } = new List<Teacher>();
        public List<Student> Students { get; } = new List<Student>();

        public Academy(string name)
        {
            Name = name;
        }
    }

    abstract class Person
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string Surname { get; set; }

        public virtual void ShowDetails()
        {
            Console.WriteLine($"ID: {Id} | Ad Soyad: {Name} {Surname}");
        }
    }

    class Teacher : Person
    {
        public decimal Salary { get; set; }
        public string Speciality { get; set; }
        public string GroupId { get; set; }

        public Teacher(string name, string surname, decimal salary, string speciality)
        {
            Name = name;
            Surname = surname;
            Salary = salary;
            Speciality = speciality;
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine($"Ixtisas: {Speciality} | Maas: {Salary} AZN");
        }
    }

    class Student : Person
    {
        public int Score { get; set; }
        public string Speciality { get; set; }
        public string GroupId { get; set; }

        public Student(string name, string surname, int score, string speciality, string groupId)
        {
            Name = name;
            Surname = surname;
            Score = score;
            Speciality = speciality;
            GroupId = groupId;
        }

        public override void ShowDetails()
        {
            base.ShowDetails();
            Console.WriteLine($"Bal: {Score} | Ixtisas: {Speciality}");
        }
    }

    class Group
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string TeacherId { get; set; }
        public List<Student> Students { get; set; } = new List<Student>();

        public Group(string name, string teacherId)
        {
            Name = name;
            TeacherId = teacherId;
        }
    }

    class Program
    {
        static void Main()
        {
            var academy = new Academy("Azer Academy");

            while (true)
            {
                Console.WriteLine("\n--- MENYU ---");
                Console.WriteLine("1. Muellim elave et");
                Console.WriteLine("2. Qrup yarat");
                Console.WriteLine("3. Telebe elave et");
                Console.WriteLine("4. Butun Qruplari goster");
                Console.WriteLine("5. Cixis");
                Console.Write("Seciminiz: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- Yeni Muellim ---");
                        Console.Write("Ad: "); string tName = Console.ReadLine();
                        Console.Write("Soyad: "); string tSurname = Console.ReadLine();
                        Console.Write("Maas: "); decimal tSalary = decimal.Parse(Console.ReadLine());
                        Console.Write("Ixtisas: "); string tSpec = Console.ReadLine();

                        academy.Teachers.Add(new Teacher(tName, tSurname, tSalary, tSpec));
                        Console.WriteLine("Muellim ugurla elave edildi.");
                        break;

                    case "2":
                        if (academy.Teachers.Count == 0)
                        {
                            Console.WriteLine("Xeta: Once muellim elave etmelisiniz!");
                            break;
                        }
                        Console.WriteLine("\n--- Yeni Qrup ---");
                        Console.Write("Qrup adi: "); string gName = Console.ReadLine();

                        int index = 1;
                        foreach (var teacher in academy.Teachers)
                        {
                            Console.WriteLine($"{index}. {teacher.Name} {teacher.Surname} (Ixtisas: {teacher.Speciality})");
                            index++;
                        }

                        Console.Write("Muellimin nomresini secin: ");
                        int teacherSelect = int.Parse(Console.ReadLine()) - 1;

                        var selectedTeacher = academy.Teachers[teacherSelect];
                        var newGroup = new Group(gName, selectedTeacher.Id);
                        academy.Groups.Add(newGroup);

                        selectedTeacher.GroupId = newGroup.Id;
                        Console.WriteLine("Qrup ugurla yaradildi.");
                        break;

                    case "3":
                        if (academy.Groups.Count == 0)
                        {
                            Console.WriteLine("Xeta: Once en azi bir qrup yaratmalisiniz!");
                            break;
                        }
                        Console.WriteLine("\n--- Yeni Telebe ---");
                        Console.Write("Ad: "); string sName = Console.ReadLine();
                        Console.Write("Soyad: "); string sSurname = Console.ReadLine();
                        Console.Write("Bal: "); int sScore = int.Parse(Console.ReadLine());
                        Console.Write("Ixtisas: "); string sSpec = Console.ReadLine();

                        int gIndex = 1;
                        foreach (var grp in academy.Groups)
                        {
                            Console.WriteLine($"{gIndex}. {grp.Name}");
                            gIndex++;
                        }

                        Console.Write("Qrup nomresini secin: ");
                        int groupSelect = int.Parse(Console.ReadLine()) - 1;

                        var targetGroup = academy.Groups[groupSelect];
                        var newStudent = new Student(sName, sSurname, sScore, sSpec, targetGroup.Id);

                        targetGroup.Students.Add(newStudent);
                        academy.Students.Add(newStudent);
                        Console.WriteLine("Telebe ugurla elave edildi.");
                        break;

                    case "4":
                        Console.WriteLine("\n=== AKADEMIYA QRUPLARI ===");
                        if (academy.Groups.Count == 0)
                        {
                            Console.WriteLine("Sistemde hec bir qrup yoxdur.");
                            break;
                        }

                        foreach (var grp in academy.Groups)
                        {
                            Console.WriteLine($"\nQrup: {grp.Name} (ID: {grp.Id})");

                            var assignedTeacher = academy.Teachers.FirstOrDefault(t => t.Id == grp.TeacherId);
                            if (assignedTeacher != null)
                            {
                                Console.Write("-> Rehber Muellim: ");
                                assignedTeacher.ShowDetails();
                            }
                            else
                            {
                                Console.WriteLine("-> Muellim teyin olunmayib.");
                            }

                            Console.WriteLine("-> Telebeler:");
                            if (grp.Students.Count == 0)
                            {
                                Console.WriteLine("   (Bu qrupda telebe yoxdur)");
                            }
                            else
                            {
                                foreach (var std in grp.Students)
                                {
                                    Console.Write("   * ");
                                    std.ShowDetails();
                                }
                            }
                        }
                        break;

                    case "5":
                        Console.WriteLine("Sistemden cixilir...");
                        return;

                    default:
                        Console.WriteLine("yanlis secim! Yeniden cehd edin.");
                        break;
                }
            }
        }
    }
}