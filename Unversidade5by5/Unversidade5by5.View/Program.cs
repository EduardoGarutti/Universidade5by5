using Universidade5by5.model;
using Universidade5by5.Repository;

//var s = new Student(35421, "PESTANATROM ", "1321412");

//s.Phones.Add(new Phone("16157234", "Residencial"));

StudentRepository sr = new();
//sr.InsertStudent(s);

var lista = sr.GetAllStudents();

foreach(var estudante in lista){
    Console.WriteLine(estudante);
}