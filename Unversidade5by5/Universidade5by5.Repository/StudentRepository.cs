using Microsoft.Data.SqlClient;
using System.Data;
using System.Xml.Linq;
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
        public bool UpdateStudent(Student s)
        {
            try
            {
                Connection.Open();
                string query = "UPDATE Aluno " +
                               "SET nome = @Nome, cpf = @CPF " +
                               "WHERE ra = @RA";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Nome", s.Name);
                command.Parameters.AddWithValue("@CPF", s.Cpf);
                command.Parameters.AddWithValue("@RA", s.Ra);

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            finally
            {
                Connection.Close() ;
            }
        }
        public bool DeleteStudentById(int ra)
        {
            try
            {
                Connection.Open();
                string query = "DELETE Aluno " +
                               "WHERE ra = @RA";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@RA", ra);

                return command.ExecuteNonQuery() > 0;
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
            finally
            {
                Connection.Close();
            }
        }
        public Student findById(int ra)
        {
            Student s = new Student();
            try
            {
                Connection.Open();
                string query = "SELECT Nome,cpf " +
                    "FROM Aluno " +
                    "WHERE Ra = @Ra";
                SqlCommand command = new SqlCommand(query, Connection);

                command.Parameters.AddWithValue("@Ra", ra);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    s.Ra = ra;
                    s.Name = reader.GetString(0);
                    s.Cpf = reader.GetString(1);
                }
            }
            catch (SqlException e)
            {
                Console.WriteLine(e.Message);
            }
            finally
            {
                Connection.Close();
            }
            return s;
        }
        public List<Student> GetAllStudentsWithPhone()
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

                    var phones = new PhoneRepository().findByForeingKey(ra);

                    Student student = new Student(ra, name, cpf, phones);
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
