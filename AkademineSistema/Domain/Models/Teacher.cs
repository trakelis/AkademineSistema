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

        
    }
}
