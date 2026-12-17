using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Data;

public class DisciplineRepository
{
    public SqlConnection Connection { get; set; }

    public DisciplineRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public bool InsertDiscipline(Discipline d)
    {
        try
        {
            SqlCommand command = new SqlCommand("SP_CadastrarDisciplina", Connection) 
            {CommandType = CommandType.StoredProcedure };
            Connection.Open();

            command.Parameters.AddWithValue("@pSigla", d.Sigla);
            command.Parameters.AddWithValue("@pNome", d.Nome);
            command.Parameters.AddWithValue("@pEmenta", d.Ementa);
            command.Parameters.AddWithValue("@Carga_Horaria", d.CargaHoraria);

            return command.ExecuteNonQuery() > 0;
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
            return false;
        }
        finally 
        { 
            Connection.Close(); 
        }
    }
    public List<Discipline> GetAllDisciplines()
    {
        var lista = new List<Discipline>();

        try
        {
            Connection.Open();

            string query = "Select Sigla, Nome, Ementa, Carga_Horaria FROM Disciplina";
            SqlCommand command = new SqlCommand(query, Connection);

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string abbreviation = reader.GetString(0);
                string name = reader.GetString(1);
                string syllabus = reader.GetString(2);
                int workload = reader.GetInt32(3);

                lista.Add(new Discipline(abbreviation, name, syllabus, workload));
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            Connection.Close();
        }
        return lista;
    }
    public bool UpdateDiscipline(Discipline d)
    {
        try
        {
            Connection.Open();
            string query = "UPDATE Disciplina " +
                "SET Nome = @Nome, Ementa = @Ementa, Carga_horaria = @Carga_Horaria " +
                "WHERE Sigla = @Sigla";
            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@Nome", d.Name);
            command.Parameters.AddWithValue("@Ementa", d.Syllabus);
            command.Parameters.AddWithValue("@Carga_Horaria", d.Workload);
            command.Parameters.AddWithValue("@Sigla", d.Abbreviation);

            return command.ExecuteNonQuery() > 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
    public bool DeleteDiscipline(string sigla)
    {
        try
        {
            Connection.Open();

            string query = "Delete sigla, nome, ementa, carga_horaria " +
                "FROM Disciplina " +
                "WHERE sigla = @Sigla";

            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@Sigla", sigla);

            return command.ExecuteNonQuery() > 0;
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
            return false;
        }
        finally
        {
            Connection.Close();
        }
    }
    public Discipline? findById(string abbreviation)
    {
        Discipline d = new();
        try
        {
            Connection.Open();

            string query = "SELECT * FROM Disciplina WHERE Sigla = @Sigla";

            SqlCommand command = new SqlCommand(query, Connection);

            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                d.Abbreviation = reader.GetString(0);
                d.Name = reader.GetString(1);
                d.Syllabus = reader.GetString(2);
                d.Workload = reader.GetInt32(3);
            }
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
        finally
        {
            Connection.Close();
        }
        return d;
    }
}

