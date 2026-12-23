namespace Dal;

using DalApi;

internal sealed class DalXml : IDal
{
    private static readonly DalXml instance = new DalXml();

    public static DalXml Instance
    {
        get { return instance; }
    }

    private DalXml() { }

    public IAnswer Answer => new AnswerImplementation();

    public DalApi.IExam Exam => new ExamImplementation();

    public IQuestion Question => new QuestionImplementation();

    public IStudent Student => new StudentImplementation();

    public IStudentQuestion StudentQuestion =>
        new StudentQuestionImplementation();
}