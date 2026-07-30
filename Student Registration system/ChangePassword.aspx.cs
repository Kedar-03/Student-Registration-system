using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class ChangePassword : System.Web.UI.Page
    {
        // =====================================================
        // PAGE LOAD
        // =====================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent access without login
            if (Session["StudentID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }
        }


        // =====================================================
        // CHANGE PASSWORD
        // =====================================================

        protected void btnChangePassword_Click(
            object sender,
            EventArgs e)
        {
            lblPasswordMessage.Text = "";
            lblPasswordMessage.ForeColor =
                System.Drawing.Color.Red;


            string currentPassword =
                txtCurrentPassword.Text;

            string newPassword =
                txtNewPassword.Text;

            string confirmPassword =
                txtConfirmPassword.Text;


            // =============================================
            // VALIDATION
            // =============================================

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                ShowError("Please enter your current password.");
                return;
            }


            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ShowError("Please enter a new password.");
                return;
            }


            if (newPassword.Length < 8)
            {
                ShowError(
                    "New password must contain at least 8 characters."
                );

                return;
            }


            if (newPassword != confirmPassword)
            {
                ShowError(
                    "New password and confirm password do not match."
                );

                return;
            }


            if (currentPassword == newPassword)
            {
                ShowError(
                    "New password must be different from your current password."
                );

                return;
            }


            try
            {
                int studentId =
                    Convert.ToInt32(
                        Session["StudentID"]
                    );


                string connectionString =
                    ConfigurationManager
                        .ConnectionStrings["StudentDBConnection"]
                        .ConnectionString;


                string storedMobile = "";

                string storedHash = "";

                string storedSalt = "";


                // =============================================
                // GET CURRENT CREDENTIALS
                // =============================================

                string selectQuery = @"
                    SELECT
                        MobileNumber,
                        PasswordHash,
                        PasswordSalt
                    FROM Students
                    WHERE StudentID = @StudentID";


                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();


                    using (SqlCommand command =
                        new SqlCommand(selectQuery, connection))
                    {
                        command.Parameters.Add(
                            "@StudentID",
                            SqlDbType.Int
                        ).Value = studentId;


                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                ShowError(
                                    "Student account could not be found."
                                );

                                return;
                            }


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
                        }
                    }


                    // =============================================
                    // VERIFY CURRENT PASSWORD
                    // =============================================

                    bool currentPasswordValid;


                    // Student has already created a password
                    if (!string.IsNullOrWhiteSpace(storedHash) &&
                        !string.IsNullOrWhiteSpace(storedSalt))
                    {
                        currentPasswordValid =
                            VerifyPassword(
                                currentPassword,
                                storedHash,
                                storedSalt
                            );
                    }
                    else
                    {
                        // Existing student:
                        // current password is registered mobile number

                        string mobilePassword =
                            GetLastTenDigits(storedMobile);


                        currentPasswordValid =
                            currentPassword == mobilePassword;
                    }


                    if (!currentPasswordValid)
                    {
                        ShowError(
                            "Current password is incorrect."
                        );

                        return;
                    }


                    // =============================================
                    // CREATE NEW SALT + HASH
                    // =============================================

                    string newSalt =
                        GenerateSalt();


                    string newHash =
                        HashPassword(
                            newPassword,
                            newSalt
                        );


                    // =============================================
                    // UPDATE DATABASE
                    // =============================================

                    string updateQuery = @"
                        UPDATE Students
                        SET
                            PasswordHash = @PasswordHash,
                            PasswordSalt = @PasswordSalt
                        WHERE StudentID = @StudentID";


                    using (SqlCommand updateCommand =
                        new SqlCommand(
                            updateQuery,
                            connection))
                    {
                        updateCommand.Parameters.Add(
                            "@PasswordHash",
                            SqlDbType.NVarChar,
                            256
                        ).Value = newHash;


                        updateCommand.Parameters.Add(
                            "@PasswordSalt",
                            SqlDbType.NVarChar,
                            128
                        ).Value = newSalt;


                        updateCommand.Parameters.Add(
                            "@StudentID",
                            SqlDbType.Int
                        ).Value = studentId;


                        int rowsAffected =
                            updateCommand.ExecuteNonQuery();


                        if (rowsAffected == 0)
                        {
                            ShowError(
                                "Password could not be updated."
                            );

                            return;
                        }
                    }
                }


                // =============================================
                // SUCCESS
                // =============================================

                lblPasswordMessage.ForeColor =
                    System.Drawing.Color.Green;


                lblPasswordMessage.Text =
                    "Password changed successfully.";


                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
            catch (Exception)
            {
                ShowError(
                    "Unable to change the password. Please try again."
                );
            }
        }


        // =====================================================
        // GENERATE RANDOM SALT
        // =====================================================

        private string GenerateSalt()
        {
            byte[] saltBytes =
                new byte[16];


            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }


            return Convert.ToBase64String(
                saltBytes
            );
        }


        // =====================================================
        // HASH PASSWORD
        // =====================================================

        private string HashPassword(
            string password,
            string salt)
        {
            byte[] saltBytes =
                Convert.FromBase64String(salt);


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


                if (enteredBytes.Length != storedBytes.Length)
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
        // GET LAST 10 DIGITS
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
        // ERROR MESSAGE
        // =====================================================

        private void ShowError(string message)
        {
            lblPasswordMessage.ForeColor =
                System.Drawing.Color.Red;


            lblPasswordMessage.Text =
                message;
        }


        // =====================================================
        // BACK TO DASHBOARD
        // =====================================================

        protected void btnBackDashboard_Click(
            object sender,
            EventArgs e)
        {
            Response.Redirect(
                "~/Dashboard.aspx"
            );
        }
    }
}