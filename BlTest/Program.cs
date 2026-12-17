
using BlApi;
using BO;

namespace BlTest
{
    internal class Program
    {
        static readonly IBl s_bl = Factory.Get();

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.WriteLine("\n===== BL TEST MENU =====");
                Console.WriteLine("1. Take an exam");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                    choice = -1;

                switch (choice)
                {
                    case 1:
                        TakeTest();
                        break;

                    case 0:
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }

            } while (choice != 0);
        }

        static void TakeTest()
        {
            Console.Write("Enter your ID: ");

            if (!int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.WriteLine("Invalid ID");
                return;
            }

            var tests = s_bl.Student.GetTestsForStudent(studentId);

            if (tests.Count == 0)
            {
                Console.WriteLine("No available exams were found");
                return;
            }

            Console.WriteLine("\nAvailable exams:");

            foreach (var exam in tests)
            {
                Console.WriteLine($"Exam ID: {exam.Id}, Subject: {exam.Subject}");
            }

            Console.Write("\nEnter the exam ID: ");

            if (!int.TryParse(Console.ReadLine(), out int examId))
            {
                Console.WriteLine("Invalid exam ID");
                return;
            }

            var selectedExam = tests.FirstOrDefault(e => e.Id == examId);

            if (selectedExam == null)
            {
                Console.WriteLine("The selected exam was not found");
                return;
            }

            var student = s_bl.Student.ReadAll()
                .FirstOrDefault(s => s.Id == studentId && s.ExamId == examId);

            if (student == null)
            {
                Console.WriteLine("Student record for this exam was not found");
                return;
            }

            List<BO.Question> questions = s_bl.Student.StartTest(student);

            if (questions.Count == 0)
            {
                Console.WriteLine("The exam cannot be started because there are not enough available questions");
                return;
            }

            student.QuestionForStudent.Clear();

            foreach (var question in questions)
            {
                Console.WriteLine("\n--------------------");
                Console.WriteLine($"Question: {question.QuestionText}");

                foreach (var answer in question.AnswersForQuestion)
                {
                    Console.WriteLine($"{answer.Id}. {answer.Text}");
                }

                Console.Write("Enter the ID of your answer: ");

                if (!int.TryParse(Console.ReadLine(), out int answerId))
                {
                    Console.WriteLine("Invalid answer ID");
                    return;
                }

                student.QuestionForStudent.Add(new BO.StudentQuestion
                {
                    QuestionId = question.Id,
                    AnswerId = answerId
                });
            }

            int grade = s_bl.Student.CheckTest(student);

            Console.WriteLine($"\nThe exam is complete! Your final grade is: {grade}");
        }
    }
}
