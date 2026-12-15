namespace BlImplementation
{
    internal class StudentImplementation : BlApi.IStudent
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;

        public int Create(BO.Student student)
        {
            int id = _dal.Student.Create(BO.Tools.ToDO(student));

            return id;
        }

        public BO.Student? Read(int id)
        {
            DO.Student? student = _dal.Student.Read(id);

            if (student == null)
                return null;

            return BO.Tools.ToBO(student);
        }

        public BO.Student? Read(Func<BO.Student, bool> filter)
        {
            var students = _dal.Student.ReadAll();

            var student = students
                .Where(s => s != null)
                .Select(s => BO.Tools.ToBO(s!))
                .FirstOrDefault(filter);

            return student;
        }

        public List<BO.Student> ReadAll(Func<BO.Student, bool>? filter = null)
        {
            var students = _dal.Student.ReadAll()
                .Where(s => s != null)
                .Select(s => BO.Tools.ToBO(s!))
                .ToList();

            var result = students
                .Where(filter == null ? s => true : filter)
                .ToList();

            if (result.Count == 0)
                return students;

            return result;
        }

        public void Update(BO.Student student)
        {
            _dal.Student.Update(BO.Tools.ToDO(student));
        }

        public void Delete(int id)
        {
            _dal.Student.Delete(id);
        }

        public List<BO.Exam> GetTestsForStudent(int studentId)
        {
            var tests =
                from student in _dal.Student.ReadAll()
                where student != null &&
                      student.Id == studentId &&
                      student.Grade < 70
                let exam = _dal.Exam.Read(student.ExamId)
                where exam != null &&
                      exam.ExamDate >= DateTime.Now
                select BO.Tools.ToBO(exam);

            return tests.ToList();
        }

        public List<BO.Question> StartTest(BO.Student student)
        {
            DO.Exam? exam = _dal.Exam.Read(student.ExamId);

            if (exam == null)
                return new List<BO.Question>();

            var questions = _dal.Question.ReadAll()
                .Where(q => q != null && q.QuestionText == exam.Subject)
                .Select(q => q!)
                .ToList();

            if (questions.Count < exam.QuestionsCount)
                return new List<BO.Question>();

            var selectedQuestions = questions
                .OrderBy(q => Random.Shared.Next())
                .Take(exam.QuestionsCount)
                .ToList();

            var result = selectedQuestions
                .Select(q =>
                {
                    var answers = _dal.Answer.ReadAll(
                        a => a != null && a.QuestionId == q.Id);

                    return BO.Tools.ToBO(q, answers);
                })
                .ToList();

            return result;
        }

        public int CheckTest(BO.Student student)
        {
            DO.Exam? exam = _dal.Exam.Read(student.ExamId);

            if (exam == null)
                return 0;

            int correctAnswers = 0;

            foreach (var questionForStudent in student.QuestionForStudent)
            {
                // שמירת התשובה של התלמיד ב-DAL
                _dal.StudentQuestion.Create(
                    BO.Tools.ToDO(
                        questionForStudent,
                        student.StudentExamId,
                        student.ExamId));

                // שליפת השאלה
                DO.Question? question =
                    _dal.Question.Read(questionForStudent.QuestionId);

                if (question == null)
                    continue;

                // שליפת התשובה שהתלמיד בחר
                DO.Answer? answer =
                    _dal.Answer.Read(questionForStudent.AnswerId);

                // בדיקה האם התשובה נכונה
                if (answer != null &&
                    answer.Text == question.CorrectAnswer)
                {
                    correctAnswers++;
                }
            }

            // חישוב הציון
            int grade = exam.QuestionsCount == 0
                ? 0
                : correctAnswers * 100 / exam.QuestionsCount;

            // עדכון הציון של התלמיד
            DO.Student? doStudent = _dal.Student.Read(student.Id);

            if (doStudent != null)
            {
                _dal.Student.Update(doStudent with { Grade = grade });
            }

            return grade;
        }
    }
}
