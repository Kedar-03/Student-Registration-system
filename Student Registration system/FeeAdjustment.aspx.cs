using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class FeeAdjustment : Page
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
                LoadFeeDemands();
            }
        }


        // ==========================================
        // LOAD FEE DEMANDS
        // ==========================================

        private void LoadFeeDemands()
        {
            string query = @"
SELECT
    D.FeeDemandID,
    D.StudentID,
    S.FullName,
    S.Course,
    S.Semester,
    D.NetPayableAmount,
    D.AmountPaid,
    D.OutstandingAmount,
    D.PaymentStatus
FROM StudentFeeDemands D

INNER JOIN Students S
    ON D.StudentID = S.StudentID

ORDER BY D.FeeDemandID DESC";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    ddlFeeDemand.Items.Clear();

                    ddlFeeDemand.Items.Add(
                        new ListItem(
                            "-- Select Fee Demand --",
                            ""));

                    foreach (DataRow row in table.Rows)
                    {
                        string text =
                            "Demand #"
                            + row["FeeDemandID"]
                            + " | "
                            + row["StudentID"]
                            + " - "
                            + row["FullName"]
                            + " | Outstanding ₹"
                            + Convert.ToDecimal(
                                row["OutstandingAmount"])
                                .ToString("N2");

                        ddlFeeDemand.Items.Add(
                            new ListItem(
                                text,
                                row["FeeDemandID"].ToString()));
                    }
                }
            }
        }


        // ==========================================
        // LOAD SELECTED DEMAND
        // ==========================================

        protected void ddlFeeDemand_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlFeeDemand.SelectedValue))
            {
                ClearDetails();
                return;
            }

            LoadDemandDetails(
                Convert.ToInt32(
                    ddlFeeDemand.SelectedValue));
        }


        private void LoadDemandDetails(
            int feeDemandID)
        {
            string query = @"
SELECT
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
    D.PaymentStatus
FROM StudentFeeDemands D

INNER JOIN Students S
    ON D.StudentID = S.StudentID

WHERE D.FeeDemandID = @FeeDemandID";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@FeeDemandID",
                        feeDemandID);

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtStudentID.Text =
                                reader["StudentID"].ToString();

                            txtStudentName.Text =
                                reader["FullName"].ToString();

                            txtCourseSemester.Text =
                                reader["Course"].ToString()
                                + " / Semester "
                                + reader["Semester"].ToString();

                            txtTotalPayable.Text =
                                Convert.ToDecimal(
                                    reader["TotalPayableAmount"])
                                    .ToString("N2");

                            txtAmountPaid.Text =
                                Convert.ToDecimal(
                                    reader["AmountPaid"])
                                    .ToString("N2");

                            txtCurrentOutstanding.Text =
                                Convert.ToDecimal(
                                    reader["OutstandingAmount"])
                                    .ToString("N2");


                            txtScholarship.Text =
                                Convert.ToDecimal(
                                    reader["ScholarshipAmount"])
                                    .ToString("N2");

                            txtDiscount.Text =
                                Convert.ToDecimal(
                                    reader["DiscountAmount"])
                                    .ToString("N2");

                            txtLateFee.Text =
                                Convert.ToDecimal(
                                    reader["LateFeeAmount"])
                                    .ToString("N2");


                            ShowResult(
                                Convert.ToDecimal(
                                    reader["TotalPayableAmount"]),

                                Convert.ToDecimal(
                                    reader["ScholarshipAmount"]),

                                Convert.ToDecimal(
                                    reader["DiscountAmount"]),

                                Convert.ToDecimal(
                                    reader["LateFeeAmount"]),

                                Convert.ToDecimal(
                                    reader["NetPayableAmount"]),

                                Convert.ToDecimal(
                                    reader["AmountPaid"]),

                                Convert.ToDecimal(
                                    reader["OutstandingAmount"]),

                                reader["PaymentStatus"]
                                    .ToString());
                        }
                    }
                }
            }
        }


        // ==========================================
        // APPLY ADJUSTMENT
        // ==========================================

        protected void btnApplyAdjustment_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlFeeDemand.SelectedValue))
            {
                ShowMessage(
                    "Please select a fee demand.",
                    false);

                return;
            }


            decimal scholarship;
            decimal discount;
            decimal lateFee;


            if (!decimal.TryParse(
                txtScholarship.Text.Trim(),
                out scholarship))
            {
                scholarship = 0;
            }


            if (!decimal.TryParse(
                txtDiscount.Text.Trim(),
                out discount))
            {
                discount = 0;
            }


            if (!decimal.TryParse(
                txtLateFee.Text.Trim(),
                out lateFee))
            {
                lateFee = 0;
            }


            if (scholarship < 0 ||
                discount < 0 ||
                lateFee < 0)
            {
                ShowMessage(
                    "Adjustment amounts cannot be negative.",
                    false);

                return;
            }


            int feeDemandID =
                Convert.ToInt32(
                    ddlFeeDemand.SelectedValue);


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    decimal totalPayable;
                    decimal amountPaid;


                    // ==================================
                    // GET CURRENT VALUES
                    // ==================================

                    string selectQuery = @"
SELECT
    TotalPayableAmount,
    AmountPaid
