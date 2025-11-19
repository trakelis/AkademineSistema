using System;
using System.Collections.Generic;

namespace AkademineSistema.Domain.Models
{
    // Paveldimas User klasę - Paveldėjimas
    public class Administrator : User
    {
        public Administrator(string firstName, string lastName)
            : base(firstName, lastName)
        {
        }

        // Polimorfinis metodas - skirtinga realizacija
        public override void DisplayInfo()
        {
            Console.WriteLine($"Administratorius: {FirstName} {LastName}");
        }

        public override List<string> GetAvailableActions()
        {
            return new List<string>
            {
                "Valdyti studentus",
                "Valdyti dėstytojus",
                "Valdyti dalykus",
                "Valdyti grupes",
                "Priskirti dėstytojus dalykams"
            };
        }
    }
}