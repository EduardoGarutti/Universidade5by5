using System.ComponentModel.DataAnnotations;

namespace Universidade5by5.model
{
    public class Student
    {
        public int Ra {  get; set; }
        public string Name { get; set; }
        public string Cpf { get; set; }
        public List<Phone> Phones { get; set; } = new List<Phone>();

        public Student (int ra, string name, string cpf)
        {
            Ra = ra;
            Name = name;
            Cpf = cpf;
        }
        public Student()
        {

        }

        public Student(int ra, string name, string cpf, List<Phone> p)
        {
            Ra = ra;
            Name = name;
            Cpf = cpf;
            Phones = p;
        }
        public override string ToString()
        {
            return $"Ra: {Ra} - Name: {Name} - CPF: {Cpf}";
        }
    }
}
