using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EventManager
{
    public partial class email : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string subject = txtSubject.Text;
            string body = txtBody.Text;
            int batchYear = int.Parse(txtBatchYear.Text);

            List<string> emailList = new List<string>();

            // 🔌 1. Fetch emails from DB
            string connectionString = "Data Source=CHAITALI\\SQLEXPRESS;Initial Catalog=OnlineAlumni;Integrated Security=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Email FROM student WHERE PassingYear =@BatchYear ";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BatchYear", batchYear);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    emailList.Add(reader["Email"].ToString());
                }
            }

            // 📧 2. Send emails via Gmail SMTP
            foreach (string toEmail in emailList)
            {
                try
                {
                    MailMessage mail = new MailMessage();
                    mail.From = new MailAddress("Your Email Address");
                    mail.To.Add(toEmail);
                    mail.Subject = subject;
                    mail.Body = body;

                    SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                    smtp.Credentials = new NetworkCredential("Your Email Address", "Password");
                    smtp.EnableSsl = true;

                    smtp.Send(mail);
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Failed: " + ex.Message;
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }

            lblStatus.Text = "Emails sent successfully!";
        
    }
    }
}