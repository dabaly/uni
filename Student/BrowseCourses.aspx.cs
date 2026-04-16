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
    public partial class BrowseCourses : Page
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

            // Show courses student hasn't enrolled in yet
            SqlCommand cmd = new SqlCommand(@"
                SELECT c.CourseId, c.CourseName, c.CourseCode, c.Semester, c.Year, c.MaxEnrollment,
                       u.FullName AS TeacherName,
                       (SELECT COUNT(*) FROM Enrollments e2 WHERE e2.CourseId=c.CourseId AND e2.Status='Active') AS EnrolledCount
                FROM Courses c
                INNER JOIN Users u ON c.TeacherId=u.UserId
                WHERE c.IsActive=1
                AND c.CourseId NOT IN (SELECT CourseId FROM Enrollments WHERE StudentId=@sid AND Status='Active')
                ORDER BY c.CreatedAt DESC", con);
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

        protected void Enroll_Command(object sender, CommandEventArgs e)
        {
            int courseId = int.Parse(e.CommandArgument.ToString());
            int studentId = int.Parse(Session["UserId"].ToString());

            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                // Check max enrollment
                SqlCommand checkCmd = new SqlCommand(@"SELECT MaxEnrollment,
                    (SELECT COUNT(*) FROM Enrollments WHERE CourseId=@cid AND Status='Active') AS CurrentCount
                    FROM Courses WHERE CourseId=@cid", con);
                checkCmd.Parameters.AddWithValue("@cid", courseId);
                SqlDataReader reader = checkCmd.ExecuteReader();

                if (reader.Read())
                {
                    int max = (int)reader["MaxEnrollment"];
                    int current = (int)reader["CurrentCount"];
                    reader.Close();

                    if (current >= max)
                    {
                        lblMessage.Text = "This course is full and cannot accept more enrollments.";
                        lblMessage.CssClass = "alert alert-warning d-block mb-3";
                        lblMessage.Visible = true;
                        con.Close();
                        return;
                    }
                }
                else { reader.Close(); }

                SqlCommand cmd = new SqlCommand("INSERT INTO Enrollments (StudentId, CourseId) VALUES (@sid, @cid)", con);
                cmd.Parameters.AddWithValue("@sid", studentId);
                cmd.Parameters.AddWithValue("@cid", courseId);
                cmd.ExecuteNonQuery();
                con.Close();

                lblMessage.Text = "Successfully enrolled! Go to My Courses to view your assignments.";
                lblMessage.CssClass = "alert alert-success d-block mb-3";
                lblMessage.Visible = true;
                LoadCourses();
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
