using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LMS.Master
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                phLoggedIn.Visible = true;
                phLoggedOut.Visible = false;

                string role = Session["Role"].ToString();
                if (role == "Teacher")
                    phTeacherNav.Visible = true;
                else if (role == "Student")
                    phStudentNav.Visible = true;
            }
            else
            {
                phLoggedIn.Visible = false;
                phLoggedOut.Visible = true;
            }
        }

        protected void lbtnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Account/Login.aspx");
        }
    }
}