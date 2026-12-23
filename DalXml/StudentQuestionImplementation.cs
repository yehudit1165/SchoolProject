
namespace Dal;

using DalApi;
using DO;
using System.Xml.Linq;
using System.IO;
using System.Linq;

internal class StudentQuestionImplementation : IStudentQuestion
{
    private static readonly string s_studentQuestionsFileName =
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
        @"../../../../xml/studentQuestions.xml"));

    private XElement LoadFromFile()
    {
        if (!File.Exists(s_studentQuestionsFileName))
            return new XElement("ArrayOfStudentQuestion");

        return XElement.Load(s_studentQuestionsFileName);
    }

    private void SaveToFile(XElement studentQuestions)
    {
        studentQuestions.Save(s_studentQuestionsFileName);
    }

    private StudentQuestion ToStudentQuestion(XElement element)
    {
        int? selectedAnswerId = null;

        string? selectedAnswerText =
            element.Element("SelectedAnswerId")?.Value;

        if (!string.IsNullOrWhiteSpace(selectedAnswerText))
            selectedAnswerId = int.Parse(selectedAnswerText);

        return new StudentQuestion(
            int.Parse(element.Element("Id")!.Value),
            int.Parse(element.Element("StudentExamId")!.Value),
            int.Parse(element.Element("ExamId")!.Value),
            int.Parse(element.Element("QuestionId")!.Value),
            selectedAnswerId
        );
    }

    private XElement ToXElement(StudentQuestion studentQuestion)
    {
        return new XElement("StudentQuestion",
            new XElement("Id", studentQuestion.Id),
            new XElement("StudentExamId", studentQuestion.StudentExamId),
            new XElement("ExamId", studentQuestion.ExamId),
            new XElement("QuestionId", studentQuestion.QuestionId),
            new XElement("SelectedAnswerId",
                studentQuestion.SelectedAnswerId)
        );
    }

    public int Create(StudentQuestion item)
    {
        XElement studentQuestions = LoadFromFile();

        int id = Config.NextStudentQuestionId;

        StudentQuestion newStudentQuestion =
            item with { Id = id };

        studentQuestions.Add(ToXElement(newStudentQuestion));

        SaveToFile(studentQuestions);

        return id;
    }

    public StudentQuestion? Read(int id)
    {
        XElement studentQuestions = LoadFromFile();

        XElement? element = studentQuestions
            .Elements("StudentQuestion")
            .FirstOrDefault(element =>
                int.Parse(element.Element("Id")!.Value) == id);

        return element == null ? null : ToStudentQuestion(element);
    }

    public StudentQuestion? Read(
        Func<StudentQuestion, bool> filter)
    {
        XElement studentQuestions = LoadFromFile();

        return studentQuestions
            .Elements("StudentQuestion")
            .Select(ToStudentQuestion)
            .FirstOrDefault(filter);
    }

    public List<StudentQuestion?> ReadAll(
        Func<StudentQuestion, bool>? filter = null)
    {
        XElement studentQuestions = LoadFromFile();

        List<StudentQuestion?> allStudentQuestions =
            studentQuestions
                .Elements("StudentQuestion")
                .Select(element =>
                    (StudentQuestion?)ToStudentQuestion(element))
                .ToList();

        if (filter == null)
            return allStudentQuestions;

        List<StudentQuestion?> filteredStudentQuestions =
            allStudentQuestions
                .Where(studentQuestion =>
                    studentQuestion != null &&
                    filter(studentQuestion))
                .ToList();

        return filteredStudentQuestions.Count > 0
            ? filteredStudentQuestions
            : allStudentQuestions;
    }

    public void Update(StudentQuestion item)
    {
        XElement studentQuestions = LoadFromFile();

        XElement? element = studentQuestions
            .Elements("StudentQuestion")
            .FirstOrDefault(element =>
                int.Parse(element.Element("Id")!.Value) == item.Id);

        if (element == null)
            throw new DalConfigException(
                $"StudentQuestion with ID {item.Id} does not exist");

        element.ReplaceWith(ToXElement(item));

        SaveToFile(studentQuestions);
    }

    public void Delete(int id)
    {
        XElement studentQuestions = LoadFromFile();

        XElement? element = studentQuestions
            .Elements("StudentQuestion")
            .FirstOrDefault(element =>
                int.Parse(element.Element("Id")!.Value) == id);

        if (element == null)
            throw new DalConfigException(
                $"StudentQuestion with ID {id} does not exist");

        element.Remove();

        SaveToFile(studentQuestions);
    }
}
