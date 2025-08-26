using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alumniWebsite
{
    public partial class redirect : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["loginSuccess"] == "true")
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Login Successful!');", true);
                }
            }
        }
    }
}