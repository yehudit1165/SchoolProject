namespace Dal;

using DalApi;
using DO;
using System.Xml.Serialization;
using System.IO;
using System.Linq;

internal class AnswerImplementation : IAnswer
{
    private static readonly string s_answersFileName =
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
        @"../../../../xml/answers.xml"));

    private List<Answer> LoadFromFile()
    {
        if (!File.Exists(s_answersFileName))
            return new List<Answer>();

        XmlSerializer serializer = new XmlSerializer(typeof(List<Answer>));

        using FileStream stream = new FileStream(
            s_answersFileName, FileMode.Open);

        return (List<Answer>)serializer.Deserialize(stream)!;
    }

    private void SaveToFile(List<Answer> answers)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Answer>));

        using FileStream stream = new FileStream(
            s_answersFileName, FileMode.Create);

        serializer.Serialize(stream, answers);
    }

    public int Create(Answer item)
    {
        List<Answer> answers = LoadFromFile();

        int id = Config.NextAnswerId;

        Answer newAnswer = item with { Id = id };

        answers.Add(newAnswer);

        SaveToFile(answers);

        return id;
    }

    public Answer? Read(int id)
    {
        List<Answer> answers = LoadFromFile();

        return answers.FirstOrDefault(answer => answer.Id == id);
    }

    public Answer? Read(Func<Answer, bool> filter)
    {
        List<Answer> answers = LoadFromFile();

        return answers.FirstOrDefault(filter);
    }

    public List<Answer?> ReadAll(Func<Answer, bool>? filter = null)
    {
        List<Answer?> answers = LoadFromFile()
            .Select(answer => (Answer?)answer)
            .ToList();

        if (filter == null)
            return answers;

        List<Answer?> filteredAnswers = answers
            .Where(answer => answer != null && filter(answer))
            .ToList();

        return filteredAnswers.Count > 0 ? filteredAnswers : answers;
    }

    public void Update(Answer item)
    {
        List<Answer> answers = LoadFromFile();

        int index = answers.FindIndex(answer => answer.Id == item.Id);

        if (index == -1)
            throw new DalConfigException(
                $"Answer with ID {item.Id} does not exist");

        answers[index] = item;

        SaveToFile(answers);
    }

    public void Delete(int id)
    {
        List<Answer> answers = LoadFromFile();

        Answer? answer = answers.FirstOrDefault(answer => answer.Id == id);

        if (answer == null)
            throw new DalConfigException(
                $"Answer with ID {id} does not exist");

        answers.Remove(answer);

        SaveToFile(answers);
    }
}