using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace LMS.Student
{
    public partial class MyCourses : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadCourses();
        }

        private void LoadCourses()
        {
            int studentId = int.Parse(Session["UserId"].ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT c.CourseId, c.CourseName, c.CourseCode, c.Semester, c.Year,
                       u.FullName AS TeacherName,
                       (SELECT COUNT(*) FROM Assignments a WHERE a.CourseId=c.CourseId) AS AssignmentCount
                FROM Courses c
                INNER JOIN Users u ON c.TeacherId=u.UserId
                INNER JOIN Enrollments e ON e.CourseId=c.CourseId
                WHERE e.StudentId=@sid AND e.Status='Active' AND c.IsActive=1
                ORDER BY e.EnrollmentDate DESC", con);
            cmd.Parameters.AddWithValue("@sid", studentId);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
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
    }
}
