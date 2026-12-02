namespace BlImplementation
{
    internal class Bl : BlApi.IBl
    {
        public BlApi.IQuestion Question => new QuestionImplementation();

        public BlApi.IExam Exam => new ExamImplementation();
        
        public BlApi.IStudent Student =>
            throw new NotImplementedException();
    }
}