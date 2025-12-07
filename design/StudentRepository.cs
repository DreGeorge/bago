using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace design
{
    internal class StudentRepository
    {
     private readonly string _connectionString;
     private bool checker = false;
        public StudentRepository(string connectionString)

        {
            this._connectionString = connectionString;
        }
        public StudentRepository(bool checkerz)
        {
           this.checker = checkerz;
        }
        public void InsertStudentInfo(int id, Student info)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO student_info (Id, FirstName, LastName, Contact, Address) VALUES (@Id, @FirstName, @LastName, @Contact, @Address)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.Parameters.AddWithValue("@FirstName", info.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", info.LastName);
                        cmd.Parameters.AddWithValue("@Contact", info.Contact);
                        cmd.Parameters.AddWithValue("@Address", info.Address);
                        cmd.ExecuteNonQuery();

                    }
                }
            }
            catch (Exception ex)
            {
                checker = true;
            }

            }

        }

    }
