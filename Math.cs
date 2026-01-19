using System;
using System.Collections.Generic;

namespace Victoryna_final_exam
{
    internal class Math
    {
        public static List<Question> Questions = new List<Question>
        {
            new Question("What is 5 + 7?", new List<string>{"11","12","13"}, 2),
            new Question("What is 9 * 3?", new List<string>{"27","26","29"}, 1),
            new Question("What is the square root of 81?", new List<string>{"9","8","7"}, 1),
            new Question("What is 15 - 6?", new List<string>{"8","9","10"}, 2),
            new Question("What is 8 * 7?", new List<string>{"54","56","58"}, 2),
            new Question("What is 49 / 7?", new List<string>{"6","7","8"}, 2),
            new Question("What is 12 + 15?", new List<string>{"26","27","28"}, 2),
            new Question("What is 100 - 45?", new List<string>{"55","54","56"}, 1),
            new Question("What is 7 * 9?", new List<string>{"63","64","65"}, 1),
            new Question("What is 144 / 12?", new List<string>{"11","12","13"}, 2),
        };

        public static void StartTest(User u, List<User> users)
        {
            int score = 0;

            Console.WriteLine("Math test started!\n");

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
            u.Statistics_of_Math = score;
            Table_of_winers.ShowWinners(users);
        }
    }
}
