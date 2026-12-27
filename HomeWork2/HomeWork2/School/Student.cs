

namespace HomeWork2.School
{
    internal class Student
    {
        private string _name;
        private int _age;
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                _name = value;
            }
        }

        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                _age = value;
            }
        }

        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Introduce() => Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old");
    }
}
