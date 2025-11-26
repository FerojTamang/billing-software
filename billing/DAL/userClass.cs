using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace billing.DAL
{
    public class userClass
    {
        SqlConnection conn = new SqlConnection(connectionClass.connectionString);
        public bool manageUsers(int userId, string userName, string password, string operation)
        {
            bool result = false;
            try
            {
                String txtSql = "";
                switch (operation)
                {
                    case "insert":
                        txtSql = @"INSERT INTO userTable(userName,password) 
                                    VALUES(@userName,@password)";
                        break;
                    case "update":
                        txtSql = @"UPDATE userTable SET userName=@userName,password=@password 
                                    WHERE 
                                    userId=@userId";
                        break;
                    case "delete":
                        txtSql = "DELETE FROM userTable WHERE userId=@userId";
                        break;
                }
                SqlCommand cmd = new SqlCommand(txtSql, conn);

                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@userName", userName);
                cmd.Parameters.AddWithValue("@password", password);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();
                if (rows > 0)
                {
                    result = true;
                }
                return result;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }
        public DataTable getAllUsers()
        {
            DataTable dt = new DataTable();
            try
            {
                String txtSql = "SELECT * FROM userTable";
                SqlCommand cmd = new SqlCommand(txtSql, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                conn.Open();
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }
        public bool login(String userName, String password)
        {
            bool isValid = false;
            try
            {
                String txtSql = "SELECT * FROM userTable WHERE userName=@userName AND password=@password";
                SqlCommand cmd = new SqlCommand(txtSql, conn);
                cmd.Parameters.AddWithValue("@userName", userName);
                cmd.Parameters.AddWithValue("@password", password);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                conn.Open();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    isValid = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return isValid;
        }
    }
    }
