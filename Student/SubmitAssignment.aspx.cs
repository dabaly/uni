using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.IO;

namespace LMS.Student
{
    public partial class SubmitAssignment : Page
    {
        string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\LMS.mdf;Integrated Security=True";
        int assignmentId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("~/Account/Login.aspx");

            if (Request.QueryString["aid"] == null)
                Response.Redirect("Assignments.aspx");

            assignmentId = int.Parse(Request.QueryString["aid"]);

            if (!IsPostBack)
                LoadAssignmentInfo();
        }

        private void LoadAssignmentInfo()
        {
            int studentId = int.Parse(Session["UserId"].ToString());

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            // Load assignment details
            SqlCommand cmd = new SqlCommand(@"SELECT a.Title, a.DueDate, a.MaxMarks, a.AllowedFileTypes, a.MaxFileSizeMB, c.CourseName, c.CourseCode
                                              FROM Assignments a
                                              INNER JOIN Courses c ON a.CourseId=c.CourseId
                                              WHERE a.AssignmentId=@aid", con);
            cmd.Parameters.AddWithValue("@aid", assignmentId);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                DateTime dueDate = Convert.ToDateTime(reader["DueDate"]);
                lblAssignmentInfo.Text = string.Format(
                    "<strong>{0}</strong> | {1} — {2} | Due: {3} | Max: {4} marks | Allowed: {5} | Max size: {6} MB",
                    reader["Title"], reader["CourseCode"], reader["CourseName"],
                    dueDate.ToString("MMM dd, yyyy HH:mm"),
                    reader["MaxMarks"], reader["AllowedFileTypes"], reader["MaxFileSizeMB"]);

                // Due date warning
                if (DateTime.Now > dueDate)
                {
                    lblDueWarning.Text = "This assignment is overdue! Your submission will be marked as late.";
                    lblDueWarning.Visible = true;
                }
                else if ((dueDate - DateTime.Now).TotalDays <= 1)
                {
                    lblDueWarning.Text = "This assignment is due very soon!";
                    lblDueWarning.Visible = true;
                }
            }
            reader.Close();

            // Check if already submitted
            SqlCommand checkCmd = new SqlCommand(@"SELECT SubmissionId, FileName, SubmittedAt, Status, MarksObtained, Feedback
                                                   FROM Submissions WHERE AssignmentId=@aid AND StudentId=@sid", con);
            checkCmd.Parameters.AddWithValue("@aid", assignmentId);
            checkCmd.Parameters.AddWithValue("@sid", studentId);
            SqlDataReader sr = checkCmd.ExecuteReader();

            if (sr.Read())
            {
                pnlAlreadySubmitted.Visible = true;
                pnlSubmitForm.Visible = false;
                lblSubmittedFile.Text = sr["FileName"].ToString();
                lblSubmittedDate.Text = Convert.ToDateTime(sr["SubmittedAt"]).ToString("MMM dd, yyyy HH:mm");
                lblSubmissionStatus.Text = sr["Status"].ToString();

                if (sr["Status"].ToString() == "Graded")
                {
                    pnlGradeInfo.Visible = true;
                    lblMarks.Text = sr["MarksObtained"].ToString();
                    lblFeedback.Text = sr["Feedback"].ToString();
                }
            }
            sr.Close();
            con.Close();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            if (!fuFile.HasFile)
            {
                lblMessage.Text = "Please select a file to upload.";
                lblMessage.CssClass = "alert alert-danger d-block mb-3";
                lblMessage.Visible = true;
                return;
            }

            int studentId = int.Parse(Session["UserId"].ToString());

            try
            {
                // Get assignment info for validation
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();
                SqlCommand infoCmd = new SqlCommand("SELECT DueDate, AllowedFileTypes, MaxFileSizeMB FROM Assignments WHERE AssignmentId=@aid", con);
                infoCmd.Parameters.AddWithValue("@aid", assignmentId);
                SqlDataReader infoReader = infoCmd.ExecuteReader();

                DateTime dueDate = DateTime.Now;
                string allowed = "PDF,DOCX,ZIP";
                int maxSizeMB = 20;

                if (infoReader.Read())
                {
                    dueDate = Convert.ToDateTime(infoReader["DueDate"]);
                    allowed = infoReader["AllowedFileTypes"].ToString();
                    maxSizeMB = Convert.ToInt32(infoReader["MaxFileSizeMB"]);
                }
                infoReader.Close();

                // Validate file extension
                string ext = Path.GetExtension(fuFile.FileName).TrimStart('.').ToUpper();
                if (!allowed.Contains(ext))
                {
                    lblMessage.Text = "File type not allowed. Allowed types: " + allowed;
                    lblMessage.CssClass = "alert alert-danger d-block mb-3";
                    lblMessage.Visible = true;
                    con.Close();
                    return;
                }

                // Validate file size
                if (fuFile.PostedFile.ContentLength > maxSizeMB * 1024 * 1024)
                {
                    lblMessage.Text = "File exceeds maximum allowed size of " + maxSizeMB + " MB.";
                    lblMessage.CssClass = "alert alert-danger d-block mb-3";
                    lblMessage.Visible = true;
                    con.Close();
                    return;
                }

                // Save file
                string uploadFolder = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(uploadFolder))
                    Directory.CreateDirectory(uploadFolder);

                string safeFileName = studentId + "_" + assignmentId + "_" + DateTime.Now.Ticks + "_" + fuFile.FileName;
                string savePath = Path.Combine(uploadFolder, safeFileName);
                fuFile.SaveAs(savePath);

                bool isLate = DateTime.Now > dueDate;

                SqlCommand cmd = new SqlCommand(@"INSERT INTO Submissions
                    (AssignmentId, StudentId, FilePath, FileName, FileSize, IsLate, Comments, Status)
                    VALUES (@aid, @sid, @fp, @fn, @fs, @late, @comments, 'Submitted')", con);
                cmd.Parameters.AddWithValue("@aid", assignmentId);
                cmd.Parameters.AddWithValue("@sid", studentId);
                cmd.Parameters.AddWithValue("@fp", "Uploads/" + safeFileName);
                cmd.Parameters.AddWithValue("@fn", fuFile.FileName);
                cmd.Parameters.AddWithValue("@fs", fuFile.PostedFile.ContentLength);
                cmd.Parameters.AddWithValue("@late", isLate);
                cmd.Parameters.AddWithValue("@comments", txtComments.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();

                Response.Redirect("MySubmissions.aspx");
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
