using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Student
    {
        public int Id;  ///תעודת זהות
        public int StudentExamId;   /// מזהה בחינה של התלמיד
        public string Name;   ///שם התלמיד
        public int ExamId;    ///מזהה בחינה
        public int? Grade;    ///Nullable  ציון
        public List<StudentQuestion> QuestionForStudent;    ///רשימת שאלות
    }
}
