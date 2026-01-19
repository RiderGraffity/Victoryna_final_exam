using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Victoryna_final_exam
{
    internal class User
    {
       public string login { get; set; }
       public string password { get; set; }
       public string dataOfBirth { get; set; }
        public int Statistics_of_Math { get; set; } 
        public int Statistics_of_History { get; set; } 
        public int Statistics_of_Biology { get; set; } 
        public int Statistics_of_Mixed_test { get; set; }
        public int Statistics_of_Simple_Mixed_test { get; internal set; }

        public User()
        {
            login = "";
            password = "";
            dataOfBirth = "";
            Statistics_of_Math = 0;
            Statistics_of_History =    0;
            Statistics_of_Biology =    0;
            Statistics_of_Mixed_test = 0;
        }
        public User(string login, string password, string dataOfBirth)
        {
            this.login = login;
            this.password = password;
            this.dataOfBirth = dataOfBirth;
        }

        public void Show_stats()
        {
            Console.WriteLine(Statistics_of_Math);
            Console.WriteLine(Statistics_of_History);
            Console.WriteLine(Statistics_of_Biology);
        }
        public void Register(List<User> users)
        {
            while (true)
            {
                Console.WriteLine("Enter your login:");
                string loginInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(loginInput))
                {
                    Console.WriteLine("Login cannot be empty. Please try again.");
                    continue;
                }

                bool loginExists = users.Any(u => u.login == loginInput);
                if (loginExists)
                {
                    Console.WriteLine("This login is already taken. Please choose another.");
                    continue;
                }

                login = loginInput;
                break;
            }


            while (true)
            {
                Console.WriteLine("Enter your password:");
                string passwordInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(passwordInput))
                {
                    Console.WriteLine("Password cannot be empty. Please try again.");
                    continue;
                }

                password = passwordInput;
                break;
            }

            while (true)
            {
                Console.WriteLine("Enter your date of birth (e.g., 01/01/2000):");
                string dobInput = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(dobInput))
                {
                    Console.WriteLine("Date of birth cannot be empty. Please try again.");
                    continue;
                }

                dataOfBirth = dobInput;
                break;
            }

            Console.WriteLine("Registration successful! Press any key to continue...");
            Console.ReadKey();
        }

    }
}
