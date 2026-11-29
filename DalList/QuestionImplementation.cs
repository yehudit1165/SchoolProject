using DalApi;
using DO;
using System.Reflection;
using Tools;
namespace Dal;

internal class QuestionImplementation : IQuestion
{
    public int Create(Question item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Create in question");
        int id = DataSource.Config.NextQuestionId;
        Question newItem = item with { Id = id };
        DataSource.Questions.Add(newItem);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Create in question");
        return id;
    }
    public Question? Read(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Read in question");

        Question? question = DataSource.Questions
           .FirstOrDefault(question => question != null && question.Id == id);

        LogManager.WriteToLog(
                method.DeclaringType!.FullName!,
                method.Name,
                "Ending Read in question");
        return question;
    }
    public Question? Read(Func<Question, bool> filter)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Starting Read in question with condition");

        Question? question = DataSource.Questions
            .FirstOrDefault(question => question != null && filter(question));

        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Ending Read in question with condition");
        return question;
    }
    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting ReadAll in question");

        List<Question?> questions = DataSource.Questions
        .Where(question => filter == null ||
            (question != null && filter(question)))
        .ToList();

        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending ReadAll in question");
        return questions;
    }

    public void Update(Question item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Update in question");

        Question? question = DataSource.Questions
            .FirstOrDefault(question => question != null && question.Id == item.Id);

        if (question == null)
        {
            throw new MyException("Question with this ID does not exist");
        }
        DataSource.Questions.Remove(question);
        DataSource.Questions.Add(item);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Update in question");
    }
    public void Delete(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Delete in question");

        Question? question = DataSource.Questions
            .FirstOrDefault(question => question != null && question.Id == id);

        if (question == null)
        {
            throw new MyException("Question with this ID does not exist");
        }

        DataSource.Questions.Remove(question);
        LogManager.WriteToLog(
       method.DeclaringType!.FullName!,
       method.Name,
       "Ending Delete in question");
    }

}
