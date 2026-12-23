
namespace Dal;

using DalApi;
using DO;
using System.Xml.Serialization;
using System.IO;
using System.Linq;

internal class QuestionImplementation : IQuestion
{
    private static readonly string s_questionsFileName =
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
        @"../../../../xml/questions.xml"));

    private List<Question> LoadFromFile()
    {
        if (!File.Exists(s_questionsFileName))
            return new List<Question>();

        XmlSerializer serializer = new XmlSerializer(typeof(List<Question>));

        using FileStream stream = new FileStream(
            s_questionsFileName, FileMode.Open);

        return (List<Question>)serializer.Deserialize(stream)!;
    }

    private void SaveToFile(List<Question> questions)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Question>));

        using FileStream stream = new FileStream(
            s_questionsFileName, FileMode.Create);

        serializer.Serialize(stream, questions);
    }

    public int Create(Question item)
    {
        List<Question> questions = LoadFromFile();

        int id = Config.NextQuestionId;

        Question newQuestion = item with { Id = id };

        questions.Add(newQuestion);

        SaveToFile(questions);

        return id;
    }

    public Question? Read(int id)
    {
        List<Question> questions = LoadFromFile();

        return questions.FirstOrDefault(question => question.Id == id);
    }

    public Question? Read(Func<Question, bool> filter)
    {
        List<Question> questions = LoadFromFile();

        return questions.FirstOrDefault(filter);
    }

    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        List<Question?> questions = LoadFromFile()
            .Select(question => (Question?)question)
            .ToList();

        if (filter == null)
            return questions;

        List<Question?> filteredQuestions = questions
            .Where(question => question != null && filter(question))
            .ToList();

        return filteredQuestions.Count > 0 ? filteredQuestions : questions;
    }

    public void Update(Question item)
    {
        List<Question> questions = LoadFromFile();

        int index = questions.FindIndex(
            question => question.Id == item.Id);

        if (index == -1)
            throw new DalConfigException(
                $"Question with ID {item.Id} does not exist");

        questions[index] = item;

        SaveToFile(questions);
    }

    public void Delete(int id)
    {
        List<Question> questions = LoadFromFile();

        Question? question = questions.FirstOrDefault(
            question => question.Id == id);

        if (question == null)
            throw new DalConfigException(
                $"Question with ID {id} does not exist");

        questions.Remove(question);

        SaveToFile(questions);
    }
}
