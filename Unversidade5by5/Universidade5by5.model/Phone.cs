namespace Universidade5by5.model
{
    public class Phone
    {
        public string Number { get; set; }
        public string Type { get; set; }

        public Phone(string number, string type)
        {
            Number = number;
            Type = type;
        }
    }
}