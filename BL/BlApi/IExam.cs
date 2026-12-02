namespace BlApi
{
    public interface IExam
    {
        int Create(BO.Exam exam);
        BO.Exam? Read(int id);
        BO.Exam? Read(Func<BO.Exam, bool> filter);
        List<BO.Exam> ReadAll(Func<BO.Exam, bool>? filter = null);
        void Update(BO.Exam exam);
        void Delete(int id);
    }
}