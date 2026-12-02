namespace BlImplementation
{
    internal class QuestionImplementation : BlApi.IQuestion
    {
        private DalApi.IDal _dal = DalApi.Factory.Get;

        private BO.Question ConvertQuestion(DO.Question question)
        {
            var answers = _dal.Answer.ReadAll(
                a => a != null && a.QuestionId == question.Id);

            return BO.Tools.ToBO(question, answers);
        }

        public int Create(BO.Question question)
        {
            if (question.AnswersForQuestion.Count(a => a.CorrectAns) != 1)
                throw new ArgumentException("A question must have exactly one correct answer");

            int questionId = _dal.Question.Create(BO.Tools.ToDO(question));

            question.AnswersForQuestion.ForEach(answer =>
                 _dal.Answer.Create(BO.Tools.ToDO(answer, questionId)));

            return questionId;
        }

        public BO.Question? Read(int id)
        {
            DO.Question? question = _dal.Question.Read(id);

            if (question == null)
                return null;

            return ConvertQuestion(question);
        }

        public BO.Question? Read(Func<BO.Question, bool> filter)
        {
            var questions = _dal.Question.ReadAll();

            var question = questions
                .Select(q => ConvertQuestion(q))
                .FirstOrDefault(filter);

            return question;
        }

        public List<BO.Question> ReadAll(Func<BO.Question, bool> filter)
        {
            var questions = _dal.Question.ReadAll()
                .Select(q => ConvertQuestion(q))
                .ToList();

            var result = questions
                .Where(filter)
                .ToList();

            if (result.Count == 0)
                return questions;

            return result;
        }

        public void Update(BO.Question question)
        {
            _dal.Question.Update(BO.Tools.ToDO(question));
        }

        public void Delete(int id)
        {
            var answers = _dal.Answer.ReadAll(
                a => a != null && a.QuestionId == id);

            answers.ForEach(answer =>
                _dal.Answer.Delete(answer!.Id));

            _dal.Question.Delete(id);
        }
    }
}