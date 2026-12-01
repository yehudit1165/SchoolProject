using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Exam
    {
        public int Id;  ///מספר מזהה ייחודי
        public Subject Subject;   ///נושא המבחן
        public DateTime ExamDate;    ///תאריך הבחינה
        public int QuestionsCount;     ///מספר השאלות במבחן
    }
}
