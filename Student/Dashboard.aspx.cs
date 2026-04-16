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
    public partial class Dashboard : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadDashboard();
        }

        private void LoadDashboard()
        {
            int studentId = int.Parse(Session["UserId"].ToString());
            lblName.Text = Session["FullName"].ToString();

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            // Enrolled courses
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Enrollments WHERE StudentId=@sid AND Status='Active'", con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            lblEnrolled.Text = cmd.ExecuteScalar().ToString();

            // Submitted assignments
            cmd = new SqlCommand("SELECT COUNT(*) FROM Submissions WHERE StudentId=@sid", con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            lblSubmitted.Text = cmd.ExecuteScalar().ToString();

            // Pending (assignments in enrolled courses not yet submitted)
            cmd = new SqlCommand(@"SELECT COUNT(*) FROM Assignments a
                                   INNER JOIN Courses c ON a.CourseId=c.CourseId
                                   INNER JOIN Enrollments e ON e.CourseId=c.CourseId
                                   WHERE e.StudentId=@sid AND e.Status='Active'
                                   AND a.DueDate >= GETDATE()
                                   AND a.AssignmentId NOT IN (SELECT AssignmentId FROM Submissions WHERE StudentId=@sid)", con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            lblPending.Text = cmd.ExecuteScalar().ToString();

            // Average score
            cmd = new SqlCommand("SELECT AVG(CAST(MarksObtained AS FLOAT)) FROM Submissions WHERE StudentId=@sid AND Status='Graded'", con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            object avg = cmd.ExecuteScalar();
            lblAverage.Text = (avg != DBNull.Value && avg != null) ? Math.Round(Convert.ToDouble(avg), 1) + "%" : "N/A";

            // Urgent assignments
            cmd = new SqlCommand(@"SELECT TOP 5 a.AssignmentId, a.Title, a.DueDate, a.MaxMarks, c.CourseCode
                                   FROM Assignments a
                                   INNER JOIN Courses c ON a.CourseId=c.CourseId
                                   INNER JOIN Enrollments e ON e.CourseId=c.CourseId
                                   WHERE e.StudentId=@sid AND e.Status='Active'
                                   AND a.AssignmentId NOT IN (SELECT AssignmentId FROM Submissions WHERE StudentId=@sid)
                                   ORDER BY a.DueDate ASC", con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            gvUrgent.DataSource = dt;
            gvUrgent.DataBind();

            // Recent grades
            cmd = new SqlCommand(@"SELECT TOP 5 a.Title, c.CourseCode, s.MarksObtained, a.MaxMarks
                                   FROM Submissions s
                                   INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                   INNER JOIN Courses c ON a.CourseId=c.CourseId
                                   WHERE s.StudentId=@sid AND s.Status='Graded'
                                   ORDER BY s.GradedAt DESC", con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            DataTable dtGrades = new DataTable();
            new SqlDataAdapter(cmd).Fill(dtGrades);
            gvGrades.DataSource = dtGrades;
            gvGrades.DataBind();

            con.Close();
        }
    }
}