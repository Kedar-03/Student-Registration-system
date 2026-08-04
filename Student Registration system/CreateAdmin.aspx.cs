using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class CreateAdmin : Page
    {
        protected void btnCreate_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                string salt =
                    GenerateSalt();

                string hash =
                    HashPassword(
                        txtPassword.Text,
                        salt
                    );

                string connectionString =
                    ConfigurationManager
                    .ConnectionStrings["StudentDBConnection"]
                    .ConnectionString;

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
INSERT INTO AdminUsers
(
Username,
PasswordHash,
PasswordSalt,
FullName,
Role
)
VALUES
(
@Username,
@PasswordHash,
@PasswordSalt,
@FullName,
@Role
)";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username",
                            txtUsername.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@PasswordHash",
                            hash);

                        command.Parameters.AddWithValue(
                            "@PasswordSalt",
                            salt);

                        command.Parameters.AddWithValue(
                            "@FullName",
                            txtFullName.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@Role",
                            ddlRole.SelectedValue);

                        command.ExecuteNonQuery();
                    }
                }

                lblMessage.ForeColor =
                    System.Drawing.Color.Green;

                lblMessage.Text =
                    "Administrator created successfully.";
            }
            catch (Exception ex)
            {
                lblMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblMessage.Text =
                    ex.Message;
            }
        }

        private string GenerateSalt()
        {
            byte[] bytes = new byte[16];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            return Convert.ToBase64String(bytes);
        }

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
                return Convert.ToBase64String(
                    pbkdf2.GetBytes(32));
            }
        }
    }
}