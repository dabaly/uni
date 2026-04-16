using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LMS.Teacher
{
    public partial class Dashboard : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());
            lblName.Text = Session["FullName"].ToString();

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            // Courses count
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Courses WHERE TeacherId=@tid AND IsActive=1", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            lblCourseCount.Text = cmd.ExecuteScalar().ToString();

            // Assignments count
            cmd = new SqlCommand("SELECT COUNT(*) FROM Assignments a INNER JOIN Courses c ON a.CourseId=c.CourseId WHERE c.TeacherId=@tid", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            lblAssignmentCount.Text = cmd.ExecuteScalar().ToString();

            // Pending submissions (Submitted, not yet graded)
            cmd = new SqlCommand(@"SELECT COUNT(*) FROM Submissions s
                                   INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                   INNER JOIN Courses c ON a.CourseId=c.CourseId
                                   WHERE c.TeacherId=@tid AND s.Status='Submitted'", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            lblPendingCount.Text = cmd.ExecuteScalar().ToString();

            // Total students enrolled in teacher's courses
            cmd = new SqlCommand(@"SELECT COUNT(DISTINCT e.StudentId) FROM Enrollments e
                                   INNER JOIN Courses c ON e.CourseId=c.CourseId
                                   WHERE c.TeacherId=@tid", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            lblStudentCount.Text = cmd.ExecuteScalar().ToString();

            // Recent pending submissions
            cmd = new SqlCommand(@"SELECT TOP 10 s.SubmissionId,
                                   u.FullName AS StudentName,
                                   a.Title AS AssignmentTitle,
                                   c.CourseName,
                                   s.SubmittedAt
                                   FROM Submissions s
                                   INNER JOIN Users u ON s.StudentId=u.UserId
                                   INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                   INNER JOIN Courses c ON a.CourseId=c.CourseId
                                   WHERE c.TeacherId=@tid AND s.Status='Submitted'
                                   ORDER BY s.SubmittedAt DESC", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            SqlDataReader reader = cmd.ExecuteReader();
            gvRecentSubmissions.DataSource = reader;
            gvRecentSubmissions.DataBind();
            reader.Close();

            con.Close();
        }
    }
}