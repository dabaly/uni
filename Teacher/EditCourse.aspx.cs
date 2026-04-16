using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LMS.Teacher
{
    public partial class EditCourse : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";
        int courseId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (Request.QueryString["id"] == null)
                Response.Redirect("Courses.aspx");

            courseId = int.Parse(Request.QueryString["id"]);

            if (!IsPostBack)
                LoadCourse();
        }

        private void LoadCourse()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT * FROM Courses WHERE CourseId=@cid", con);
            cmd.Parameters.AddWithValue("@cid", courseId);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                txtCourseName.Text = reader["CourseName"].ToString();
                txtCourseCode.Text = reader["CourseCode"].ToString();
                txtYear.Text = reader["Year"].ToString();
                txtMaxEnrollment.Text = reader["MaxEnrollment"].ToString();
                ddlSemester.SelectedValue = reader["Semester"].ToString();
            }
            reader.Close();
            con.Close();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                SqlCommand cmd = new SqlCommand(@"UPDATE Courses SET CourseName=@name, CourseCode=@code,
                                                  Semester=@sem, Year=@year, MaxEnrollment=@max
                                                  WHERE CourseId=@cid", con);
                cmd.Parameters.AddWithValue("@name", txtCourseName.Text.Trim());
                cmd.Parameters.AddWithValue("@code", txtCourseCode.Text.Trim().ToUpper());
                cmd.Parameters.AddWithValue("@sem", ddlSemester.SelectedValue);
                cmd.Parameters.AddWithValue("@year", int.Parse(txtYear.Text.Trim()));
                cmd.Parameters.AddWithValue("@max", int.Parse(txtMaxEnrollment.Text.Trim()));
                cmd.Parameters.AddWithValue("@cid", courseId);
                cmd.ExecuteNonQuery();
                con.Close();

                Response.Redirect("Courses.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "alert alert-danger d-block mb-3";
                lblMessage.Visible = true;
            }
        }
    }
}