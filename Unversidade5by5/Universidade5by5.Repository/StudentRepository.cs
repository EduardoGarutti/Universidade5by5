using Microsoft.Data.SqlClient;
using System.Data;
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

                string query = "SP_Cadastrar_Aluno";
                command = new SqlCommand(query, Connection) 
                {CommandType = CommandType.StoredProcedure};

                command.Parameters.AddWithValue("@pRa", student.Ra);
                command.Parameters.AddWithValue("@pNome", student.Name);
                command.Parameters.AddWithValue("@pCpf", student.Cpf);
                if (student.Phones is not null)
                {
                    command.Parameters.AddWithValue("@pTelefone", student.Phones[0].Number);
                    command.Parameters.AddWithValue("@pTipoTelefone", student.Phones[0].Type);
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
