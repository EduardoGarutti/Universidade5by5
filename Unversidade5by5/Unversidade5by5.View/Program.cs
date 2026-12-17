using Universidade5by5.model;
using Universidade5by5.Repository;

menu();
void menu()
{
    while (true)
    {
        try
        {
            Console.WriteLine("=====UNIVERSIDADE 5BY5=====");
            Console.WriteLine("[1] - Gerenciar Alunos");
            Console.WriteLine("[2] - Gerenciar Disciplinas");
            Console.WriteLine("[3] - Sair");
            Console.WriteLine("===========================");
            int op = int.Parse(Console.ReadLine());

            switch (op) 
            {
                case 1:
                    GerenciarAluno();
                    break;
                case 2:
                    GerenciarDisciplina();
                    break;
                case 3:
                    Console.WriteLine("Encerrando programa");
                    return;
                default:
                    Console.WriteLine("Opcao invalida!");
                    break;
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

#region Discipline
void GerenciarDisciplina()
{
    while (true)
    {
        try
        {
            Console.WriteLine("=====UNIVERSIDADE 5BY5=====");
            Console.WriteLine("[1] - Listar todas as Disciplinas");
            Console.WriteLine("[2] - Cadastrar nova Disciplina");
            Console.WriteLine("[3] - Consultar disciplina pela Sigla");
            Console.WriteLine("[4] - Editar Disciplina");
            Console.WriteLine("[5] - Deletar Disciplina");
            Console.WriteLine("[6] - Sair");
            Console.WriteLine("===========================");
            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    showDisciplines();
                    break;
                case 2:
                    InsertDiscipline();
                    break;
                case 3:
                    ConsultDiscipline();
                    break;
                case 4:
                    EditDiscipline();
                    break;
                case 5:
                    DeleteDiscipline();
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
}
void DeleteDiscipline()
{
    try
    {
        Console.WriteLine("Informe Sigla da Disciplina que deseja Deletar: ");
        string sigla = Console.ReadLine();

        if(new DisciplineRepository().DeleteDiscipline(sigla))
        {
            throw new Exception("Disciplina nao encontrada!");
        }
    }
    catch(Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
void EditDiscipline()
{
    try
    {
        Console.WriteLine("Informe sigla da disciplina que deseja alterar: ");
        var d = new DisciplineRepository().findById(Console.ReadLine());

        Console.WriteLine("Informe novo Nome da disciplina: ");
        d.Name = Console.ReadLine();

        Console.WriteLine("Informe nova Ementa da Disciplina: ");
        d.Syllabus = Console.ReadLine();

        Console.WriteLine("Informe nova carga Horaria da Disciplina: ");
        d.Workload = int.Parse(Console.ReadLine());

        new DisciplineRepository().InsertDiscipline(d);
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
void ConsultDiscipline()
{
    try
    {
        Console.WriteLine("Informe sigla da disciplina: ");
        string abbreviation = Console.ReadLine();
        if (abbreviation.Length > 2)
            throw new Exception("A sigla da disciplina nao pode ultrapassar o limite de 2 characteres!");

        new DisciplineRepository().findById(abbreviation);
    }
    catch (Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
void InsertDiscipline()
{
    try
    {
        Console.WriteLine("Informe sigla da disciplina: ");
        string abbreviation = Console.ReadLine();
        if(abbreviation.Length > 2) 
            throw new Exception("A sigla da disciplina nao pode ultrapassar o limite de 2 characteres!");

        Console.WriteLine("Informe Nome da disciplina: ");
        string name = Console.ReadLine();

        Console.WriteLine("Informe Ementa da Disciplina: ");
        string syllabus = Console.ReadLine();

        Console.WriteLine("Informe carga Horaria da Disciplina: ");
        int workload = int.Parse(Console.ReadLine());

        new DisciplineRepository().InsertDiscipline(new Discipline(abbreviation, name, syllabus, workload));
    }
    catch(Exception e)
    {
        Console.WriteLine(e.Message);
    }
}
void showDisciplines()
{
    var disciplines = new DisciplineRepository().GetAllDisciplines();

    foreach (var d in disciplines)
    {
        Console.WriteLine(d);
    }
}

#endregion

#region Student
void GerenciarAluno()
{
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
                    showStudents();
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
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
void DeletarAluno()
{
    try
    {
        Console.WriteLine("Informe ra do aluno: ");
        int ra = int.Parse(Console.ReadLine());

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
void showStudents()
{
    var s = new StudentRepository().GetAllStudentsWithPhone();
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
#endregion