FROM StudentFeeDemands WITH (UPDLOCK, ROWLOCK)
WHERE FeeDemandID = @FeeDemandID";


                    using (SqlCommand selectCommand =
                        new SqlCommand(
                            selectQuery,
                            connection,
                            transaction))
                    {
                        selectCommand.Parameters.AddWithValue(
                            "@FeeDemandID",
                            feeDemandID);

                        using (SqlDataReader reader =
                            selectCommand.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                reader.Close();

                                transaction.Rollback();

                                ShowMessage(
                                    "Fee demand was not found.",
                                    false);

                                return;
                            }

                            totalPayable =
                                Convert.ToDecimal(
                                    reader["TotalPayableAmount"]);

                            amountPaid =
                                Convert.ToDecimal(
                                    reader["AmountPaid"]);
                        }
                    }


                    // ==================================
                    // CALCULATE NET PAYABLE
                    // ==================================

                    decimal totalAdjustment =
                        scholarship + discount;


                    if (totalAdjustment > totalPayable)
                    {
                        transaction.Rollback();

                        ShowMessage(
                            "Scholarship and discount cannot exceed the total payable amount.",
                            false);

                        return;
                    }


                    decimal netPayable =
                        totalPayable
                        + lateFee
                        - scholarship
                        - discount;


                    if (netPayable < 0)
                    {
                        netPayable = 0;
                    }


                    if (amountPaid > netPayable)
                    {
                        transaction.Rollback();

                        ShowMessage(
                            "The new net payable amount cannot be less than the amount already paid.",
                            false);

                        return;
                    }


                    decimal outstanding =
                        netPayable - amountPaid;


                    if (outstanding < 0)
                    {
                        outstanding = 0;
                    }


                    string paymentStatus;


                    if (outstanding == 0)
                    {
                        paymentStatus = "Paid";
                    }
                    else if (amountPaid > 0)
                    {
                        paymentStatus = "Partial";
                    }
                    else
                    {
                        paymentStatus = "Pending";
                    }


                    // ==================================
                    // UPDATE DEMAND
                    // ==================================

                    string updateQuery = @"
UPDATE StudentFeeDemands
SET
    ScholarshipAmount = @ScholarshipAmount,
    DiscountAmount = @DiscountAmount,
    LateFeeAmount = @LateFeeAmount,
    NetPayableAmount = @NetPayableAmount,
    OutstandingAmount = @OutstandingAmount,
    PaymentStatus = @PaymentStatus
WHERE FeeDemandID = @FeeDemandID";


                    using (SqlCommand updateCommand =
                        new SqlCommand(
                            updateQuery,
                            connection,
                            transaction))
                    {
                        updateCommand.Parameters.AddWithValue(
                            "@ScholarshipAmount",
                            scholarship);

                        updateCommand.Parameters.AddWithValue(
                            "@DiscountAmount",
                            discount);

                        updateCommand.Parameters.AddWithValue(
                            "@LateFeeAmount",
                            lateFee);

                        updateCommand.Parameters.AddWithValue(
                            "@NetPayableAmount",
                            netPayable);

                        updateCommand.Parameters.AddWithValue(
                            "@OutstandingAmount",
                            outstanding);

                        updateCommand.Parameters.AddWithValue(
                            "@PaymentStatus",
                            paymentStatus);

                        updateCommand.Parameters.AddWithValue(
                            "@FeeDemandID",
                            feeDemandID);

                        updateCommand.ExecuteNonQuery();
                    }


                    transaction.Commit();


                    ShowMessage(
                        "Fee adjustment applied successfully.",
                        true);
                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                    }

                    ShowMessage(
                        "Adjustment failed: "
                        + ex.Message,
                        false);

                    return;
                }
            }


            LoadDemandDetails(feeDemandID);
        }


        // ==========================================
        // DISPLAY RESULT
        // ==========================================

        private void ShowResult(
            decimal total,
            decimal scholarship,
            decimal discount,
            decimal lateFee,
            decimal netPayable,
            decimal paid,
            decimal outstanding,
            string status)
        {
            txtResultTotal.Text =
                total.ToString("N2");

            txtResultScholarship.Text =
                scholarship.ToString("N2");

            txtResultDiscount.Text =
                discount.ToString("N2");

            txtResultLateFee.Text =
                lateFee.ToString("N2");

            txtResultNetPayable.Text =
                netPayable.ToString("N2");

            txtResultPaid.Text =
                paid.ToString("N2");

            txtResultOutstanding.Text =
                outstanding.ToString("N2");

            txtResultStatus.Text =
                status;
        }


        // ==========================================
        // RESET
        // ==========================================

        protected void btnReset_Click(
            object sender,
            EventArgs e)
        {
            ClearDetails();

            lblMessage.Text = "";

            ddlFeeDemand.SelectedIndex = 0;
        }


        private void ClearDetails()
        {
            txtStudentID.Text = "";
            txtStudentName.Text = "";
            txtCourseSemester.Text = "";

            txtTotalPayable.Text = "";
            txtAmountPaid.Text = "";
            txtCurrentOutstanding.Text = "";

            txtScholarship.Text = "0";
            txtDiscount.Text = "0";
            txtLateFee.Text = "0";

            txtRemarks.Text = "";

            txtResultTotal.Text = "";
            txtResultScholarship.Text = "";
            txtResultDiscount.Text = "";
            txtResultLateFee.Text = "";
            txtResultNetPayable.Text = "";
            txtResultPaid.Text = "";
            txtResultOutstanding.Text = "";
            txtResultStatus.Text = "";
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