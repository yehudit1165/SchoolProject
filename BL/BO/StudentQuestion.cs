using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class StudentQuestion
    {
        public int QuestionId { get; init; }    ///מזהה שאלה
        public int AnswerId { get; init; }       ///מזהה תשובה
        public override string ToString()
        {
            return this.ToStringProperty();
        }
    }
}
