using System.Threading.Channels;
using Universidade5by5.model;
using Universidade5by5.Repository;

////var s = new Student(35421, "PESTANATROM ", "1321412");

////s.Phones.Add(new Phone("16157234", "Residencial"));

StudentRepository sr = new();
//sr.InsertStudent(s);

var lista = sr.GetAllStudentsWithPhone();

//showStudents(lista);
//Console.WriteLine();
//Console.WriteLine("UPDATE ALUNO RA 4724006");
//var student = lista.FirstOrDefault(c => c.Ra == 4724006);

//if(student != null)
//{
//    student.Name = "Eduardo Vinicius GArutti teste 2";

//    sr.UpdateStudent(student);
//}
//showStudents(lista);

//Console.WriteLine();
//Console.WriteLine("DELETE ALUNO RA 4724006");
//sr.DeleteStudentById(4724006);

//showStudents(lista);
////var encontrado = sr.findById(35421);

////if(encontrado != null)
////{
////    Console.WriteLine(encontrado);
////}
///

while (true)
{
    try
    {
        Console.WriteLine("=====UNIVERSIDADE 5BY5=====");
        Console.WriteLine("[1] - Listar todos os Alunos");
        Console.WriteLine("[2] - Cadastrar Novo Aluno");
        Console.WriteLine("[3] - Consultar aluno pelo RA");
        Console.WriteLine("[4] - Editar Aluno");
        Console.WriteLine("[5] - Deletar Aluno");
        Console.WriteLine("[6] - Sair");
        Console.WriteLine("===========================");
        int op = int.Parse(Console.ReadLine());

        switch (op)
        {
            case 1:
                showStudents(lista);
                break;
            case 2:
                InserirAluno();
                break;
            case 3:
                ConsultarPorRA();
                break;
            case 4:
                EditarAluno();
                break;
            case 5:
                DeletarAluno();
                break;
            case 6:
                return;
            default:
                Console.WriteLine("opção errada");
                break;
        }
    }
    catch(Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void DeletarAluno()
{
    try
    {
        Console.WriteLine("Informe ra do aluno: ");
        int ra = int.Parse(Console.ReadLine());

        if(!lista.Exists(c => c.Ra == ra))
        {
            Console.WriteLine("Aluno nao encontrado!");
            return;
        }

        new StudentRepository().DeleteStudentById(ra);
    }
    catch(Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void EditarAluno()
{

    try
    {
        Console.WriteLine("Informe novo RA do aluno");
        int ra = int.Parse(Console.ReadLine());
        if (!lista.Exists(c => c.Ra == ra))
        {
            Console.WriteLine("Aluno nao encontrado!");
            return;
        }
        Console.WriteLine("Informe novo Nome do aluno: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Informe novo CPF do aluno:");
        string cpf = Console.ReadLine();

        if (!(new StudentRepository().UpdateStudent(new Student(ra, nome, cpf))))
        {
            Console.WriteLine("Aluno nao cadastrado");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void ConsultarPorRA()
{
    try
    {
        Console.WriteLine("Informe o RA do Aluno: ");
        var s = new StudentRepository().findById(int.Parse(Console.ReadLine()));
        if(s != null)
            mostrarUmEstudante(s);
        else
            Console.WriteLine("Aluno nao encontrado");
    }
    catch(Exception e)
    {
        Console.WriteLine(e.Message);
    }
    
}

void mostrarUmEstudante(Student s)
{
    Console.WriteLine(s);
}

void InserirAluno()
{
    try
    {
        Console.WriteLine("Informe RA do aluno");
        int ra = int.Parse(Console.ReadLine());

        Console.WriteLine("Informe Nome do aluno: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Informe CPF do aluno:");
        string cpf = Console.ReadLine();

        if(!(new StudentRepository().InsertStudent(new Student(ra, nome, cpf))))
        {
            Console.WriteLine("Aluno nao cadastrado");
        }
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}

void showStudents(List<Student> s)
{
    foreach (var estudante in s)
    {
        int qnt = 0;
        Console.Write(estudante);
        foreach (var p in estudante.Phones)
        {
            Console.Write($"| [{qnt}] " + p);
            qnt++;
        }
        Console.WriteLine();
    }
}