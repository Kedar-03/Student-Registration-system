using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class AdminLogin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] != null)
            {
                Response.Redirect("~/AdminDashboard.aspx");
                return;
            }

            if (!IsPostBack)
            {
                GenerateCaptcha();
            }
        }

        private void GenerateCaptcha()
        {
            const string chars =
                "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

            Random random = new Random();

            string captcha = "";

            for (int i = 0; i < 6; i++)
            {
                captcha +=
                    chars[random.Next(chars.Length)];
            }

            Session["AdminCaptcha"] =
                captcha;

            lblCaptcha.Text =
                captcha;
        }

        protected void btnRefreshCaptcha_Click(
            object sender,
            EventArgs e)
        {
            GenerateCaptcha();
        }

        protected void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            lblMessage.Text = "";

            if (Session["AdminCaptcha"] == null)
            {
                GenerateCaptcha();

                lblMessage.Text =
                    "Captcha expired.";

                return;
            }

            if (txtCaptcha.Text.Trim()
                != Session["AdminCaptcha"].ToString())
            {
                lblMessage.Text =
                    "Invalid Captcha.";

                GenerateCaptcha();

                return;
            }

            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
SELECT *
FROM AdminUsers
WHERE Username=@Username";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Username",
                        txtUsername.Text.Trim());

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            lblMessage.Text =
                                "Invalid Username or Password.";

                            return;
                        }

                        string storedHash =
                            reader["PasswordHash"].ToString();

                        string storedSalt =
                            reader["PasswordSalt"].ToString();

                        if (!VerifyPassword(
                            txtPassword.Text,
                            storedHash,
                            storedSalt))
                        {
                            lblMessage.Text =
                                "Invalid Username or Password.";

                            return;
                        }

                        Session["AdminID"] =
                            reader["AdminID"];

                        Session["AdminName"] =
                            reader["FullName"];
                    }
                }

                string update = @"
UPDATE AdminUsers
SET LastLogin=GETDATE()
WHERE AdminID=@ID";

                using (SqlCommand cmd =
                    new SqlCommand(update, connection))
                {
                    cmd.Parameters.AddWithValue(
                        "@ID",
                        Session["AdminID"]);

                    cmd.ExecuteNonQuery();
                }
            }

            Response.Redirect(
                "~/AdminDashboard.aspx");
        }

        private bool VerifyPassword(
            string password,
            string storedHash,
            string storedSalt)
        {
            byte[] saltBytes =
                Convert.FromBase64String(storedSalt);

            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(
                    password,
                    saltBytes,
                    100000,
                    HashAlgorithmName.SHA256))
            {
                string hash =
                    Convert.ToBase64String(
                        pbkdf2.GetBytes(32));

                return hash == storedHash;
            }
        }
    }
}