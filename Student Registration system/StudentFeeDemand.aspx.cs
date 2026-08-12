using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class StudentFeeDemand : Page
    {
        private string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["StudentDBConnection"]
                    .ConnectionString;
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
            {
                Response.Redirect("~/AdminLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadFeeStructures();
                LoadGeneratedDemands();
            }
        }


        // ==========================================
        // LOAD ACTIVE FEE STRUCTURES
        // ==========================================

        private void LoadFeeStructures()
        {
            string query = @"
SELECT
    FeeStructureID,
    AcademicYear,
    Institute,
    Course,
    Semester,
    StudentCategory,
    FeeType,
    FeeAmount,
    DueDate
FROM FeeStructures
WHERE IsActive = 1
ORDER BY AcademicYear DESC, FeeStructureID DESC";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    ddlFeeStructure.Items.Clear();

                    ddlFeeStructure.Items.Add(
                        new System.Web.UI.WebControls.ListItem(
                            "-- Select Fee Structure --",
                            ""));

                    foreach (DataRow row in table.Rows)
                    {
                        string text =
                            row["AcademicYear"].ToString()
                            + " | "
                            + row["Course"].ToString()
                            + " | Semester "
                            + row["Semester"].ToString()
                            + " | "
                            + row["StudentCategory"].ToString()
                            + " | "
                            + row["FeeType"].ToString()
                            + " | ₹"
                            + Convert.ToDecimal(
                                row["FeeAmount"])
                                .ToString("N2");

                        ddlFeeStructure.Items.Add(
                            new System.Web.UI.WebControls.ListItem(
                                text,
                                row["FeeStructureID"].ToString()));
                    }
                }
            }
        }


        // ==========================================
        // LOAD ELIGIBLE STUDENTS
        // ==========================================

        protected void btnLoadStudents_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlFeeStructure.SelectedValue))
            {
                ShowMessage(
                    "Please select a fee structure.",
                    false);

                return;
            }

            int feeStructureID =
                Convert.ToInt32(
                    ddlFeeStructure.SelectedValue);


            string query = @"
SELECT
    StudentID,
    FullName,
    Course,
    Semester,
    ApprovalStatus,
    AccountStatus
FROM Students
WHERE ApprovalStatus = 'Approved'
AND AccountStatus = 'Active'
AND Course =
(
    SELECT Course
    FROM FeeStructures
    WHERE FeeStructureID = @FeeStructureID
)
AND Semester =
(
    SELECT Semester
    FROM FeeStructures
    WHERE FeeStructureID = @FeeStructureID
)
ORDER BY StudentID";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@FeeStructureID",
                        feeStructureID);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        DataTable table =
                            new DataTable();

                        adapter.Fill(table);

                        gvStudents.DataSource =
                            table;

                        gvStudents.DataBind();

                        btnGenerateDemand.Visible =
                            table.Rows.Count > 0;

                        if (table.Rows.Count == 0)
                        {
                            ShowMessage(
                                "No approved and active students found for this fee structure.",
                                false);
                        }
                        else
                        {
                            ShowMessage(
                                table.Rows.Count
                                + " eligible student(s) found.",
                                true);
                        }
                    }
                }
            }
        }


        // ==========================================
        // GENERATE FEE DEMAND
        // ==========================================

        protected void btnGenerateDemand_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlFeeStructure.SelectedValue))
            {
                ShowMessage(
                    "Please select a fee structure.",
                    false);

                return;
            }


            int feeStructureID =
                Convert.ToInt32(
                    ddlFeeStructure.SelectedValue);


            string query = @"

INSERT INTO StudentFeeDemands
(
    StudentID,
    FeeStructureID,
    TotalPayableAmount,
    ScholarshipAmount,
    DiscountAmount,
    LateFeeAmount,
    NetPayableAmount,
    AmountPaid,
    OutstandingAmount,
    PaymentStatus,
    GeneratedDate,
    DueDate
)
SELECT
    S.StudentID,

    F.FeeStructureID,

    F.FeeAmount,

    0,

    0,

    0,

    F.FeeAmount,

    0,

    F.FeeAmount,

    'Pending',

    GETDATE(),

    F.DueDate

FROM Students S

INNER JOIN FeeStructures F
    ON F.FeeStructureID = @FeeStructureID

WHERE S.ApprovalStatus = 'Approved'

AND S.AccountStatus = 'Active'

AND S.Course = F.Course

AND S.Semester = F.Semester

AND NOT EXISTS
(
    SELECT 1
    FROM StudentFeeDemands D
    WHERE D.StudentID = S.StudentID
    AND D.FeeStructureID = F.FeeStructureID
);";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@FeeStructureID",
                        feeStructureID);

                    connection.Open();

                    int inserted =
                        command.ExecuteNonQuery();

                    if (inserted > 0)
                    {
                        ShowMessage(
                            inserted
                            + " fee demand(s) generated successfully.",
                            true);
                    }
                    else
                    {
                        ShowMessage(
                            "No new fee demands were generated. They may already exist.",
                            false);
                    }
                }
            }


            LoadGeneratedDemands();
        }


        // ==========================================
        // LOAD GENERATED DEMANDS
        // ==========================================

        private void LoadGeneratedDemands()
        {
            string query = @"
SELECT
    D.FeeDemandID,
    D.StudentID,
    S.FullName,
    S.Course,
    S.Semester,
    D.TotalPayableAmount,
    D.ScholarshipAmount,
    D.DiscountAmount,
    D.LateFeeAmount,
    D.NetPayableAmount,
    D.AmountPaid,
    D.OutstandingAmount,
    D.PaymentStatus,
    D.DueDate
FROM StudentFeeDemands D

INNER JOIN Students S
    ON D.StudentID = S.StudentID

ORDER BY D.FeeDemandID DESC";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(
                        query,
                        connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    gvFeeDemands.DataSource =
                        table;

                    gvFeeDemands.DataBind();
                }
            }
        }


        // ==========================================
        // MESSAGE
        // ==========================================

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.ForeColor =
                success
                    ? System.Drawing.Color.Green
                    : System.Drawing.Color.Red;

            lblMessage.Text =
                message;
        }
    }
}