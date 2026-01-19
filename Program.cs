namespace Victoryna_final_exam
{
    internal class Program
    {
        static void PrintTable()
        {
            Console.WriteLine(@"
1) Registration
2) Login
3) Exit
4)Admin");
        }

        static void PrintTable2()
        {
            Console.WriteLine(@"
1) History
2) Biology
3) Math
4) See your last results
5) Change your account
6) Mixed test
7) Logout
");
        }



        static void Main(string[] args)
        {
            Admin admin = new Admin();

            List<User> users = new List<User>();
            Console.WriteLine("===========Test===========");
            while (true)
            {
                PrintTable();
                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Please enter a valid number!");
                    Console.ReadKey(); 
                    Console.Clear();  
                    continue;
                }



                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        User user = new User();
                        user.Register(users);
                        users.Add(user);
                        Console.WriteLine("Registration completed!");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(); 
                        Console.Clear();   
                        break;

                    case 2:
                        Console.Clear();
                        Console.WriteLine("Enter your login:");
                        string login = Console.ReadLine();
                        Console.WriteLine("Enter your password:");
                        string password = Console.ReadLine();
                        bool loggedIn = false;

                        foreach (var u in users)
                        {
                            if (u.login == login && u.password == password)
                            {
                                loggedIn = true;
                                Console.WriteLine("Login successful!");
                                Console.WriteLine("Press any key to continue...");
                                Console.ReadKey(); 
                                Console.Clear();
                                bool inAccount = true;
                                while (inAccount)
                                {
                                    PrintTable2();
                                    int subjectChoice;
                                    if (!int.TryParse(Console.ReadLine(), out subjectChoice))
                                    {
                                        Console.WriteLine("Invalid input!");
                                        Console.ReadKey();
                                        Console.Clear();
                                        continue;
                                    }

                                    if (subjectChoice == 1)
                                        History.StartTest(u, users);
                                    else if (subjectChoice == 2)
                                        Biology.StartTest(u, users);
                                    else if (subjectChoice == 3)
                                        Math.StartTest(u, users);
                                    else if (subjectChoice == 4)
                                        u.Show_stats();
                                    else if (subjectChoice == 5)
                                        u.Register(users);
                                    else if (subjectChoice == 6)
                                        Simple_MIxsed_test.StartTest(u, users);
                                    else if (subjectChoice == 7)
                                    {
                                        Console.WriteLine("Logging out...");
                                        Console.ReadKey();
                                        Console.Clear();
                                        inAccount = false; 
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid subject choice.");
                                        Console.ReadKey();
                                        Console.Clear();
                                    }
                                }

                            }
                        }

                        if (!loggedIn)
                        {
                            Console.WriteLine("Invalid login or password.");
                            Console.ReadKey(); 
                            Console.Clear();
                        }
                        break;

                    case 3:
                        Console.WriteLine("Exiting the program.");
                        Console.ReadKey(); 
                        return; 

                    case 4:
                        admin.AdminMenu();
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.ReadKey(); 
                        Console.Clear();
                        break;
                }
            }
        }
    
    }
}
