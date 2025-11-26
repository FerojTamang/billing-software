using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
//using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace billing
{
    public partial class userForm : Form
    {
        public userForm()
        {
            InitializeComponent();
            dgvUserDetails.DataSource = uc.getAllUsers();

            //  getUser();
        }
        DAL.userClass uc = new DAL.userClass();

        // SqlConnection conn = new SqlConnection(@"Data Source=FeroCS\SQLEXPRESS;Initial Catalog=billing;Integrated Security=True;TrustServerCertificate=True");

        //to add a user , creating a function public void addusers ma 
        //public void addUsers()
        //{

        //        SqlCommand cmd = new SqlCommand(@"insert into userTable (username, password) values ('" + txtUsername.Text + "','" + txtPassword.Text +"')", conn);
        //    conn.Open();    
        //    int result = cmd.ExecuteNonQuery();
        //    conn.Close();
        //    if (result > 0)
        //    {
        //        MessageBox.Show("user added succefully");
        //        getUser();
        //    }
        //    else
        //    {
        //        MessageBox.Show("failed to add user");


        //    }
        //}
        //public void getUser()
        //{

        //    SqlCommand cmd = new SqlCommand("select * from userTable", conn);
        //    SqlDataAdapter da = new SqlDataAdapter(cmd);
        //    DataTable dt = new DataTable();
        //    da.Fill(dt);
        //    dgvUserDetails.DataSource = dt;
        //    conn.Close();

        //}
        //public bool createUsers(String userName, String password)
        //{
        //    //more secure way to write code mathi ko vanda 
        //    bool result = false;
        //    SqlCommand cmd = new SqlCommand(@"insert into userTable(userName,password) values(@userName, @password)", conn);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("@userName", userName); //yo chai function ma vayeko userName ra Password
        //    cmd.Parameters.AddWithValue("@Password", password);
        //    conn.Open();
        //    int res = cmd.ExecuteNonQuery();
        //    conn.Close();
        //    if (res > 0)
        //    {
        //        result = true;
        //        getUser();
        //    }
        //    return result;
        //}


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool result = uc.manageUsers(userId, txtUsername.Text, txtPassword.Text, "insert");
            if (result)
            {
                MessageBox.Show("User added successfully.");
                dgvUserDetails.DataSource = uc.getAllUsers();
            }
            else
            {
                MessageBox.Show("Failed to add user.");
            }




            //    // addUsers();
            //     // bool add = createUsers(txtUsername.Text, txtPassword.Text);
            //    bool add = manageUsers(userId,txtUsername.Text, txtPassword.Text, "add");
            //    if (add == true)
            //    {
            //        MessageBox.Show("user added succefuly");
            //    }
            //    else { MessageBox.Show("failed to add succefully"); }

        }
        //public bool updateUsers(int userId, String userName, String password )
        //{
        //    bool result = false;
        //    SqlCommand cmd = new SqlCommand(@"update userTable set userName=@userName, password=@password where userId=@userId", conn);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("userId", userId);
        //    cmd.Parameters.AddWithValue("@userName", userName); //yo chai function ma vayeko userName ra Password
        //    cmd.Parameters.AddWithValue("@password", password);
        //    conn.Open();
        //    int res = cmd.ExecuteNonQuery();
        //    conn.Close();
        //    if (res > 0)
        //    {
        //        result = true;
        //        getUser();
        //    }
        //    return result;
        //}
            
        //public bool deleteUsers(int userId)
        //{
        //    bool result = false;
        //    SqlCommand cmd = new SqlCommand(@"delete from userTable where userId=@userId", conn);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("userId", userId);
            
  
        //    conn.Open();
        //    int res = cmd.ExecuteNonQuery();
        //    conn.Close();
        //    if (res > 0)
        //    {
        //        result = true;
        //        getUser();
        //    }
        //    return result;
        //}


        int userId;
        private void dgvUserDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //update user garni code 
            userId = Convert.ToInt32(dgvUserDetails.SelectedRows[0].Cells["userId"].Value.ToString());
            txtUsername.Text = dgvUserDetails.SelectedRows[0].Cells["userName"].Value.ToString();
            txtPassword.Text = dgvUserDetails.SelectedRows[0].Cells["password"].Value.ToString();
            txtConfirm.Text = txtPassword.Text;
        }

        private void userForm_Load(object sender, EventArgs e)
        {

        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            bool result = uc.manageUsers(userId, txtUsername.Text, txtPassword.Text, "delete");
            if (result)
            {
                MessageBox.Show("User Deleted successfully.");
                dgvUserDetails.DataSource = uc.getAllUsers();
            }
            else
            {
                MessageBox.Show("Failed to delete user.");
            }




            ////bool delete = deleteUsers(userId);
            //bool delete = manageUsers(userId, txtUsername.Text, txtPassword.Text, "delete");
            //if (delete == true)
            //{
            //    MessageBox.Show("user deleted succefuly");
            //}
            //else { MessageBox.Show("failed to delete"); }

        }

        //eutai function le edited ra delete garni wala function banauni hamle aba 

        //public bool manageUsers(int userId, String userName, String password, String operation)
        //{
        //    bool result = false;
        //    switch (operation)
        //    {
        //        case "add":
        //            result = createUsers(userName, password);
        //            break;
        //        case "edit":
        //            result = updateUsers(userId, userName, password);
        //            break;
        //        case "delete":
        //            result = deleteUsers(userId);
        //            break;
        //        default:
        //            result = false;
        //            break;
        //    }
        //    return result;
        //}
           //how to call this manageUsers function  
            


        private void btEditUser_Click(object sender, EventArgs e)
        {
            bool result = uc.manageUsers(userId, txtUsername.Text, txtPassword.Text, "update");
            if (result)
            {
                MessageBox.Show("User Updated successfully.");
                dgvUserDetails.DataSource = uc.getAllUsers();
            }
            else
            {
                MessageBox.Show("Failed to Update user.");
            }




            //        // bool edit = updateUsers(userId, txtUsername.Text, txtPassword.Text);
            //        bool edit = manageUsers(userId, txtUsername.Text, txtPassword.Text, "edit");
            //        if (edit == true)
            //        {
            //            MessageBox.Show("user added succefuly");
            //        }
            //        else { MessageBox.Show("failed to add succefully"); }

        }
    }
}



