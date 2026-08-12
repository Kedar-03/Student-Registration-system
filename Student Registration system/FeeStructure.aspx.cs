using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class FeeStructure : Page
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
            }
        }


        // ==========================================
        // SAVE
        // ==========================================

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            decimal feeAmount;
            decimal lateFeeAmount;

            if (!decimal.TryParse(
                txtFeeAmount.Text.Trim(),
                out feeAmount))
            {
                ShowMessage(
                    "Please enter a valid fee amount.",
                    false);

                return;
            }

            if (!decimal.TryParse(
                txtLateFeeAmount.Text.Trim(),
                out lateFeeAmount))
            {
                lateFeeAmount = 0;
            }

            int installmentCount =
                Convert.ToInt32(ddlInstallment.SelectedValue);

            bool isInstallment =
                installmentCount > 0;

            bool isActive =
                ddlStatus.SelectedValue == "1";

            DateTime dueDate;

            if (!DateTime.TryParse(
                txtDueDate.Text,
                out dueDate))
            {
                ShowMessage(
                    "Please enter a valid due date.",
                    false);

                return;
            }


            string query = @"
INSERT INTO FeeStructures
(
    AcademicYear,
    Institute,
    Course,
    Semester,
    StudentCategory,
    FeeType,
    FeeAmount,
    DueDate,
    IsInstallment,
    InstallmentCount,
    LateFeeType,
    LateFeeAmount,
    IsActive,
    CreatedDate,
    CreatedBy
)
VALUES
(
    @AcademicYear,
    @Institute,
    @Course,
    @Semester,
    @StudentCategory,
    @FeeType,
    @FeeAmount,
    @DueDate,
    @IsInstallment,
    @InstallmentCount,
    @LateFeeType,
    @LateFeeAmount,
    @IsActive,
    GETDATE(),
    @CreatedBy
)";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AcademicYear",
                        txtAcademicYear.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Institute",
                        txtInstitute.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Course",
                        ddlCourse.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@Semester",
                        ddlSemester.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@StudentCategory",
                        ddlStudentCategory.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@FeeType",
                        ddlFeeType.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@FeeAmount",
                        feeAmount);

                    command.Parameters.AddWithValue(
                        "@DueDate",
                        dueDate);

                    command.Parameters.AddWithValue(
                        "@IsInstallment",
                        isInstallment);

                    command.Parameters.AddWithValue(
                        "@InstallmentCount",
                        isInstallment
                            ? (object)installmentCount
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@LateFeeType",
                        string.IsNullOrEmpty(
                            ddlLateFeeType.SelectedValue)
                            ? (object)DBNull.Value
                            : ddlLateFeeType.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@LateFeeAmount",
                        lateFeeAmount);

                    command.Parameters.AddWithValue(
                        "@IsActive",
                        isActive);

                    command.Parameters.AddWithValue(
                        "@CreatedBy",
                        Session["AdminName"] != null
                            ? Session["AdminName"].ToString()
                            : "Administrator");

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }

            ShowMessage(
                "Fee structure saved successfully.",
                true);

            ResetForm();

            LoadFeeStructures();
        }


        // ==========================================
        // EDIT / DELETE
        // ==========================================

        protected void gvFeeStructures_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int feeStructureID;

            if (!int.TryParse(
                Convert.ToString(e.CommandArgument),
                out feeStructureID))
            {
                return;
            }


            if (e.CommandName == "EditFee")
            {
                LoadFeeStructure(feeStructureID);
            }


            if (e.CommandName == "DeleteFee")
            {
                DeleteFeeStructure(feeStructureID);
            }
        }


        // ==========================================
        // LOAD ONE RECORD
        // ==========================================

        private void LoadFeeStructure(
            int feeStructureID)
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
    DueDate,
    IsInstallment,
    InstallmentCount,
    LateFeeType,
    LateFeeAmount,
    IsActive
FROM FeeStructures
WHERE FeeStructureID = @FeeStructureID";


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

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            hfFeeStructureID.Value =
                                reader["FeeStructureID"]
                                .ToString();

                            txtAcademicYear.Text =
                                reader["AcademicYear"]
                                .ToString();

                            txtInstitute.Text =
                                reader["Institute"]
                                .ToString();

                            ddlCourse.SelectedValue =
                                reader["Course"]
                                .ToString();

                            ddlSemester.SelectedValue =
                                reader["Semester"]
                                .ToString();

                            ddlStudentCategory.SelectedValue =
                                reader["StudentCategory"]
                                .ToString();

                            ddlFeeType.SelectedValue =
                                reader["FeeType"]
                                .ToString();

                            txtFeeAmount.Text =
                                reader["FeeAmount"]
                                .ToString();

                            DateTime dueDate =
                                Convert.ToDateTime(
                                    reader["DueDate"]);

                            txtDueDate.Text =
                                dueDate.ToString("yyyy-MM-dd");

                            bool isInstallment =
                                Convert.ToBoolean(
                                    reader["IsInstallment"]);

                            ddlInstallment.SelectedValue =
                                isInstallment
                                    ? reader["InstallmentCount"].ToString()
                                    : "0";

                            ddlLateFeeType.SelectedValue =
                                reader["LateFeeType"] == DBNull.Value
                                    ? ""
                                    : reader["LateFeeType"].ToString();

                            txtLateFeeAmount.Text =
                                reader["LateFeeAmount"].ToString();

                            ddlStatus.SelectedValue =
                                Convert.ToBoolean(
                                    reader["IsActive"])
                                    ? "1"
                                    : "0";

                            btnSave.Visible = false;
                            btnUpdate.Visible = true;
                        }
                    }
                }
            }
        }


        // ==========================================
        // UPDATE
        // ==========================================

        protected void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                hfFeeStructureID.Value))
            {
                ShowMessage(
                    "Please select a fee structure to update.",
                    false);

                return;
            }

            if (!ValidateForm())
            {
                return;
            }

            decimal feeAmount;
            decimal lateFeeAmount;

            if (!decimal.TryParse(
                txtFeeAmount.Text.Trim(),
                out feeAmount))
            {
                ShowMessage(
                    "Please enter a valid fee amount.",
                    false);

                return;
            }

            if (!decimal.TryParse(
                txtLateFeeAmount.Text.Trim(),
                out lateFeeAmount))
            {
                lateFeeAmount = 0;
            }

            DateTime dueDate;

            if (!DateTime.TryParse(
                txtDueDate.Text,
                out dueDate))
            {
                ShowMessage(
                    "Please enter a valid due date.",
                    false);

                return;
            }

            int installmentCount =
                Convert.ToInt32(
                    ddlInstallment.SelectedValue);

            bool isInstallment =
                installmentCount > 0;

            bool isActive =
                ddlStatus.SelectedValue == "1";


            string query = @"
