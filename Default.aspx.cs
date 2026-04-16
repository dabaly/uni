using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LMS
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Redirect already-logged-in users to their dashboard
            if (Session["UserId"] != null)
            {
                if (Session["Role"].ToString() == "Teacher")
                    Response.Redirect("~/Teacher/Dashboard.aspx");
                else
                    Response.Redirect("~/Student/Dashboard.aspx");
            }
        }
    }
}