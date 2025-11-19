using System;

namespace AkademineSistema.Domain.Models
{
    public class Grade
    {
        private int _id;
        private int _studentId;
        private int _subjectId;
        private int _value;
        private DateTime _dateAssigned;
        private string _notes;

        public int Id { get { return _id; } set { _id = value; } }
        public int StudentId { get { return _studentId; } set { _studentId = value; } }
        public int SubjectId { get { return _subjectId; } set { _subjectId = value; } }

        public int Value
        {
            get { return _value; }
            set
            {
                if (value < 1 || value > 10)
                    throw new ArgumentException("Pažymys turi būti nuo 1 iki 10");
                _value = value;
            }
        }

        public DateTime DateAssigned
        {
            get { return _dateAssigned; }
            set { _dateAssigned = value; }
        }

        public string Notes
        {
            get { return _notes; }
            set { _notes = value; }
        }

        public Grade(int studentId, int subjectId, int value)
        {
            StudentId = studentId;
            SubjectId = subjectId;
            Value = value;
            DateAssigned = DateTime.Now;
        }
    }
}
