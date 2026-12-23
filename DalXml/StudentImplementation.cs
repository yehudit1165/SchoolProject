
namespace Dal;

using DalApi;
using DO;
using System.Xml.Serialization;
using System.IO;
using System.Linq;

internal class StudentImplementation : IStudent
{
    private static readonly string s_studentsFileName =
    Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory,
        @"../../../../xml/students.xml"));

    public int GetStudentExamId(int id, int examId)
    {
        return Config.NextStudentExamId;
    }

    private List<Student> LoadFromFile()
    {
        if (!File.Exists(s_studentsFileName))
            return new List<Student>();

        XmlSerializer serializer =
            new XmlSerializer(typeof(List<Student>));

        using FileStream stream = new FileStream(
            s_studentsFileName, FileMode.Open);

        return (List<Student>)serializer.Deserialize(stream)!;
    }

    private void SaveToFile(List<Student> students)
    {
        XmlSerializer serializer =
            new XmlSerializer(typeof(List<Student>));

        using FileStream stream = new FileStream(
            s_studentsFileName, FileMode.Create);

        serializer.Serialize(stream, students);
    }

    public int Create(Student item)
    {
        List<Student> students = LoadFromFile();

        Student? existingStudent =
            students.FirstOrDefault(student => student.Id == item.Id);

        if (existingStudent != null)
            throw new DalConfigException(
                $"Student with ID {item.Id} already exists");

        Student newStudent = item with
        {
            StudentExamId = GetStudentExamId(item.Id, item.ExamId)
        };

        students.Add(newStudent);

        SaveToFile(students);

        return item.Id;
    }

    public Student? Read(int id)
    {
        List<Student> students = LoadFromFile();

        return students.FirstOrDefault(student => student.Id == id);
    }

    public Student? Read(Func<Student, bool> filter)
    {
        List<Student> students = LoadFromFile();

        return students.FirstOrDefault(filter);
    }

    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        List<Student?> students = LoadFromFile()
            .Select(student => (Student?)student)
            .ToList();

        if (filter == null)
            return students;

        List<Student?> filteredStudents = students
            .Where(student => student != null && filter(student))
            .ToList();

        return filteredStudents.Count > 0
            ? filteredStudents
            : students;
    }

    public void Update(Student item)
    {
        List<Student> students = LoadFromFile();

        int index = students.FindIndex(
            student => student.Id == item.Id);

        if (index == -1)
            throw new DalConfigException(
                $"Student with ID {item.Id} does not exist");

        students[index] = item;

        SaveToFile(students);
    }

    public void Delete(int id)
    {
        List<Student> students = LoadFromFile();

        Student? student = students.FirstOrDefault(
            student => student.Id == id);

        if (student == null)
            throw new DalConfigException(
                $"Student with ID {id} does not exist");

        students.Remove(student);

        SaveToFile(students);
    }
}
