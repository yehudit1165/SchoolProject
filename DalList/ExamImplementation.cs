using DalApi;
using DO;
using System.Reflection;
using Tools;
namespace Dal;

internal class ExamImplementation : DalApi.IExam
{
    public int Create(Exam item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Create in exam");
        int id = DataSource.Config.NextExamId;
        Exam newItem = item with { Id = id };
        DataSource.Exams.Add(newItem);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Create in exam");
        return id;
    }
    public Exam? Read(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Read in exam");

        Exam? exam = DataSource.Exams
            .FirstOrDefault(exam => exam != null && exam.Id == id);

        LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Ending Read in exam");
        return exam;
    }
    public Exam? Read(Func<Exam, bool> filter)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Starting Read in exam  with condition");

        Exam? exam = DataSource.Exams
            .FirstOrDefault(exam => exam != null && filter(exam));

        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Ending Read in exam  with condition");
        return exam;
    }
    public List<Exam?> ReadAll(Func<Exam, bool>? filter = null)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting ReadAll in exam");

        List<Exam?> exams = DataSource.Exams
        .Where(exam => filter == null ||
            (exam != null && filter(exam)))
        .ToList();

        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending ReadAll in exam");
        return exams;
    }
    public void Update(Exam item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Update in exam");

        Exam? exam = DataSource.Exams
            .FirstOrDefault(exam => exam != null && exam.Id == item.Id);

        if (exam == null)
        {
            throw new MyException("Exam with this ID does not exist");
        }
        DataSource.Exams.Remove(exam);
        DataSource.Exams.Add(item);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Update in exam");
    }
    public void Delete(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Delete in exam");

        Exam? exam = DataSource.Exams
            .FirstOrDefault(exam => exam != null && exam.Id == id);

        if (exam == null)
        {
            throw new MyException("Exam with this ID does not exist");
        }
        DataSource.Exams.Remove(exam);
        LogManager.WriteToLog(
       method.DeclaringType!.FullName!,
       method.Name,
       "Ending Delete in exam");
    }

}
