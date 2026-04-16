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
    public partial class Submissions : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadSubmissions();
        }

        private void LoadSubmissions()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());
            string filter = Request.QueryString["aid"];

            string sql = @"SELECT s.SubmissionId, u.FullName AS StudentName, a.Title AS AssignmentTitle,
                           a.MaxMarks, c.CourseCode, s.SubmittedAt, s.IsLate, s.Status,
                           s.MarksObtained, s.FilePath, s.FileName
                           FROM Submissions s
                           INNER JOIN Users u ON s.StudentId=u.UserId
                           INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                           INNER JOIN Courses c ON a.CourseId=c.CourseId
                           WHERE c.TeacherId=@tid";

            if (!string.IsNullOrEmpty(filter))
                sql += " AND a.AssignmentId=@aid";

            sql += " ORDER BY s.SubmittedAt DESC";

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            if (!string.IsNullOrEmpty(filter))
                cmd.Parameters.AddWithValue("@aid", int.Parse(filter));

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            con.Close();

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
            }
            else
            {
                rptSubmissions.DataSource = dt;
                rptSubmissions.DataBind();
            }
        }

        protected void GradeSubmission_Command(object sender, CommandEventArgs e)
        {
            int submissionId = int.Parse(e.CommandArgument.ToString());

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand(@"SELECT s.SubmissionId, u.FullName, a.MaxMarks, s.FilePath, s.FileName
                                              FROM Submissions s
                                              INNER JOIN Users u ON s.StudentId=u.UserId
                                              INNER JOIN Assignments a ON s.AssignmentId=a.AssignmentId
                                              WHERE s.SubmissionId=@sid", con);
            cmd.Parameters.AddWithValue("@sid", submissionId);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                hdnSubmissionId.Value = submissionId.ToString();
                lblStudentName.Text = reader["FullName"].ToString();
                lblMaxMarks.Text = reader["MaxMarks"].ToString();
                hlFile.NavigateUrl = ResolveUrl("~/" + reader["FilePath"].ToString());
                hlFile.Text = reader["FileName"].ToString();
                pnlGrade.Visible = true;
            }
            reader.Close();
            con.Close();
        }

        protected void btnSubmitGrade_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int submissionId = int.Parse(hdnSubmissionId.Value);
            int marks = int.Parse(txtMarks.Text.Trim());
            string feedback = txtFeedback.Text.Trim();
            int gradedBy = int.Parse(Session["UserId"].ToString());

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand(@"UPDATE Submissions SET MarksObtained=@marks, Feedback=@fb,
                                              GradedAt=GETDATE(), GradedBy=@by, Status='Graded'
                                              WHERE SubmissionId=@sid", con);
            cmd.Parameters.AddWithValue("@marks", marks);
            cmd.Parameters.AddWithValue("@fb", feedback);
            cmd.Parameters.AddWithValue("@by", gradedBy);
            cmd.Parameters.AddWithValue("@sid", submissionId);
            cmd.ExecuteNonQuery();
            con.Close();

            pnlGrade.Visible = false;
            lblMessage.Text = "Grade submitted successfully.";
            lblMessage.CssClass = "alert alert-success d-block mb-3";
            lblMessage.Visible = true;
            LoadSubmissions();
        }

        protected void btnCancelGrade_Click(object sender, EventArgs e)
        {
            pnlGrade.Visible = false;
        }
    }
}