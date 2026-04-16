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
    public partial class MyGrades : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadGrades();
        }

        private void LoadGrades()
        {
            int studentId = int.Parse(Session["UserId"].ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            // Average
            SqlCommand avgCmd = new SqlCommand(@"SELECT AVG(CAST(MarksObtained AS FLOAT) / MaxMarks * 100)
                                                 FROM Submissions s
                                                 INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                                 WHERE s.StudentId=@sid AND s.Status='Graded'", con);
            avgCmd.Parameters.AddWithValue("@sid", studentId);
            object avg = avgCmd.ExecuteScalar();
            lblAverage.Text = (avg != DBNull.Value && avg != null)
                ? Math.Round(Convert.ToDouble(avg), 1) + "% (" + GetLetterGrade(Convert.ToDouble(avg)) + ")"
                : "N/A";

            // Grades list
            SqlCommand cmd = new SqlCommand(@"SELECT a.Title, c.CourseCode, s.MarksObtained,
                                             a.MaxMarks, s.GradedAt, s.Feedback
                                             FROM Submissions s
                                             INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                             INNER JOIN Courses c ON a.CourseId=c.CourseId
                                             WHERE s.StudentId=@sid AND s.Status='Graded'
                                             ORDER BY s.GradedAt DESC", con);
            cmd.Parameters.AddWithValue("@sid", studentId);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            con.Close();

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
                rptGrades.Visible = false;
            }
            else
            {
                rptGrades.DataSource = dt;
                rptGrades.DataBind();
            }
        }

        public string GetLetterGrade(double percentage)
        {
            if (percentage >= 90) return "A";
            if (percentage >= 80) return "B+";
            if (percentage >= 70) return "B";
            if (percentage >= 60) return "C+";
            if (percentage >= 50) return "C";
            return "F";
        }
    }
}
