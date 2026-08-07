using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class CandidateApproval : Page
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
                LoadStudents();
            }
        }

        private void LoadStudents()
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
SELECT
StudentID,
FullName,
Email,
ApprovalStatus,
AccountStatus
FROM Students
ORDER BY RegistrationDate DESC";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    gvStudents.DataSource =
                        table;

                    gvStudents.DataBind();
                }
            }
        }
        protected void gvStudents_RowCommand(
      object sender,
      GridViewCommandEventArgs e)
        {
            int studentId =
                Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "Approve":

                    ApproveStudent(studentId);
                    break;

                case "Reject":

                    hfRejectStudentID.Value =
                        studentId.ToString();

                    txtRejectRemark.Text = "";

                    pnlReject.Visible = true;

                    break;

                case "Reset":

                    ResetStudent(studentId);
                    break;

                case "ToggleStatus":

                    ToggleStudentStatus(studentId);

                    break;
            }
        }
        private void ToggleStudentStatus(int studentId)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
UPDATE Students
SET
AccountStatus =
CASE
WHEN AccountStatus='Active'
THEN 'Inactive'
ELSE 'Active'
END,
LastModifiedDate=GETDATE()
WHERE StudentID=@StudentID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@StudentID",
                        studentId);

                    command.ExecuteNonQuery();
                }
            }

            LoadStudents();
        }
        private void ResetStudent(int studentId)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
UPDATE Students
SET
ApprovalStatus='Pending',
AccountStatus='Inactive',
RejectionRemark=NULL,
RejectedBy=NULL,
RejectedDate=NULL,
ApprovedBy=NULL,
ApprovedDate=NULL,
LastModifiedDate=GETDATE()
WHERE StudentID=@StudentID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@StudentID",
                        studentId);

                    command.ExecuteNonQuery();
                }
            }

            LoadStudents();
        }
        protected void btnConfirmReject_Click(
    object sender,
    EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRejectRemark.Text))
            {
                return;
            }

            RejectStudent(
                Convert.ToInt32(hfRejectStudentID.Value),
                txtRejectRemark.Text.Trim());

            pnlReject.Visible = false;

            LoadStudents();
        }
        protected void btnCancelReject_Click(
    object sender,
    EventArgs e)
        {
            pnlReject.Visible = false;
        }
        private void RejectStudent(
    int studentId,
    string remark)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            string studentName = "";
            string studentEmail = "";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                // =====================================
                // Get Student Name & Email
                // =====================================

                string getStudentQuery = @"
SELECT
    FullName,
    Email
FROM Students
WHERE StudentID=@StudentID";

                using (SqlCommand getCommand =
                    new SqlCommand(getStudentQuery, connection))
                {
                    getCommand.Parameters.AddWithValue(
                        "@StudentID",
                        studentId);

                    using (SqlDataReader reader =
                        getCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            studentName =
                                Convert.ToString(
                                    reader["FullName"]);

                            studentEmail =
                                Convert.ToString(
                                    reader["Email"]);
                        }
                    }
                }

                // =====================================
                // Reject Student
                // =====================================

                string updateQuery = @"
UPDATE Students
SET
    ApprovalStatus='Rejected',
    AccountStatus='Inactive',
    RejectionRemark=@Remark,
    RejectedBy=@RejectedBy,
    RejectedDate=GETDATE(),
    LastModifiedDate=GETDATE()
WHERE StudentID=@StudentID";

                using (SqlCommand updateCommand =
                    new SqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue(
                        "@StudentID",
                        studentId);

                    updateCommand.Parameters.AddWithValue(
                        "@Remark",
                        remark);

                    updateCommand.Parameters.AddWithValue(
                        "@RejectedBy",
                        Session["AdminName"].ToString());

                    updateCommand.ExecuteNonQuery();
                }
            }

            // =====================================
            // Send Rejection Email
            // =====================================

            if (!string.IsNullOrWhiteSpace(studentEmail))
            {
                EmailHelper.SendRejectionEmail(
                    studentEmail,
                    studentName,
                    remark);
            }
        }
        private void ApproveStudent(int studentId)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            string studentName = "";
            string studentEmail = "";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                // =====================================
                // Get Student Name & Email
                // =====================================

                string getStudentQuery = @"
SELECT
    FullName,
    Email
FROM Students
WHERE StudentID = @StudentID";

                using (SqlCommand getCommand =
                    new SqlCommand(getStudentQuery, connection))
                {
                    getCommand.Parameters.AddWithValue(
                        "@StudentID",
                        studentId);

                    using (SqlDataReader reader =
                        getCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            studentName =
                                Convert.ToString(
                                    reader["FullName"]);

                            studentEmail =
                                Convert.ToString(
                                    reader["Email"]);
                        }
                    }
                }

                // =====================================
                // Approve Student
                // =====================================

                string updateQuery = @"
UPDATE Students
SET
    ApprovalStatus = 'Approved',
    AccountStatus = 'Active',
    ApprovedBy = @ApprovedBy,
    ApprovedDate = GETDATE(),
    LastModifiedDate = GETDATE()
WHERE StudentID = @StudentID";

                using (SqlCommand updateCommand =
                    new SqlCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue(
                        "@StudentID",
                        studentId);

                    updateCommand.Parameters.AddWithValue(
                        "@ApprovedBy",
                        Session["AdminName"].ToString());

                    updateCommand.ExecuteNonQuery();
                }
            }

            // =====================================
            // Send Approval Email
            // =====================================

            if (!string.IsNullOrWhiteSpace(studentEmail))
            {
                EmailHelper.SendApprovalEmail(
                    studentEmail,
                    studentName);
            }

            // Refresh Grid
            LoadStudents();
        }
    }
}