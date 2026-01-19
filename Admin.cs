using System;
using System.Collections.Generic;

namespace Victoryna_final_exam
{
    internal class Admin
    {
        public void AdminMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ADMIN PANEL ===");
                Console.WriteLine("1. Edit Biology test");
                Console.WriteLine("2. Edit History test");
                Console.WriteLine("3. Edit Math test");
                Console.WriteLine("4. Edit Mixed test");
                Console.WriteLine("0. Exit");

                Console.Write("Choose option: ");
                int choice;
                if (!int.TryParse(Console.ReadLine(), out choice)) continue;

                switch (choice)
                {
                    case 1:
                        EditTest(Biology.Questions);
                        break;
                    case 2:
                        EditTest(History.Questions);
                        break;
                    case 3:
                        EditTest(Math.Questions);
                        break;
                    case 4:
                        EditTest(Simple_MIxsed_test.Questions);
                        break;
                    case 0:
                        return;
                }
            }
        }

        private void EditTest(List<Question> questions)
        {
            Console.Clear();
            Console.WriteLine("Choose question number:");

            for (int i = 0; i < questions.Count; i++)
                Console.WriteLine($"{i + 1}. {questions[i].Text}");

            Console.Write("Question number: ");
            int qIndex;
            if (!int.TryParse(Console.ReadLine(), out qIndex) ||
                qIndex < 1 || qIndex > questions.Count)
                return;

            qIndex--;

            EditQuestion(questions[qIndex]);
        }

        private void EditQuestion(Question q)
        {
            Console.Clear();
            Console.WriteLine("=== EDIT QUESTION ===");
            Console.WriteLine($"Current question: {q.Text}");
            Console.Write("New question text: ");
            q.Text = Console.ReadLine();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Current option {i + 1}: {q.Options[i]}");
                Console.Write($"New option {i + 1}: ");
                q.Options[i] = Console.ReadLine();
            }

            Console.Write($"Correct answer (1-3), current [{q.CorrectAnswer}]: ");
            int correct;
            while (!int.TryParse(Console.ReadLine(), out correct) ||
                   correct < 1 || correct > 3)
            {
                Console.Write("Enter 1, 2 or 3: ");
            }

            q.CorrectAnswer = correct;

            Console.WriteLine("\nQuestion updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
