public class Discipline
{
    public string Abbreviation {  get; set; }
    public string Name { get; set; }
    public string Syllabus {  get; set; }
    public int Workload {  get; set; }

    public Discipline (string abbreviation, string name, string syllabus, int workload)
    {
        Abbreviation = abbreviation;
        Name = name;
        Syllabus = syllabus;
        Workload = workload;
    }

    public Discipline()
    {

    }
    public override string ToString()
    {
        return $"Abbreviation: {Abbreviation} - Name: {Name} - Syllabus: {Syllabus} - Workload: {Workload}";
    }
}

