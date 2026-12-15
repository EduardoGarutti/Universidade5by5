using Microsoft.Data.SqlClient;
using Universidade5by5.data;
using Universidade5by5.model;

namespace Universidade5by5.Repository
{
    public class StudentRepository
    {
        public SqlConnection Connection { get; set; }

        public StudentRepository()
        {
            Connection = ConnectionDB.CreateConnection();
        }

        public bool InsertStudent(Student student)
        {
            try
            {
                Connection.Open();

                SqlCommand command;

                if (student.Phones.Count > 0)
                {
                    string query = "EXEC SP_Cadastrar_Aluno @Ra, @Nome, @Cpf, @Number, @Type ";
                    command = new SqlCommand(query, Connection);

                    command.Parameters.AddWithValue("@Ra", student.Ra);
                    command.Parameters.AddWithValue("@Nome", student.Name);
                    command.Parameters.AddWithValue("@Cpf", student.Cpf);
                    command.Parameters.AddWithValue("@Telefone", student.Phones[0].Number);
                    command.Parameters.AddWithValue("@Cpf", student.Phones[0].Type);
                }
                else
                {
                    string query = "EXEC SP_Cadastrar_Aluno @Ra, @Nome, @Cpf ";
                    command = new SqlCommand(query, Connection);

                    command.Parameters.AddWithValue("@Ra", student.Ra);
                    command.Parameters.AddWithValue("@Nome", student.Name);
                    command.Parameters.AddWithValue("@Cpf", student.Cpf);
                }

                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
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
    }
}
