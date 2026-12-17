public class Enrollment
{
    public int Id {  get; set; }
    public int Year { get; set; }
    public int Semester {  get; set; }
    public char Status { get; set; }

    public Enrollment (int id, int year, int semester, char status  )
    {
        Id = id;
        Year = year;
        Semester = semester;
        Status = status;
    }

    public Enrollment()
    {

    }
}

