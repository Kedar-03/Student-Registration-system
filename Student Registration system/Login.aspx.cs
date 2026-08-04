using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class Login : System.Web.UI.Page
    {
        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["StudentID"] != null)
            {
                Response.Redirect("~/Dashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                GenerateCaptcha();
            }
        }


        // =====================================================
        // GENERATE CAPTCHA
        // =====================================================

        private void GenerateCaptcha()
        {
            const string characters =
                "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            char[] captcha = new char[6];

            using (RandomNumberGenerator random =
                RandomNumberGenerator.Create())
            {
                byte[] bytes = new byte[6];

                random.GetBytes(bytes);

                for (int i = 0; i < captcha.Length; i++)
                {
                    captcha[i] =
                        characters[
                            bytes[i] % characters.Length
                        ];
                }
            }

            string captchaCode =
                new string(captcha);

            Session["LoginCaptcha"] =
                captchaCode;

            lblCaptcha.Text =
                captchaCode;
        }


        // =====================================================
        // REFRESH CAPTCHA
        // =====================================================

        protected void btnRefreshCaptcha_Click(
            object sender,
            EventArgs e)
        {
            txtCaptcha.Text = "";

            lblLoginMessage.Text = "";

            GenerateCaptcha();
        }


        // =====================================================
        // LOGIN
        // =====================================================

        protected void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            lblLoginMessage.Text = "";

            lblLoginMessage.ForeColor =
                System.Drawing.Color.Red;


            string email =
                txtLoginEmail.Text.Trim();

            string password =
                txtLoginPassword.Text;

            string enteredCaptcha =
                txtCaptcha.Text.Trim();


            // =================================================
            // BASIC VALIDATION
            // =================================================

            if (string.IsNullOrWhiteSpace(email))
            {
                ShowLoginError(
                    "Please enter your registered email address."
                );

                return;
            }


            if (string.IsNullOrWhiteSpace(password))
            {
                ShowLoginError(
                    "Please enter your password."
                );

                return;
            }


            // IMPORTANT:
            // Do NOT require 10 digits here anymore.
            // Students with a custom password may use
            // letters, numbers and symbols.


            // =================================================
            // CAPTCHA VALIDATION
            // =================================================

            if (Session["LoginCaptcha"] == null)
            {
                ShowLoginError(
                    "CAPTCHA expired. Please try again."
                );

                GenerateCaptcha();

                return;
            }


            if (string.IsNullOrWhiteSpace(enteredCaptcha))
            {
                ShowLoginError(
                    "Please enter the CAPTCHA."
                );

                return;
            }


            string actualCaptcha =
                Session["LoginCaptcha"].ToString();


            if (!string.Equals(
                enteredCaptcha,
                actualCaptcha,
                StringComparison.OrdinalIgnoreCase))
            {
                ShowLoginError(
                    "Invalid CAPTCHA. Please try again."
                );

                txtCaptcha.Text = "";

                GenerateCaptcha();

                return;
            }


            // CAPTCHA cannot be reused
            Session.Remove("LoginCaptcha");


            // =================================================
            // DATABASE AUTHENTICATION
            // =================================================

            try
            {
                string connectionString =
                    ConfigurationManager
                        .ConnectionStrings["StudentDBConnection"]
                        .ConnectionString;


                string query = @"
                    SELECT
    StudentID,
    FullName,
    Email,
    MobileNumber,
    PasswordHash,
    PasswordSalt,
    ApprovalStatus,
    AccountStatus,
    RejectionRemark
FROM Students
WHERE Email = @Email
  AND EmailVerified = 1";


                int studentId = 0;

                string studentName = "";

                string studentEmail = "";

                string storedMobile = "";

                string storedHash = "";

                string storedSalt = "";
                string approvalStatus = "";

                string accountStatus = "";

                string rejectionRemark = "";

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();


                    // =========================================
                    // FIND STUDENT
                    // =========================================

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Email",
                            SqlDbType.NVarChar,
                            255
                        ).Value = email;


                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowLoginError(
                                    "Invalid email address or password."
                                );

                                GenerateCaptcha();

                                return;
                            }


                            studentId =
                                Convert.ToInt32(
                                    reader["StudentID"]
                                );


                            studentName =
                                Convert.ToString(
                                    reader["FullName"]
                                );


                            studentEmail =
                                Convert.ToString(
                                    reader["Email"]
                                );


                            storedMobile =
                                Convert.ToString(
                                    reader["MobileNumber"]
                                );


                            if (reader["PasswordHash"] != DBNull.Value)
                            {
                                storedHash =
                                    Convert.ToString(
                                        reader["PasswordHash"]
                                    );
                            }


                            if (reader["PasswordSalt"] != DBNull.Value)
                            {
                                storedSalt =
                                    Convert.ToString(
                                        reader["PasswordSalt"]
                                    );
                            }
                            if (reader["ApprovalStatus"] != DBNull.Value)
                            {
                                approvalStatus =
                                    Convert.ToString(
                                        reader["ApprovalStatus"]);
                            }

                            if (reader["AccountStatus"] != DBNull.Value)
                            {
                                accountStatus =
                                    Convert.ToString(
                                        reader["AccountStatus"]);
                            }

                            if (reader["RejectionRemark"] != DBNull.Value)
                            {
                                rejectionRemark =
                                    Convert.ToString(
                                        reader["RejectionRemark"]);
                            }
                        }
                    }
                    // =========================================
                    // APPROVAL STATUS VALIDATION
                    // =========================================

                    if (approvalStatus == "Pending")
                    {
                        ShowLoginError(
                            "Your registration is pending administrator approval.");

                        GenerateCaptcha();

                        return;
                    }

                    if (approvalStatus == "Rejected")
                    {
                        string message =
                            "Your registration has been rejected.";

                        if (!string.IsNullOrWhiteSpace(rejectionRemark))
                        {
                            message += "<br/><br/>Reason: "
                                + Server.HtmlEncode(rejectionRemark);
                        }

                        lblLoginMessage.ForeColor =
                            System.Drawing.Color.Red;

                        lblLoginMessage.Text = message;

                        GenerateCaptcha();

                        return;
                    }

                    if (accountStatus == "Inactive")
                    {
                        ShowLoginError(
                            "Your account is inactive. Please contact the administrator.");

                        GenerateCaptcha();

                        return;
                    }

                    // =========================================
                    // VERIFY PASSWORD
                    // =========================================

                    bool passwordValid = false;


                    // -----------------------------------------
                    // Student has changed their password
                    // -----------------------------------------

                    if (!string.IsNullOrWhiteSpace(storedHash) &&
                        !string.IsNullOrWhiteSpace(storedSalt))
                    {
                        passwordValid =
                            VerifyPassword(
                                password,
                                storedHash,
                                storedSalt
                            );
                    }

                    // -----------------------------------------
                    // Student has NOT created a password yet
                    // -----------------------------------------

                    else
                    {
                        string registeredTenDigitMobile =
                            GetLastTenDigits(
                                storedMobile
                            );


                        passwordValid =
                            password ==
                            registeredTenDigitMobile;
                    }


                    // =========================================
                    // INVALID PASSWORD
                    // =========================================

                    if (!passwordValid)
                    {
                        ShowLoginError(
                            "Invalid email address or password."
                        );

                        GenerateCaptcha();

                        return;
                    }


                    // =========================================
                    // UPDATE LAST LOGIN DATE & TIME
                    // =========================================

                    string updateLoginQuery = @"
                        UPDATE Students
                        SET LastLoginDate = @LastLoginDate
                        WHERE StudentID = @StudentID";


                    using (SqlCommand updateCommand =
                        new SqlCommand(
                            updateLoginQuery,
                            connection))
                    {
                        updateCommand.Parameters.Add(
                            "@LastLoginDate",
                            SqlDbType.DateTime
                        ).Value = DateTime.Now;


                        updateCommand.Parameters.Add(
                            "@StudentID",
                            SqlDbType.Int
                        ).Value = studentId;


                        updateCommand.ExecuteNonQuery();
                    }
                }


                // =================================================
                // LOGIN SUCCESSFUL
                // =================================================

                Session["StudentID"] =
                    studentId;


                Session["StudentName"] =
                    studentName;


                Session["StudentEmail"] =
                    studentEmail;


                // =================================================
                // REDIRECT TO DASHBOARD
                // =================================================

                Response.Redirect(
                    "~/Dashboard.aspx",
                    false
                );


                Context.ApplicationInstance
                    .CompleteRequest();
            }
            catch (Exception)
            {
                ShowLoginError(
                    "Unable to login at this time. Please try again."
                );

                GenerateCaptcha();
            }
        }


        // =====================================================
        // VERIFY HASHED PASSWORD
        // =====================================================

        private bool VerifyPassword(
            string enteredPassword,
            string storedHash,
            string storedSalt)
        {
            try
            {
                string enteredHash =
                    HashPassword(
                        enteredPassword,
                        storedSalt
                    );


                byte[] enteredBytes =
                    Convert.FromBase64String(
                        enteredHash
                    );


                byte[] storedBytes =
                    Convert.FromBase64String(
                        storedHash
                    );


                if (enteredBytes.Length !=
                    storedBytes.Length)
                {
                    return false;
                }


                int difference = 0;


                for (int i = 0;
                     i < enteredBytes.Length;
                     i++)
                {
                    difference |=
                        enteredBytes[i] ^
                        storedBytes[i];
                }


                return difference == 0;
            }
            catch
            {
                return false;
            }
        }


        // =====================================================
        // HASH PASSWORD
        // Must match ChangePassword.aspx.cs exactly
        // =====================================================

        private string HashPassword(
            string password,
            string salt)
        {
            byte[] saltBytes =
                Convert.FromBase64String(
                    salt
                );


            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(
                    password,
                    saltBytes,
                    100000,
                    HashAlgorithmName.SHA256))
            {
                byte[] hash =
                    pbkdf2.GetBytes(32);


                return Convert.ToBase64String(
                    hash
                );
            }
        }


        // =====================================================
        // GET LAST 10 DIGITS OF MOBILE NUMBER
        // Used only for students without a custom password
        // =====================================================

        private string GetLastTenDigits(
            string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return "";
            }


            string digits = "";


            foreach (char character in mobile)
            {
                if (char.IsDigit(character))
                {
                    digits += character;
                }
            }


            if (digits.Length <= 10)
            {
                return digits;
            }


            return digits.Substring(
                digits.Length - 10
            );
        }


        // =====================================================
        // DISPLAY LOGIN ERROR
        // =====================================================

        private void ShowLoginError(
            string message)
        {
            lblLoginMessage.ForeColor =
                System.Drawing.Color.Red;


            lblLoginMessage.Text =
                message;
        }
    }
}