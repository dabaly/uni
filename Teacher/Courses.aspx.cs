using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace LMS.Teacher
{
    public partial class Courses : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadCourses();
        }

        private void LoadCourses()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT c.CourseId, c.CourseName, c.CourseCode, c.Semester, c.Year, c.MaxEnrollment,
                    (SELECT COUNT(*) FROM Enrollments e WHERE e.CourseId=c.CourseId AND e.Status='Active') AS EnrolledCount,
                    (SELECT COUNT(*) FROM Assignments a WHERE a.CourseId=c.CourseId) AS AssignmentCount
                FROM Courses c
                WHERE c.TeacherId=@tid AND c.IsActive=1
                ORDER BY c.CreatedAt DESC", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
                rptCourses.Visible = false;
            }
            else
            {
                rptCourses.DataSource = dt;
                rptCourses.DataBind();
            }
        }

        protected void DeleteCourse_Command(object sender, CommandEventArgs e)
        {
            int courseId = int.Parse(e.CommandArgument.ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand("UPDATE Courses SET IsActive=0 WHERE CourseId=@cid", con);
            cmd.Parameters.AddWithValue("@cid", courseId);
            cmd.ExecuteNonQuery();
            con.Close();

            lblMessage.Text = "Course deleted successfully.";
            lblMessage.CssClass = "alert alert-success d-block mb-3";
            lblMessage.Visible = true;
            LoadCourses();
        }
    }
}