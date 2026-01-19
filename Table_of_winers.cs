using System;
using System.Collections.Generic;
using System.Linq;

namespace Victoryna_final_exam
{
    internal class Table_of_winers
    {
        public static void ShowWinners(List<User> users)
        {
            if (users == null || users.Count == 0)
            {
                Console.WriteLine("No users available.");
                return;
            }

            var rankedUsers = users.Select(u => new
            {
                User = u,
                TotalScore = u.Statistics_of_Math +
                             u.Statistics_of_History +
                             u.Statistics_of_Biology +
                             u.Statistics_of_Mixed_test +
                             u.Statistics_of_Simple_Mixed_test
            })
            .OrderByDescending(u => u.TotalScore)
            .ToList();

            Console.WriteLine("=== Winners Table ===");
            Console.WriteLine("{0,-15} | {1,5} | {2,5} | {3,5} | {4,5} | {5,5} | {6,6}",
                "Login", "Math", "Hist", "Bio", "Mixed", "S.Mixed", "Total");
            Console.WriteLine(new string('-', 60));

            foreach (var u in rankedUsers)
            {
                Console.WriteLine("{0,-15} | {1,5} | {2,5} | {3,5} | {4,5} | {5,5} | {6,6}",
                    u.User.login,
                    u.User.Statistics_of_Math,
                    u.User.Statistics_of_History,
                    u.User.Statistics_of_Biology,
                    u.User.Statistics_of_Mixed_test,
                    u.User.Statistics_of_Simple_Mixed_test,
                    u.TotalScore
                    );
            }
        }
    }
}
