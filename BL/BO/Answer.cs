using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Answer
    {
        public int Id { get; init; }   ///מספר מזהה ייחודי
        public string Text { get; set; } = string.Empty;    ///תוכן התשובה
        public bool CorrectAns { get; set; }  ///מזהה תשובה נכונה
        public override string ToString()
        {
            return this.ToStringProperty();
        }
    }
}
