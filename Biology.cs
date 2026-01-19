using System;
using System.Collections.Generic;

namespace Victoryna_final_exam
{
    internal class Biology
    {
        public static List<Question> Questions = new List<Question>
        {
            new Question(
                "What is the basic unit of life?",
                new List<string> { "Atom", "Cell", "Molecule" },
                2),

            new Question(
                "Which organelle is responsible for energy production?",
                new List<string> { "Nucleus", "Mitochondria", "Ribosome" },
                2),

            new Question(
                "What type of blood cells help fight infections?",
                new List<string> { "Red blood cells", "White blood cells", "Platelets" },
                2)
        };

        public static void StartTest(User u, List<User> users)
        {
            int score = 0;

            Console.WriteLine("Biology test started!\n");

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
            u.Statistics_of_Biology = score;
            Table_of_winers.ShowWinners(users);
        }
    }
}
