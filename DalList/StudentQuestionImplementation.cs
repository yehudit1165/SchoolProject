using DalApi;
using DO;
using System.Reflection;
using Tools;
namespace Dal;

internal class StudentQuestionImplementation: IStudentQuestion
{
    public int Create(StudentQuestion item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Create in studentQuestion");
        int id = DataSource.Config.NextStudentQuestionId;
        StudentQuestion newItem = item with { Id = id };
        DataSource.StudentQuestions.Add(newItem);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Create in studentQuestion");
        return id;
    }
    public StudentQuestion? Read(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Read in studentQuestion");

        StudentQuestion? studentQuestion = DataSource.StudentQuestions
           .FirstOrDefault(studentQuestion =>
               studentQuestion != null && studentQuestion.Id == id);

        LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Ending Read in studentQuestion");
        return studentQuestion;
    }
    public StudentQuestion? Read(Func<StudentQuestion, bool> filter)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Starting Read in studentQuestion with condition");

        StudentQuestion? studentQuestion = DataSource.StudentQuestions
            .FirstOrDefault(studentQuestion => studentQuestion != null && filter(studentQuestion));

        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Ending Read in studentQuestion with condition");
        return studentQuestion;
    }

    public List<StudentQuestion?> ReadAll(Func<StudentQuestion, bool>? filter = null)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting ReadAll in studentQuestion");

        List<StudentQuestion?> studentQuestions = DataSource.StudentQuestions
        .Where(studentQuestion => filter == null ||
            (studentQuestion != null && filter(studentQuestion)))
        .ToList();

        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending ReadAll in studentQuestion");
        return studentQuestions;
    }

    public void Update(StudentQuestion item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Update in studentQuestion");

        StudentQuestion? studentQuestion = DataSource.StudentQuestions
            .FirstOrDefault(studentQuestion =>
                studentQuestion != null && studentQuestion.Id == item.Id);

        if (studentQuestion == null)
        {
            throw new MyException("StudentQuestion with this ID does not exist");
        }

        DataSource.StudentQuestions.Remove(studentQuestion);
        DataSource.StudentQuestions.Add(item);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Update in studentQuestion");
    }
    public void Delete(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Delete in studentQuestion");

        StudentQuestion? studentQuestion = DataSource.StudentQuestions
           .FirstOrDefault(studentQuestion =>
               studentQuestion != null && studentQuestion.Id == id);

        if (studentQuestion == null)
        {
            throw new MyException("StudentQuestion with this ID does not exist");
        }

        DataSource.StudentQuestions.Remove(studentQuestion);
        LogManager.WriteToLog(
       method.DeclaringType!.FullName!,
       method.Name,
       "Ending Delete in studentQuestion");
    }

}
