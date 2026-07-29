using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
namespace Student_Registration_system
{
    public partial class Login : System.Web.UI.Page
    {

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

        private void GenerateCaptcha()
        {
            const string characters =
                "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            char[] captcha = new char[6];

            using (var random =
                System.Security.Cryptography.RandomNumberGenerator.Create())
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
        protected void btnRefreshCaptcha_Click(
    object sender,
    EventArgs e)
        {
            txtCaptcha.Text = "";

            lblLoginMessage.Text = "";

            GenerateCaptcha();
        }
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
                txtLoginPassword.Text.Trim();

            string enteredCaptcha =
                txtCaptcha.Text.Trim();


            // -------------------------------
            // Basic validation
            // -------------------------------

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
                    "Please enter your registered mobile number."
                );

                return;
            }


            if (password.Length != 10 ||
                !IsDigitsOnly(password))
            {
                ShowLoginError(
                    "Password must be your registered 10-digit mobile number."
                );

                return;
            }


            // -------------------------------
            // CAPTCHA validation
            // -------------------------------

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


            // CAPTCHA should not be reusable
            Session.Remove("LoginCaptcha");


            // -------------------------------
            // Database authentication
            // -------------------------------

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
                MobileNumber
            FROM Students
            WHERE Email = @Email
              AND EmailVerified = 1";


                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Email",
                            SqlDbType.NVarChar,
                            255
                        ).Value = email;


                        connection.Open();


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


                            string storedMobile =
                                Convert.ToString(
                                    reader["MobileNumber"]
                                );


                            string registeredTenDigitMobile =
                                GetLastTenDigits(storedMobile);


                            if (registeredTenDigitMobile != password)
                            {
                                ShowLoginError(
                                    "Invalid email address or password."
                                );

                                GenerateCaptcha();

                                return;
                            }


                            // ---------------------------
                            // LOGIN SUCCESSFUL
                            // ---------------------------

                            Session["StudentID"] =
                                Convert.ToInt32(
                                    reader["StudentID"]
                                );

                            Session["StudentName"] =
                                Convert.ToString(
                                    reader["FullName"]
                                );

                            Session["StudentEmail"] =
                                Convert.ToString(
                                    reader["Email"]
                                );
                        }
                    }
                }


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
        private bool IsDigitsOnly(string value)
        {
            foreach (char character in value)
            {
                if (!char.IsDigit(character))
                {
                    return false;
                }
            }

            return true;
        }
        private string GetLastTenDigits(string mobile)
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


            if (digits.Length < 10)
            {
                return digits;
            }


            return digits.Substring(
                digits.Length - 10
            );
        }
        private void ShowLoginError(string message)
        {
            lblLoginMessage.ForeColor =
                System.Drawing.Color.Red;

            lblLoginMessage.Text =
                message;
        }

    }
}