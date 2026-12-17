using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Exam
    {
        public int Id { get; init; }  ///מספר מזהה ייחודי
        public Subject Subject { get; set; }   ///נושא המבחן
        public DateTime ExamDate { get; set; }    ///תאריך הבחינה
        public int QuestionsCount { get; set; }     ///מספר השאלות במבחן
        public override string ToString()
        {
            return this.ToStringProperty();
        }
    }
}