UPDATE FeeStructures
SET
    AcademicYear = @AcademicYear,
    Institute = @Institute,
    Course = @Course,
    Semester = @Semester,
    StudentCategory = @StudentCategory,
    FeeType = @FeeType,
    FeeAmount = @FeeAmount,
    DueDate = @DueDate,
    IsInstallment = @IsInstallment,
    InstallmentCount = @InstallmentCount,
    LateFeeType = @LateFeeType,
    LateFeeAmount = @LateFeeAmount,
    IsActive = @IsActive,
    ModifiedDate = GETDATE()
WHERE FeeStructureID = @FeeStructureID";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@AcademicYear",
                        txtAcademicYear.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Institute",
                        txtInstitute.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Course",
                        ddlCourse.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@Semester",
                        ddlSemester.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@StudentCategory",
                        ddlStudentCategory.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@FeeType",
                        ddlFeeType.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@FeeAmount",
                        feeAmount);

                    command.Parameters.AddWithValue(
                        "@DueDate",
                        dueDate);

                    command.Parameters.AddWithValue(
                        "@IsInstallment",
                        isInstallment);

                    command.Parameters.AddWithValue(
                        "@InstallmentCount",
                        isInstallment
                            ? (object)installmentCount
                            : DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@LateFeeType",
                        string.IsNullOrEmpty(
                            ddlLateFeeType.SelectedValue)
                            ? (object)DBNull.Value
                            : ddlLateFeeType.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@LateFeeAmount",
                        lateFeeAmount);

                    command.Parameters.AddWithValue(
                        "@IsActive",
                        isActive);

                    command.Parameters.AddWithValue(
                        "@FeeStructureID",
                        Convert.ToInt32(
                            hfFeeStructureID.Value));

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }

            ShowMessage(
                "Fee structure updated successfully.",
                true);

            ResetForm();

            LoadFeeStructures();
        }


        // ==========================================
        // DELETE
        // ==========================================

        private void DeleteFeeStructure(
            int feeStructureID)
        {
            string query = @"
DELETE FROM FeeStructures
WHERE FeeStructureID = @FeeStructureID";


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

                    command.ExecuteNonQuery();
                }
            }

            ShowMessage(
                "Fee structure deleted successfully.",
                true);

            LoadFeeStructures();
        }


        // ==========================================
        // LOAD GRID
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
    DueDate,
    LateFeeAmount,
    IsActive
FROM FeeStructures
ORDER BY FeeStructureID DESC";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    gvFeeStructures.DataSource =
                        table;

                    gvFeeStructures.DataBind();
                }
            }
        }


        // ==========================================
        // VALIDATION
        // ==========================================

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(
                txtAcademicYear.Text))
            {
                ShowMessage(
                    "Academic Year is required.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                txtInstitute.Text))
            {
                ShowMessage(
                    "Institute is required.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                ddlCourse.SelectedValue))
            {
                ShowMessage(
                    "Please select a course.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                ddlSemester.SelectedValue))
            {
                ShowMessage(
                    "Please select a semester.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                ddlStudentCategory.SelectedValue))
            {
                ShowMessage(
                    "Please select a student category.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                ddlFeeType.SelectedValue))
            {
                ShowMessage(
                    "Please select a fee type.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                txtFeeAmount.Text))
            {
                ShowMessage(
                    "Fee amount is required.",
                    false);

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                txtDueDate.Text))
            {
                ShowMessage(
                    "Due date is required.",
                    false);

                return false;
            }

            return true;
        }


        // ==========================================
        // RESET
        // ==========================================

        protected void btnReset_Click(
            object sender,
            EventArgs e)
        {
            ResetForm();

            lblMessage.Text = "";
        }


        private void ResetForm()
        {
            hfFeeStructureID.Value = "";

            txtAcademicYear.Text = "";
            txtInstitute.Text = "";

            ddlCourse.SelectedIndex = 0;
            ddlSemester.SelectedIndex = 0;
            ddlStudentCategory.SelectedIndex = 0;
            ddlFeeType.SelectedIndex = 0;

            txtFeeAmount.Text = "";
            txtDueDate.Text = "";

            ddlInstallment.SelectedValue = "0";

            ddlLateFeeType.SelectedIndex = 0;

            txtLateFeeAmount.Text = "0";

            ddlStatus.SelectedValue = "1";

            btnSave.Visible = true;
            btnUpdate.Visible = false;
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

            lblMessage.Text = message;
        }
    }
}