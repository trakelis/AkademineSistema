using System;
using System.Collections.Generic;

namespace AkademineSistema.Domain.Models
{
    public class Student : User
    {
        public int GroupId { get; set; }

        private string _studentNumber;

        public string StudentNumber
        {
            get { return _studentNumber; }
            set { _studentNumber = value ?? throw new ArgumentNullException(nameof(value)); }
        }

        public Student(string firstName, string lastName, string studentNumber)
            : base(firstName, lastName)
        {
            StudentNumber = studentNumber;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Studentas: {FirstName} {LastName} ({StudentNumber})");
        }

        public override List<string> GetAvailableActions()
        {
            return new List<string>
            {
                "Peržiūrėti savo pažymius",
                "Peržiūrėti savo grupę"
            };
        }
    }
}
