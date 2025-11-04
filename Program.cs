using System.Diagnostics.CodeAnalysis;

namespace ConsoleApp10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Custom custom = new Custom();

        repeat:
            Console.WriteLine("Student Management");
            Console.WriteLine("1. Yeni telebe elave et");
            Console.WriteLine("2. Telebe sil");
            Console.WriteLine("3. Telebeye qiymet elave et");
            Console.WriteLine("4. Butun telebeleri goster");
            Console.WriteLine("5. Cixis");
            Console.Write("Reqem daxil ele ver emeliyyat icra olsunsun: ");

            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    custom.AddStudent();
                    break;
                case 2:
                    custom.DeleteStudent();
                    break;
                case 4:
                    custom.ShowAllStudents();
                    break;
                case 5:
                    return;
            }

            goto repeat;
        }
    }
    public class Student
    {
        public int Id;
        public string Name;
        public string Surname;
        public int[] Gradies;

        public Student(int id, string name, string surname)
        {
            Id = id;
            Name = name;
            Surname = surname;
            Gradies = new int[0];
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Id:{Id},Name:{Name},Surname{Surname}, Ortalama {GetAverage()}");
        }
        public double GetAverage()
        {
            if (Gradies.Length == 0)
                return 0;
            int sum = 0;
            for (int i = 0; i < Gradies.Length; i++)
            {
                sum += Gradies[i];
            }
            return sum / Gradies.Length;
        }

    }
    public class Custom
    {
        Student[] students = new Student[0];

        public void AddStudent()
        {
            Student[] newArray = new Student[students.Length + 1];
            for (int i = 0; i < students.Length; i++)
            {
                newArray[i] = students[i];
            }
            string name = Console.ReadLine();
            string surname = Console.ReadLine();
            int id = students.Length + 1;
            newArray[students.Length] = new Student(id, name, surname);
            students = newArray;
        }
        public void DeleteStudent()
        {
            int id = Convert.ToInt32(Console.ReadLine());
            Student[] newArray = new Student[students.Length - 1];
            int index = 0;
            for (int i = 0; i < students.Length; i++)
                if (students[i].Id != id)
                    newArray[index++] = students[i];
            students = newArray;
        }
        public void ShowAllStudents()
        {
            for (int i = 0; i < students.Length; i++)
                students[i].ShowInfo();
        }

    }
}
    
    

