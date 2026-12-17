using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Student
    {
        public int Id { get; init; }  ///תעודת זהות
        public int StudentExamId { get; init; }   /// מזהה בחינה של התלמיד
        public string Name { get; set; } = string.Empty;   ///שם התלמיד
        public int ExamId { get; set; }    ///מזהה בחינה
        public int? Grade { get; set; }    ///Nullable  ציון
        public List<StudentQuestion> QuestionForStudent { get; set; } = new List<StudentQuestion>();    ///רשימת שאלות
        public override string ToString()
        {
            return this.ToStringProperty();
        }
    }
}
