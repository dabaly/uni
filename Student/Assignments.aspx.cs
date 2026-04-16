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
    public partial class Assignments : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadAssignments();
        }

        private void LoadAssignments()
        {
            int studentId = int.Parse(Session["UserId"].ToString());
            string courseFilter = Request.QueryString["cid"];

            string sql = @"SELECT a.AssignmentId, a.Title, a.DueDate, a.MaxMarks, c.CourseCode,
                           s.Status
                           FROM Assignments a
                           INNER JOIN Courses c ON a.CourseId=c.CourseId
                           INNER JOIN Enrollments e ON e.CourseId=c.CourseId
                           LEFT JOIN Submissions s ON s.AssignmentId=a.AssignmentId AND s.StudentId=@sid
                           WHERE e.StudentId=@sid AND e.Status='Active'";

            if (!string.IsNullOrEmpty(courseFilter))
                sql += " AND c.CourseId=@cid";

            sql += " ORDER BY a.DueDate ASC";

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid", studentId);
            if (!string.IsNullOrEmpty(courseFilter))
                cmd.Parameters.AddWithValue("@cid", int.Parse(courseFilter));

            DataTable dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            con.Close();

            if (dt.Rows.Count == 0)
            {
                lblEmpty.Visible = true;
                rptAssignments.Visible = false;
            }
            else
            {
                rptAssignments.DataSource = dt;
                rptAssignments.DataBind();
            }
        }

        public string GetRowClass(DateTime dueDate)
        {
            if (DateTime.Now > dueDate) return "row-overdue";
            if ((dueDate - DateTime.Now).TotalDays <= 2) return "row-due-soon";
            return "";
        }
    }
}
