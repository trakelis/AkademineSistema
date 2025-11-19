using System.Collections.Generic;

namespace AkademineSistema.Domain.Models
{
    public class Group
    {
        private int _id;
        private string _name;
        private string _code;

        public int Id { get { return _id; } set { _id = value; } }

        public string Name
        {
            get { return _name; }
            set { _name = value ?? throw new System.ArgumentNullException(nameof(value)); }
        }

        public string Code
        {
            get { return _code; }
            set { _code = value ?? throw new System.ArgumentNullException(nameof(value)); }
        }

        public Group(string name, string code)
        {
            Name = name;
            Code = code;
        }
    }
}
