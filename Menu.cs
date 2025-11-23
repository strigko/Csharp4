namespace CS4
{
    internal class Menu
    {
        public static Student[] students = new Student[0];
        public static void Run()
        {
            while (true)
            {
                Console.WriteLine("1 — Add student");
                Console.WriteLine("2 — Delete student");
                Console.WriteLine("3 — Show all students");
                Console.WriteLine("4 — Add marks");
                Console.WriteLine("5 — Exit");

                string choice = Console.ReadLine();

                try
                {
                    if (choice == "1")
                    {
                        Console.Write("Surname: ");
                        string s = Console.ReadLine();

                        Console.Write("Name: ");
                        string n = Console.ReadLine();

                        Console.Write("Patronymic: ");
                        string p = Console.ReadLine();

                        Console.Write("Group: ");
                        string g = Console.ReadLine();

                        Console.Write("Age: ");
                        int a = int.Parse(Console.ReadLine());

                        Student[] temp = new Student[students.Length + 1];
                        for (int i = 0; i < students.Length; i++)
                            temp[i] = students[i];

                        temp[students.Length] = new Student(s, n, p, g, a);
                        students = temp;

                        Console.WriteLine("Added succesfully");
                    }

                    else if (choice == "2")
                    {
                        Console.WriteLine("Enter surname to del: ");
                        string del = Console.ReadLine();

                        int count = 0;
                        for (int i = 0; i < students.Length; i++)
                            if (students[i].Surname != del)
                                count++;

                        Student[] newArr = new Student[count];
                        int idx = 0;

                        for (int i = 0; i < students.Length; i++)
                            if (students[i].Surname != del)
                                newArr[idx++] = students[i];

                        students = newArr;
                        Console.WriteLine("Deleted successfully");
                    }
                    else if (choice == "3")
                    {
                        if (students.Length == 0)
                            Console.WriteLine("There are no students");
                        else
                        {
                            for (int i = 0; i < students.Length; i++)
                                students[i].Print();
                        }
                    }
                    else if (choice == "4")
                    {
                        Console.WriteLine("Enter student`s surname: ");
                        string s = Console.ReadLine();

                        Student target = null;
                        for (int i = 0; i < students.Length; i++)
                            if (students[i].Surname == s)
                                target = students[i];

                        if (target == null)
                        {
                            Console.WriteLine("Not found");
                            continue;
                        }

                        Console.WriteLine("1 - Programming");
                        Console.WriteLine("2 - Admin");
                        Console.WriteLine("3 - Design");

                        string sub = Console.ReadLine();

                        Console.WriteLine("Enter marks separately by space: ");
                        string[] parts = Console.ReadLine().Split();
                        int[] marks = new int[parts.Length];

                        for (int i = 0; i < parts.Length; i++)
                            marks[i] = int.Parse(parts[i]);

                        if (sub == "1") target.AddMarks(ref target.Programming, marks);
                        if (sub == "2") target.AddMarks(ref target.Admin, marks);
                        if (sub == "3") target.AddMarks(ref target.Design, marks);

                        Console.WriteLine("Marks added successfully");
                    }
                    else if (choice == "5")
                        break;
                }
                catch (StudentException e)
                {
                    Console.WriteLine("Student error: " + e.Message);
                }
                catch (Exception e) {
                    Console.WriteLine("Error: " + e.Message);
                }
            }
        }
    }
}
