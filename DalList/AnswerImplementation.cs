using DalApi;
using DO;
using System.Reflection;
using Tools;
namespace Dal;

internal class AnswerImplementation : IAnswer
{
    public int Create(Answer item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Create in answer");
        int id = DataSource.Config.NextAnswerId;
        Answer newItem = item with { Id = id };
        DataSource.Answers.Add(newItem);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Create in answer");
        return id;
    }
    public Answer? Read(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Read in answer");

        Answer? answer = DataSource.Answers
            .FirstOrDefault(answer => answer != null && answer.Id == id);

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Ending Read in answer");

        return answer;
    }

    public Answer? Read(Func<Answer, bool> filter)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Read in answer with condition");

        Answer? answer = DataSource.Answers
            .FirstOrDefault(answer => answer != null && filter(answer));

        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Ending Read in answer with condition");

        return answer;
    }

    public List<Answer?> ReadAll(Func<Answer, bool>? filter = null)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting ReadAll in answer");

        List<Answer?> answers = DataSource.Answers
        .Where(answer => filter == null ||
            (answer != null && filter(answer)))
        .ToList();

        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending ReadAll in answer");
        return answers;
    }
    public void Update(Answer item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Update in answer");
        Answer? answer = DataSource.Answers
            .FirstOrDefault(answer => answer != null && answer.Id == item.Id);
        if (answer == null)
        {
            throw new MyException("Answer whis this ID does not exist");
        }
        DataSource.Answers.Remove(answer);
        DataSource.Answers.Add(item);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Update in answer");
    }
    public void Delete(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Delete in answer");
        Answer? answer = DataSource.Answers
           .FirstOrDefault(answer => answer != null && answer.Id == id);
        if (answer == null)
        {
            throw new MyException("Answer with this ID does not exist");
        }
        DataSource.Answers.Remove(answer);
        LogManager.WriteToLog(
       method.DeclaringType!.FullName!,
       method.Name,
       "Ending Delete in answer");
    }

}
