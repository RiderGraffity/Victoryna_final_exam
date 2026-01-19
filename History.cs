using System;
using System.Collections.Generic;

namespace Victoryna_final_exam
{
    internal class History
    {
        public static List<Question> Questions = new List<Question>
        {
            new Question(
                "In which year did World War II begin?",
                new List<string> { "1937", "1939", "1941" },
                2),

            new Question(
                "Who was the first President of the USA?",
                new List<string> { "Abraham Lincoln", "George Washington", "Thomas Jefferson" },
                2),

            new Question(
                "Which ancient civilization built the pyramids?",
                new List<string> { "Romans", "Greeks", "Egyptians" },
                3)
        };

        public static void StartTest(User u, List<User> users)
        {
            int score = 0;

            Console.WriteLine("History test started!\n");

            for (int i = 0; i < Questions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Questions[i].Text}");
                for (int j = 0; j < 3; j++)
                    Console.WriteLine($"{j + 1}) {Questions[i].Options[j]}");

                Console.Write("Your answer: ");
                int answer;
                while (!int.TryParse(Console.ReadLine(), out answer) || answer < 1 || answer > 3)
                    Console.Write("Enter 1, 2 or 3: ");

                if (answer == Questions[i].CorrectAnswer)
                    score++;

                Console.WriteLine();
            }

            Console.WriteLine($"Your score: {score} / {Questions.Count}");
            u.Statistics_of_History = score;
            Table_of_winers.ShowWinners(users);
        }
    }
}
