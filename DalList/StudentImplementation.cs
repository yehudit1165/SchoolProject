using DalApi;
using DO;
using Tools;
using System.Reflection;

namespace Dal;

internal class StudentImplementation : IStudent
{
    public int GetStudentExamId(int id, int examId)
    {
        return int.Parse($"{id}{examId}");
    }
    public int Create(Student item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Create in student");

        Student? student = DataSource.Students
        .FirstOrDefault(student => student != null && student.Id == item.Id);

        if (student != null)
        {
            throw new MyException("Student already exists");
        }
        Student newStudent = item with { StudentExamId=GetStudentExamId(item.Id, item.ExamId)};
        DataSource.Students.Add(newStudent);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Create in student");
        return item.Id;
    }
    public Student? Read(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Read in student");

        Student? student = DataSource.Students
           .FirstOrDefault(student => student != null && student.Id == id);

        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Read in student");
        return student;
    }
    public Student? Read(Func<Student, bool> filter)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Starting Read in student with condition");

        Student? student = DataSource.Students
            .FirstOrDefault(student => student != null && filter(student));

        LogManager.WriteToLog(method.DeclaringType!.FullName!, method.Name, "Ending Read in student with condition");
        return student;
    }

    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting ReadAll in student");

        List<Student?> students = DataSource.Students
        .Where(student => filter == null ||
            (student != null && filter(student)))
        .ToList();

        LogManager.WriteToLog(
       method.DeclaringType!.FullName!,
       method.Name,
       "Ending ReadAll in student");
        return students;
    }

    public void Update(Student item)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Update in student");

        Delete(item.Id);
        DataSource.Students.Add(item);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Update in student");
    }
    public void Delete(int id)
    {
        MethodBase method = MethodBase.GetCurrentMethod()!;
        LogManager.WriteToLog(
            method.DeclaringType!.FullName!,
            method.Name,
            "Starting Delete in student");

        Student? student = DataSource.Students
            .FirstOrDefault(student => student != null && student.Id == id);

        if (student == null)
        {
            throw new MyException("Student with this ID does not exist");
        }

        DataSource.Students.Remove(student);
        LogManager.WriteToLog(
        method.DeclaringType!.FullName!,
        method.Name,
        "Ending Delete in student");
    }

}
