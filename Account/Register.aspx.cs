using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;


namespace LMS.Account
{
    public partial class Register : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e) { }

        protected void rbRole_CheckedChanged(object sender, EventArgs e)
        {
            if (rbStudent.Checked)
            {
                pnlStudentFields.Visible = true;
                pnlTeacherFields.Visible = false;
                rfvStudentId.Enabled = true;
                rfvDepartment.Enabled = false;
            }
            else
            {
                pnlStudentFields.Visible = false;
                pnlTeacherFields.Visible = true;
                rfvStudentId.Enabled = false;
                rfvDepartment.Enabled = true;
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = HashPassword(txtPassword.Text);
            string role = rbTeacher.Checked ? "Teacher" : "Student";
            string studentId = txtStudentId.Text.Trim();
            string department = txtDepartment.Text.Trim();

            try
            {
                // Check if email already exists
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                string checkSql = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkSql, con);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    lblMessage.Text = "This email is already registered. Please use a different email.";
                    lblMessage.CssClass = "alert alert-danger d-block mb-3";
                    lblMessage.Visible = true;
                    con.Close();
                    return;
                }

                string insertSql = "INSERT INTO Users (FullName, Email, Password, Phone, Role, StudentId, Department) " +
                                   "VALUES (@FullName, @Email, @Password, @Phone, @Role, @StudentId, @Department)";
                SqlCommand cmd = new SqlCommand(insertSql, con);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@StudentId", string.IsNullOrEmpty(studentId) ? (object)DBNull.Value : studentId);
                cmd.Parameters.AddWithValue("@Department", string.IsNullOrEmpty(department) ? (object)DBNull.Value : department);

                cmd.ExecuteNonQuery();
                con.Close();

                lblMessage.Text = "Account created successfully! You can now login.";
                lblMessage.CssClass = "alert alert-success d-block mb-3";
                lblMessage.Visible = true;

                // Clear all fields
                txtFullName.Text = "";
                txtEmail.Text = "";
                txtPhone.Text = "";
                txtStudentId.Text = "";
                txtDepartment.Text = "";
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