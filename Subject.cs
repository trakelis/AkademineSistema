namespace AkademineSistema.Domain.Models
{
    public class Subject
    {
        private int _id;
        private string _name;
        private string _code;
        private int _credits;
        private int _teacherId;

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

        public int Credits
        {
            get { return _credits; }
            set { _credits = value > 0 ? value : throw new System.ArgumentException("Krediai turi būti teigiamas skaičius"); }
        }

        public int TeacherId
        {
            get { return _teacherId; }
            set { _teacherId = value; }
        }

        public Subject(string name, string code, int credits, int teacherId)
        {
            Name = name;
            Code = code;
            Credits = credits;
            TeacherId = teacherId;
        }
    }
}
