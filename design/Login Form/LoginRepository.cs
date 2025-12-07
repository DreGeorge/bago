using MySql.Data.MySqlClient;
using Org.BouncyCastle.Pkix;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace design
{
    internal class LoginRepository
    {
        private readonly string _connectionString;


        public LoginRepository(string connectionString)

        {
            this._connectionString = connectionString;
        }
        public LoginRepository()

        {
          
        }
        public void InsertStudent(StudentRegistration info)
        {
            try
            {
                using (var conn = new MySqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO login_info (Id, Email, Password) VALUES (@Id, @Email, @Password)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", info.Id);
                        cmd.Parameters.AddWithValue("@Email", info.Email);
                        cmd.Parameters.AddWithValue("@Password", info.Password);
                        cmd.ExecuteNonQuery();
                      
                    }
                }
            }
            catch (Exception ex)
            {


                MessageBox.Show("That ID has already been taken");


            }
        }

    }
}