using System.Reflection;

namespace BO
{
    internal static class Tools
    {
        public static string ToStringProperty<T>(this T item)
        {
            string str = "";
            Type type = item.GetType();

            foreach (PropertyInfo prop in type.GetProperties())
            {
                object? value = prop.GetValue(item);

                if (value is System.Collections.IEnumerable collection && value is not string)
                {
                    str += $"{prop.Name}:\n";

                    foreach (var element in collection)
                    {
                        if (element != null)
                            str += element.ToStringProperty();
                    }
                }
                else
                {
                    str += $"{prop.Name}: {value}\n";
                }
            }

            return str;
        }
        public static BO.Question ToBO(this DO.Question question)
        {
            return new BO.Question
            {
                Id = question.Id,
                QuestionText = (BO.Subject)question.QuestionText,
                CorrectAnswer = question.CorrectAnswer,
                ExamId = question.ExamId
            };
        }

        public static DO.Question ToDO(this BO.Question question)
        {
            return new DO.Question(
                question.Id,
                (DO.Subject)question.QuestionText,
                question.CorrectAnswer,
                question.ExamId
            );
        }

        public static BO.Question ToBO(this DO.Question question,IEnumerable<DO.Answer?> answers)
        {
            BO.Question boQuestion = ToBO(question);

            boQuestion.AnswersForQuestion = answers
                .Where(a => a != null)
                .Select(a => ToBO(a!, question.CorrectAnswer))
                .ToList();

            return boQuestion;
        }

        public static BO.Exam ToBO(this DO.Exam exam)
        {
            return new BO.Exam
            {
                Id = exam.Id,
                Subject = (BO.Subject)exam.Subject,
                ExamDate = exam.ExamDate,
                QuestionsCount = exam.QuestionsCount
            };
        }
        public static DO.Exam ToDO(this BO.Exam exam)
        {
            return new DO.Exam(
                exam.Id,
                (DO.Subject)exam.Subject,
                exam.ExamDate,
                exam.QuestionsCount
            );
        }

        public static BO.Answer ToBO(this DO.Answer answer, string correctAnswer)
        {
            return new BO.Answer
            {
                Id = answer.Id,
                Text = answer.Text,
                CorrectAns = answer.Text == correctAnswer
            };
        }

        public static DO.Answer ToDO(this BO.Answer answer, int questionId)
        {
            return new DO.Answer(
                answer.Id,
                questionId,
                answer.Text
            );
        }

        public static BO.StudentQuestion ToBO(this DO.StudentQuestion studentQuestion)
        {
            return new BO.StudentQuestion
            {
                QuestionId = studentQuestion.QuestionId,
                AnswerId = studentQuestion.SelectedAnswerId ?? 0
            };
        }

        public static DO.StudentQuestion ToDO(this BO.StudentQuestion studentQuestion,int studentId,int examId)
        {
            return new DO.StudentQuestion(
                0,
                studentId,
                examId,
                studentQuestion.QuestionId,
                studentQuestion.AnswerId == 0 ? null : studentQuestion.AnswerId
            );
        }

        public static BO.Student ToBO(this DO.Student student)
        {
            return new BO.Student
            {
                Id = student.Id,
                StudentExamId = student.StudentExamId,
                Name = student.Name,
                ExamId = student.ExamId,
                Grade = student.Grade
            };
        }

        public static DO.Student ToDO(this BO.Student student)
        {
            return new DO.Student(
                student.Id,
                student.StudentExamId,
                student.Name,
                student.ExamId,
                student.Grade
            );
        }
    }
}