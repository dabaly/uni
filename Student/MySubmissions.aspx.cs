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
    public partial class MySubmissions : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadSubmissions();
        }

        private void LoadSubmissions()
        {
            int studentId = int.Parse(Session["UserId"].ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(@"SELECT s.SubmissionId, a.Title, c.CourseCode,
                                             s.FilePath, s.FileName, s.SubmittedAt,
                                             s.IsLate, s.Status, s.MarksObtained, a.MaxMarks
                                             FROM Submissions s
                                             INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                             INNER JOIN Courses c ON a.CourseId=c.CourseId
                                             WHERE s.StudentId=@sid
                                             ORDER BY s.SubmittedAt DESC", con);
            cmd.Parameters.AddWithValue("@sid", studentId);

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            con.Close();

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
                rptSubmissions.Visible = false;
            }
            else
            {
                rptSubmissions.DataSource = dt;
                rptSubmissions.DataBind();
            }
        }
    }
}
