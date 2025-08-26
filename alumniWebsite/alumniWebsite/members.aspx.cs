using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace alumniWebsite
{
    public partial class members : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string searchQuery = TextBox1.Text.Trim();

            if (!string.IsNullOrEmpty(searchQuery))
            {
                string connString = @"Data Source=CHAITALI\SQLEXPRESS;Initial Catalog=alumni;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connString);
                SqlCommand cmd = new SqlCommand("SELECT FullName,Email,Mobile,PassingYear,Branch FROM Users WHERE FUllName LIKE @Search OR Branch LIKE @Search", conn);
                cmd.Parameters.AddWithValue("@Search", "%" + searchQuery + "%");

                try
                {
                    conn.Open();

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        gvResults.DataSource = dt;
                        gvResults.DataBind();
                    }
                    else
                    {
                        gvResults.DataSource = null;
                        gvResults.DataBind();
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "showAlert('No results found.');", true);
                    }
                }
                catch (Exception ex)
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('Error: {ex.Message.Replace("'", @"\'")}');", true);
                }
                finally
                {
                    cmd.Dispose();
                    conn.Close();
                }
            }
            else
            {
                gvResults.DataSource = null;
                gvResults.DataBind();
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "showAlert('Please enter a search term.');", true);
            }
        }

    }
}
