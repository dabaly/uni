using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LMS.Teacher
{
    public partial class CreateCourse : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string courseName = txtCourseName.Text.Trim();
            string courseCode = txtCourseCode.Text.Trim().ToUpper();
            string semester = ddlSemester.SelectedValue;
            int year = int.Parse(txtYear.Text.Trim());
            int maxEnroll = int.Parse(txtMaxEnrollment.Text.Trim());
            int teacherId = int.Parse(Session["UserId"].ToString());

            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                // Check unique course code
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Courses WHERE CourseCode=@code", con);
                checkCmd.Parameters.AddWithValue("@code", courseCode);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    lblMessage.Text = "Course code already exists. Please use a different code.";
                    lblMessage.CssClass = "alert alert-danger d-block mb-3";
                    lblMessage.Visible = true;
                    con.Close();
                    return;
                }

                SqlCommand cmd = new SqlCommand(@"INSERT INTO Courses (CourseName, CourseCode, TeacherId, Semester, Year, MaxEnrollment)
                                                  VALUES (@name, @code, @tid, @sem, @year, @max)", con);
                cmd.Parameters.AddWithValue("@name", courseName);
                cmd.Parameters.AddWithValue("@code", courseCode);
                cmd.Parameters.AddWithValue("@tid", teacherId);
                cmd.Parameters.AddWithValue("@sem", semester);
                cmd.Parameters.AddWithValue("@year", year);
                cmd.Parameters.AddWithValue("@max", maxEnroll);
                cmd.ExecuteNonQuery();
                con.Close();

                Response.Redirect("Courses.aspx?created=1");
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