using Microsoft.Data.SqlClient;
using System.Data;
using Universidade5by5.Data;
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
                { CommandType = CommandType.StoredProcedure };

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

        public List<Student> GetAllStudents()
        {
            List<Student> list = new List<Student>();

            try
            {
                Connection.Open();
                string query = "SELECT * FROM aluno";
                SqlCommand command = new SqlCommand(query, Connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int ra = reader.GetInt32(0);
                    string name = reader.GetString(1);
                    string cpf = reader.GetString(2);
                    Student student = new Student(ra, name, cpf);
                    list.Add(student);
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
}
