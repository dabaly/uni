using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace LMS.Teacher
{
    public partial class CreateAssignment : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("~/Account/Login.aspx");

            if (!IsPostBack)
                LoadCourses();
        }

        private void LoadCourses()
        {
            int teacherId = int.Parse(Session["UserId"].ToString());
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT CourseId, CourseCode + ' - ' + CourseName AS DisplayName FROM Courses WHERE TeacherId=@tid AND IsActive=1", con);
            cmd.Parameters.AddWithValue("@tid", teacherId);
            SqlDataReader reader = cmd.ExecuteReader();

            ddlCourse.Items.Clear();
            ddlCourse.Items.Add(new System.Web.UI.WebControls.ListItem("-- Select Course --", ""));
            while (reader.Read())
                ddlCourse.Items.Add(new System.Web.UI.WebControls.ListItem(reader["DisplayName"].ToString(), reader["CourseId"].ToString()));

            reader.Close();
            con.Close();
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // Allowed file types string
            List<string> types = new List<string>();
            if (chkPDF.Checked) types.Add("PDF");
            if (chkDOCX.Checked) types.Add("DOCX");
            if (chkZIP.Checked) types.Add("ZIP");
            if (chkPPT.Checked) types.Add("PPTX");
            if (chkXLSX.Checked) types.Add("XLSX");
            string allowedTypes = types.Count > 0 ? string.Join(",", types) : "PDF";

            // Combine date and time
            DateTime dueDate = DateTime.Parse(txtDueDate.Text + " " + txtDueTime.Text);

            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                SqlCommand cmd = new SqlCommand(@"INSERT INTO Assignments (CourseId, Title, Description, DueDate, MaxMarks, AllowedFileTypes, MaxFileSizeMB)
                                                  VALUES (@cid, @title, @desc, @due, @marks, @types, @size)", con);
                cmd.Parameters.AddWithValue("@cid", int.Parse(ddlCourse.SelectedValue));
                cmd.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@due", dueDate);
                cmd.Parameters.AddWithValue("@marks", int.Parse(txtMaxMarks.Text.Trim()));
                cmd.Parameters.AddWithValue("@types", allowedTypes);
                cmd.Parameters.AddWithValue("@size", int.Parse(ddlMaxSize.SelectedValue));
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