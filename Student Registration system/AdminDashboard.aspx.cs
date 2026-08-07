using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class AdminDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
            {
                Response.Redirect("~/AdminLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                lblAdminName.Text =
                    Session["AdminName"].ToString();

                LoadDashboard();
            }
        }

        private void LoadDashboard()
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                lblTotalStudents.Text =
                    ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students");

                lblActiveStudents.Text =
                    ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students WHERE AccountStatus='Active'");

                lblInactiveStudents.Text =
                    ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students WHERE AccountStatus='Inactive'");

                lblPending.Text =
                    ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students WHERE ApprovalStatus='Pending'");

                lblApproved.Text =
                    ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students WHERE ApprovalStatus='Approved'");

                lblRejected.Text =
                    ExecuteCount(
                        connection,
                        "SELECT COUNT(*) FROM Students WHERE ApprovalStatus='Rejected'");
            }
        }
        protected async void btnTestEmail_Click(
    object sender,
    EventArgs e)
        {
            bool sent =
                await ResendEmailService.SendTestEmail(
                    "kedar0229@gmail.com");

            if (sent)
            {
                Response.Write("<script>alert('Email Sent Successfully');</script>");
            }
            else
            {
                Response.Write("<script>alert('Email Failed');</script>");
            }
        }
        private string ExecuteCount(
            SqlConnection connection,
            string query)
        {
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                return command.ExecuteScalar().ToString();
            }
        }

        protected void btnLogout_Click(
            object sender,
            EventArgs e)
        {
            Session.Clear();

            Session.Abandon();

            Response.Redirect("~/AdminLogin.aspx");
        }
    }
}