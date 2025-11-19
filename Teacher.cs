using System;
using System.Collections.Generic;

namespace AkademineSistema.Domain.Models
{
    public class Teacher : User
    {
        public List<int> SubjectIds { get; set; }

        public Teacher(string firstName, string lastName)
            : base(firstName, lastName)
        {
            SubjectIds = new List<int>();
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Dėstytojas: {FirstName} {LastName}");
        }

        public override List<string> GetAvailableActions()
        {
            return new List<string>
            {
                "Įvesti pažymius",
                "Redaguoti pažymius",
                "Peržiūrėti pažymius"
            };
        }
    }
}
