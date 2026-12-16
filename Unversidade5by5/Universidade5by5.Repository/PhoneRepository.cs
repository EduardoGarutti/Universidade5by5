using Microsoft.Data.SqlClient;
using Universidade5by5.Data;
using Universidade5by5.model;

public class PhoneRepository
{
    public SqlConnection Connection { get; set; }

    public PhoneRepository()
    {
        Connection = ConnectionDB.CreateConnection();
    }

    public List<Phone> findByForeingKey(int fk)
    {
        List<Phone> list = new List<Phone>();

        try
        {
            Connection.Open();
            string query = "SELECT numero,tipo FROM telefone WHERE fk_aluno = @fk";
            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("@fk", fk);

            SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                string numero = reader.GetString(0);
                string tipo = reader.GetString(1);
                var p = new Phone(numero, tipo);
                list.Add(p);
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
        return list;
    }
}

