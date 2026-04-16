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
    public partial class Assignments : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadAssignments();
        }

        private void LoadAssignments()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(@"
                SELECT a.AssignmentId, a.Title, a.DueDate, a.MaxMarks,
                       c.CourseCode,
                       (SELECT COUNT(*) FROM Submissions s WHERE s.AssignmentId=a.AssignmentId) AS SubCount
                FROM Assignments a
                INNER JOIN Courses c ON a.CourseId=c.CourseId
                WHERE c.TeacherId=@tid
                ORDER BY a.DueDate DESC", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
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

        // Returns CSS class for row coloring based on due date
        public string GetRowClass(DateTime dueDate)
        {
            if (DateTime.Now > dueDate) return "row-overdue";
            if ((dueDate - DateTime.Now).TotalDays <= 2) return "row-due-soon";
            return "";
        }

        protected void DeleteAssignment_Command(object sender, CommandEventArgs e)
        {
            int assignmentId = int.Parse(e.CommandArgument.ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Assignments WHERE AssignmentId=@aid", con);
            cmd.Parameters.AddWithValue("@aid", assignmentId);
            cmd.ExecuteNonQuery();
            con.Close();

            lblMessage.Text = "Assignment deleted.";
            lblMessage.CssClass = "alert alert-success d-block mb-3";
            lblMessage.Visible = true;
            LoadAssignments();
        }
    }
}