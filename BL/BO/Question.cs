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
        public int Id;  ///מספר מזהה ייחודי
        public Subject QuestionText;  ///נושא השאלה
        public string CorrectAnswer;    ///תוכן השאלה
        public int ExamId;   ///מזהה תשובה נכונה
        public List<Answer> AnswersForQuestion;    ///רשימת שאלות
    }
}
