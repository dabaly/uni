using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LMS.Account
{
    public partial class Login : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string email = txtEmail.Text.Trim();
            string password = HashPassword(txtPassword.Text);

            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                string sql = "SELECT UserId, FullName, Role FROM Users WHERE Email = @Email AND Password = @Password";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session["UserId"] = reader["UserId"].ToString();
                    Session["FullName"] = reader["FullName"].ToString();
                    Session["Role"] = reader["Role"].ToString();
                    reader.Close();
                    con.Close();

                    if (Session["Role"].ToString() == "Teacher")
                        Response.Redirect("~/Teacher/Dashboard.aspx");
                    else
                        Response.Redirect("~/Student/Dashboard.aspx");
                }
                else
                {
                    reader.Close();
                    con.Close();
                    lblMessage.Text = "Invalid email or password. Please try again.";
                    lblMessage.CssClass = "alert alert-danger d-block mb-3";
                    lblMessage.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "alert alert-danger d-block mb-3";
                lblMessage.Visible = true;
            }
        }
        private string HashPassword(string password)
        {
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }
    }
}