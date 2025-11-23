using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS4
{
   public class StudentException : Exception
    {
        public StudentException(string message) : base(message) { }
    }
    internal class Student
    {
        private string surname;
        private string name;
        private string patronymic;
        private string group;
        private int age;

        public int[] Programming;
        public int[] Admin;
        public int[] Design;
        public string Surname
        {
            get => surname;

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new StudentException("Surname can`t be empty");
                surname = value;
            }
        }
        public string Name
        {
            get => name;

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new StudentException("Name can`t be empty");
                name = value;
            }
        }

        public string Patronymic
        {
            get => patronymic;

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new StudentException("Patronymic can`t be empty");
                patronymic = value;
            }
        }

        public string Group
        {
            get => group;
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new StudentException("Group can`t be empty");
                group = value;
            }
        }
        public int Age
        {
            get => age;
            set
            {
                if (value < 14 || value > 80)
                    throw new StudentException("Group can`t be empty");
                age = value;
            }
        }

        public Student(string surname, string name, string patr, string group, int age)
        {
            Surname = surname;
            Name = name;
            Patronymic = patr;
            Group = group;
            Age = age;

            Programming = new int[0];
            Admin = new int[0];
            Design = new int[0];
        }
        public void AddMarks(ref int[] subject, int[] newMarks)
        {
            int oldLen = subject.Length;
            int newLen = oldLen + newMarks.Length;

            int[] temp = new int[newLen];

            for (int i = 0; i < oldLen; i++)
                temp[i] = subject[i];

            for (int i = 0; i < newMarks.Length; i++)
            {
                if (newMarks[i] < 1 || newMarks[i] > 12)
                    throw new StudentException("Mark must be 1-12");
                temp[oldLen + i] = newMarks[i];
            }

            subject = temp;
        }
        public double Average(int[] subject)
        {
            if (subject.Length == 0)
                return 0;

            int sum = 0;
            for (int i = 0; i < subject.Length; i++)
            {
                sum += subject[i];
            }

            return (double)sum / subject.Length;
        }

        public void Print()
        {
            Console.WriteLine("||| Student Info |||");
            Console.WriteLine($"{Surname} {Name} {Patronymic}");
            Console.WriteLine($"Group: {Group}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine("Grades:");

            Console.Write("Programming: ");
            PrintArray(Programming);

            Console.Write("Admin: ");
            PrintArray(Admin);

            Console.Write("Design: ");
            PrintArray(Design);
            Console.WriteLine();
        }

        private void PrintArray(int[] arr)
        {
            if (arr.Length == 0)
            {
                Console.WriteLine("There are no marks");
                return;
            }
            for (int i = 0; i < arr.Length; i++)
                Console.WriteLine(arr[i] + " ");
            Console.WriteLine();
        }
    }
}
