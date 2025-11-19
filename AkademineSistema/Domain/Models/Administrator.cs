using System;
using System.Collections.Generic;

namespace AkademineSistema.Domain.Models
{

    public class Administrator : User
    {
        public Administrator(string firstName, string lastName)
            : base(firstName, lastName)
        {
        }
        
    }
}