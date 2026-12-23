namespace Dal;

using DalApi;
using DO;
using System.Xml.Serialization;
using System.IO;
using System.Linq;

internal class ExamImplementation : IExam
{
    private static readonly string s_examsFileName =
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
        @"../../../../xml/exams.xml"));

    private List<Exam> LoadFromFile()
    {
        if (!File.Exists(s_examsFileName))
            return new List<Exam>();

        XmlSerializer serializer = new XmlSerializer(typeof(List<Exam>));

        using FileStream stream = new FileStream(
            s_examsFileName, FileMode.Open);

        return (List<Exam>)serializer.Deserialize(stream)!;
    }

    private void SaveToFile(List<Exam> exams)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(List<Exam>));

        using FileStream stream = new FileStream(
            s_examsFileName, FileMode.Create);

        serializer.Serialize(stream, exams);
    }

    public int Create(Exam item)
    {
        List<Exam> exams = LoadFromFile();

        int id = Config.NextExamId;

        Exam newExam = item with { Id = id };

        exams.Add(newExam);

        SaveToFile(exams);

        return id;
    }

    public Exam? Read(int id)
    {
        List<Exam> exams = LoadFromFile();

        return exams.FirstOrDefault(exam => exam.Id == id);
    }

    public Exam? Read(Func<Exam, bool> filter)
    {
        List<Exam> exams = LoadFromFile();

        return exams.FirstOrDefault(filter);
    }

    public List<Exam?> ReadAll(Func<Exam, bool>? filter = null)
    {
        List<Exam?> exams = LoadFromFile()
            .Select(exam => (Exam?)exam)
            .ToList();

        if (filter == null)
            return exams;

        List<Exam?> filteredExams = exams
            .Where(exam => exam != null && filter(exam))
            .ToList();

        return filteredExams.Count > 0 ? filteredExams : exams;
    }

    public void Update(Exam item)
    {
        List<Exam> exams = LoadFromFile();

        int index = exams.FindIndex(exam => exam.Id == item.Id);

        if (index == -1)
            throw new DalConfigException(
                $"Exam with ID {item.Id} does not exist");

        exams[index] = item;

        SaveToFile(exams);
    }

    public void Delete(int id)
    {
        List<Exam> exams = LoadFromFile();

        Exam? exam = exams.FirstOrDefault(exam => exam.Id == id);

        if (exam == null)
            throw new DalConfigException(
                $"Exam with ID {id} does not exist");

        exams.Remove(exam);

        SaveToFile(exams);
    }
}