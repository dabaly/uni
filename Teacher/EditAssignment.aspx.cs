using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LMS.Teacher
{
    public partial class EditAssignment : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";
        int assignmentId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (Request.QueryString["id"] == null)
                Response.Redirect("Assignments.aspx");

            assignmentId = int.Parse(Request.QueryString["id"]);

            if (!IsPostBack)
                LoadAssignment();
        }

        private void LoadAssignment()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT * FROM Assignments WHERE AssignmentId=@aid", con);
            cmd.Parameters.AddWithValue("@aid", assignmentId);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                txtTitle.Text = reader["Title"].ToString();
                txtDescription.Text = reader["Description"].ToString();
                txtMaxMarks.Text = reader["MaxMarks"].ToString();
                DateTime due = Convert.ToDateTime(reader["DueDate"]);
                txtDueDate.Text = due.ToString("yyyy-MM-dd");
                txtDueTime.Text = due.ToString("HH:mm");
            }
            reader.Close();
            con.Close();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            DateTime dueDate = DateTime.Parse(txtDueDate.Text + " " + txtDueTime.Text);

            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                SqlCommand cmd = new SqlCommand(@"UPDATE Assignments SET Title=@title, Description=@desc,
                                                  DueDate=@due, MaxMarks=@marks WHERE AssignmentId=@aid", con);
                cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@due", dueDate);
                cmd.Parameters.AddWithValue("@marks", int.Parse(txtMaxMarks.Text.Trim()));
                cmd.Parameters.AddWithValue("@aid", assignmentId);
                cmd.ExecuteNonQuery();
                con.Close();

                Response.Redirect("Assignments.aspx");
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