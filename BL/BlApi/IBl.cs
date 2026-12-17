namespace BlApi
{
    public interface IBl
    {
        IQuestion Question { get; }
        IStudent Student { get; }
        IExam Exam { get; }
    }
}