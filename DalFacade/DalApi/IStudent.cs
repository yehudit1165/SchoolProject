

using DO;
using static DalApi.ICrud;

namespace DalApi;

public interface IStudent: ICrud <Student>
{
    public int GetStudentExamId(int id, int examId);
}
