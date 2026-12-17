using DO;
using System;
using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Question
    {
        public int Id { get; init; }  ///מספר מזהה ייחודי
        public Subject QuestionText { get; set; }  ///נושא השאלה
        public string CorrectAnswer { get; set; } = string.Empty;    ///תוכן התשובה הנכונה
        public int ExamId { get; set; }   ///מזהה תשובה נכונה
        public List<Answer> AnswersForQuestion { get; set; } = new List<Answer>();    ///רשימת שאלות
        public override string ToString()
        {
            return this.ToStringProperty();
        }
    }
}
