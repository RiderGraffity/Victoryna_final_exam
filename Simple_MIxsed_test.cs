using System;
using System.Collections.Generic;

namespace Victoryna_final_exam
{
    internal class Simple_MIxsed_test
    {
        public static List<Question> Questions = new List<Question>
        {
            new Question(
                "In which year did World War I begin?",
                new List<string> { "1912", "1914", "1918" },
                2),

            new Question(
                "What is 10 / 2?",
                new List<string> { "3", "5", "8" },
                2),

            new Question(
                "Which gas do plants absorb during photosynthesis?",
                new List<string> { "Oxygen", "Nitrogen", "Carbon dioxide" },
                3),

            new Question(
                "What is 7 * 6?",
                new List<string> { "42", "36", "48" },
                1)
        };

        public static void StartTest(User u, List<User> users)
        {
            int score = 0;

            Console.WriteLine("Mixed test started!\n");

            foreach (var q in Questions)
            {
                Console.WriteLine(q.Text);
                for (int i = 0; i < 3; i++)
                    Console.WriteLine($"{i + 1}) {q.Options[i]}");

                Console.Write("Your answer: ");
                int answer;
                while (!int.TryParse(Console.ReadLine(), out answer) || answer < 1 || answer > 3)
                    Console.Write("Enter 1, 2 or 3: ");

                if (answer == q.CorrectAnswer)
                    score++;

                Console.WriteLine();
            }

            Console.WriteLine($"Your score: {score} / {Questions.Count}");
            u.Statistics_of_Simple_Mixed_test = score;
            Table_of_winers.ShowWinners(users);
        }
    }
}
