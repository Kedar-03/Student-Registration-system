using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class OfflinePayment : Page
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
                txtPaymentDate.Text =
                    DateTime.Now.ToString("yyyy-MM-dd");

                LoadFeeDemands();

                LoadPaymentHistory();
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
WHERE D.OutstandingAmount > 0
AND D.PaymentStatus <> 'Paid'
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
                            + " | Student "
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
        // LOAD SELECTED FEE DEMAND
        // ==========================================

        protected void ddlFeeDemand_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlFeeDemand.SelectedValue))
            {
                ClearDemandDetails();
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
    D.AmountPaid,
    D.OutstandingAmount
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

                            txtOutstanding.Text =
                                Convert.ToDecimal(
                                    reader["OutstandingAmount"])
                                    .ToString("N2");

                            txtPaymentAmount.Text = "";
                        }
                    }
                }
            }
        }


        // ==========================================
        // RECORD PAYMENT
        // ==========================================

        protected void btnRecordPayment_Click(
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


            if (string.IsNullOrWhiteSpace(
                ddlPaymentMode.SelectedValue))
            {
                ShowMessage(
                    "Please select a payment mode.",
                    false);

                return;
            }


            decimal paymentAmount;

            if (!decimal.TryParse(
                txtPaymentAmount.Text.Trim(),
                out paymentAmount)
                || paymentAmount <= 0)
            {
                ShowMessage(
                    "Please enter a valid payment amount.",
                    false);

                return;
            }


            DateTime paymentDate;

            if (!DateTime.TryParse(
                txtPaymentDate.Text,
                out paymentDate))
            {
                ShowMessage(
                    "Please enter a valid payment date.",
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
                    // ==================================
                    // GET CURRENT DEMAND
                    // ==================================

                    string demandQuery = @"
SELECT
    StudentID,
    NetPayableAmount,
    AmountPaid,
    OutstandingAmount,
    PaymentStatus
FROM StudentFeeDemands WITH (UPDLOCK, ROWLOCK)
WHERE FeeDemandID = @FeeDemandID";


                    int studentID;
                    decimal netPayable;
                    decimal amountPaid;
                    decimal outstanding;


                    using (SqlCommand demandCommand =
                        new SqlCommand(
                            demandQuery,
                            connection,
                            transaction))
                    {
                        demandCommand.Parameters.AddWithValue(
                            "@FeeDemandID",
                            feeDemandID);

                        using (SqlDataReader reader =
                            demandCommand.ExecuteReader())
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

                            studentID =
                                Convert.ToInt32(
                                    reader["StudentID"]);

                            netPayable =
                                Convert.ToDecimal(
                                    reader["NetPayableAmount"]);

                            amountPaid =
                                Convert.ToDecimal(
                                    reader["AmountPaid"]);

                            outstanding =
                                Convert.ToDecimal(
                                    reader["OutstandingAmount"]);
                        }
                    }


                    // ==================================
                    // PREVENT OVERPAYMENT
                    // ==================================

                    if (outstanding <= 0)
                    {
                        transaction.Rollback();

                        ShowMessage(
                            "This fee demand is already fully paid.",
                            false);

                        return;
                    }


                    if (paymentAmount > outstanding)
                    {
                        transaction.Rollback();

                        ShowMessage(
                            "Payment cannot exceed the outstanding amount of ₹"
                            + outstanding.ToString("N2"),
                            false);

                        return;
                    }


                    // ==================================
                    // INSERT PAYMENT
                    // ==================================

                    string paymentQuery = @"
INSERT INTO FeePayments
(
    FeeDemandID,
    StudentID,
    PaymentAmount,
    PaymentMode,
    TransactionReference,
    PaymentDate,
    PaymentStatus,
    Remarks,
    CreatedDate,
    CreatedBy
)
VALUES
(
    @FeeDemandID,
    @StudentID,
    @PaymentAmount,
    @PaymentMode,
    @TransactionReference,
    @PaymentDate,
    'Successful',
    @Remarks,
    GETDATE(),
    @CreatedBy
);

SELECT CAST(SCOPE_IDENTITY() AS INT);";


                    int paymentID;


                    using (SqlCommand paymentCommand =
                        new SqlCommand(
                            paymentQuery,
                            connection,
                            transaction))
                    {
                        paymentCommand.Parameters.AddWithValue(
                            "@FeeDemandID",
                            feeDemandID);

                        paymentCommand.Parameters.AddWithValue(
                            "@StudentID",
                            studentID);

                        paymentCommand.Parameters.AddWithValue(
                            "@PaymentAmount",
                            paymentAmount);

                        paymentCommand.Parameters.AddWithValue(
                            "@PaymentMode",
                            ddlPaymentMode.SelectedValue);

                        paymentCommand.Parameters.AddWithValue(
                            "@TransactionReference",
                            string.IsNullOrWhiteSpace(
                                txtTransactionReference.Text)
                                ? (object)DBNull.Value
                                : txtTransactionReference.Text.Trim());

                        paymentCommand.Parameters.AddWithValue(
                            "@PaymentDate",
                            paymentDate);

                        paymentCommand.Parameters.AddWithValue(
                            "@Remarks",
                            string.IsNullOrWhiteSpace(
                                txtRemarks.Text)
                                ? (object)DBNull.Value
                                : txtRemarks.Text.Trim());

                        paymentCommand.Parameters.AddWithValue(
                            "@CreatedBy",
                            Session["AdminName"] != null
                                ? Session["AdminName"].ToString()
                                : "Administrator");

                        paymentID =
                            Convert.ToInt32(
                                paymentCommand.ExecuteScalar());
                    }


                    // ==================================
                    // CALCULATE NEW BALANCE
                    // ==================================

                    decimal newAmountPaid =
                        amountPaid + paymentAmount;

                    decimal newOutstanding =
                        netPayable - newAmountPaid;

                    if (newOutstanding < 0)
                    {
                        newOutstanding = 0;
                    }


                    string paymentStatus;

                    if (newOutstanding == 0)
                    {
                        paymentStatus = "Paid";
                    }
                    else
                    {
                        paymentStatus = "Partial";
                    }


                    // ==================================
                    // UPDATE FEE DEMAND
                    // ==================================

                    string updateQuery = @"
UPDATE StudentFeeDemands
SET
    AmountPaid = @AmountPaid,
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
                            "@AmountPaid",
                            newAmountPaid);

                        updateCommand.Parameters.AddWithValue(
                            "@OutstandingAmount",
                            newOutstanding);

                        updateCommand.Parameters.AddWithValue(
                            "@PaymentStatus",
                            paymentStatus);

                        updateCommand.Parameters.AddWithValue(
                            "@FeeDemandID",
                            feeDemandID);

                        updateCommand.ExecuteNonQuery();
                    }


                    // ==================================
                    // COMMIT
                    // ==================================

                    transaction.Commit();


                    ShowMessage(
                        "Payment recorded successfully. Payment ID: "
                        + paymentID,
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
                        "Payment could not be recorded: "
                        + ex.Message,
                        false);
                }
            }


            LoadFeeDemands();

            LoadPaymentHistory();

            ClearPaymentForm();
        }


        // ==========================================
        // PAYMENT HISTORY
        // ==========================================

        private void LoadPaymentHistory()
        {
            string query = @"
SELECT
    P.PaymentID,
    P.StudentID,
    S.FullName,
    P.PaymentAmount,
    P.PaymentMode,
    P.TransactionReference,
    P.PaymentDate,
    P.PaymentStatus,
    P.Remarks
FROM FeePayments P
INNER JOIN Students S
    ON P.StudentID = S.StudentID
ORDER BY P.PaymentID DESC";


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

                    gvPayments.DataSource =
                        table;

                    gvPayments.DataBind();
                }
            }
        }


        // ==========================================
        // RESET
        // ==========================================

        protected void btnReset_Click(
            object sender,
            EventArgs e)
        {
            ClearPaymentForm();

            lblMessage.Text = "";
        }


        private void ClearPaymentForm()
        {
            ddlFeeDemand.SelectedIndex = 0;

            ddlPaymentMode.SelectedIndex = 0;

            ClearDemandDetails();

            txtPaymentAmount.Text = "";

            txtTransactionReference.Text = "";

            txtPaymentDate.Text =
                DateTime.Now.ToString("yyyy-MM-dd");

            txtRemarks.Text = "";
        }


        private void ClearDemandDetails()
        {
            txtStudentID.Text = "";
            txtStudentName.Text = "";
            txtCourseSemester.Text = "";
            txtTotalPayable.Text = "";
            txtAmountPaid.Text = "";
            txtOutstanding.Text = "";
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