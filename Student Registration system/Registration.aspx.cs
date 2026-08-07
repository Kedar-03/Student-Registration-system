using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using ClosedXML.Excel;


namespace Student_Registration_system
{
    public partial class Registration : System.Web.UI.Page
    {
        private void GenerateAndSendOTP()
        {
            string email = txtEmail.Text.Trim();
            string studentName = txtFullName.Text.Trim();

            if (string.IsNullOrWhiteSpace(studentName))
            {
                throw new Exception("Please enter the student's full name first.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new Exception("Please enter an email address.");
            }


            // Generate secure random 6-digit OTP

            int otpNumber;

            using (var random =
                System.Security.Cryptography.RandomNumberGenerator.Create())
            {
                byte[] data = new byte[4];

                random.GetBytes(data);

                uint randomValue =
                    BitConverter.ToUInt32(data, 0);

                otpNumber =
                    (int)(randomValue % 900000) + 100000;
            }

            string otp = otpNumber.ToString();


            // Store OTP temporarily in Session

            Session["OTP"] = otp;

            Session["OTPEmail"] = email;

            Session["OTPExpiry"] =
                DateTime.Now.AddMinutes(5);

            Session["EmailVerified"] = false;


            // Send email

            SendOTPEmail(
                email,
                studentName,
                otp
            );
        }
        private void SendOTPEmail(
    string receiverEmail,
    string studentName,
    string otp)
        {
            string senderEmail =
                ConfigurationManager
                    .AppSettings["SenderEmail"];

            string senderName =
                ConfigurationManager
                    .AppSettings["SenderName"];

            string appPassword =
                ConfigurationManager
                    .AppSettings["EmailAppPassword"];


            string body = $@"
<!DOCTYPE html>

<html>

<body style='
    margin:0;
    padding:0;
    background:#f4f6f8;
    font-family:Arial,sans-serif;
'>

<table width='100%'
       cellpadding='0'
       cellspacing='0'
       style='padding:30px;'>

<tr>

<td align='center'>


<table width='600'
       cellpadding='0'
       cellspacing='0'
       style='
           max-width:600px;
           background:#ffffff;
           border-radius:12px;
           overflow:hidden;
           box-shadow:0 4px 18px rgba(0,0,0,0.08);
       '>


<tr>

<td style='
    background:#2563eb;
    color:white;
    padding:25px;
    text-align:center;
'>

<h2 style='margin:0;'>
Student Registration System
</h2>

<p style='margin:8px 0 0;'>
Email Verification
</p>

</td>

</tr>


<tr>

<td style='padding:30px;'>

<h3>
Hello {System.Net.WebUtility.HtmlEncode(studentName)},
</h3>

<p>
Thank you for starting your student registration.
Use the verification code below to verify your email address.
</p>


<div style='
    text-align:center;
    margin:30px 0;
'>

<span style='
    display:inline-block;
    padding:16px 30px;
    background:#eff6ff;
    color:#1d4ed8;
    font-size:30px;
    font-weight:bold;
    letter-spacing:8px;
    border-radius:10px;
'>

{otp}

</span>

</div>


<p>
This OTP is valid for
<strong>5 minutes</strong>.
</p>

<p>
Do not share this verification code with anyone.
</p>


<p style='margin-top:30px;'>

Regards,<br/>

<strong>
Student Registration Team
</strong>

</p>

</td>

</tr>


<tr>

<td style='
    background:#f8fafc;
    padding:18px;
    text-align:center;
    color:#6b7280;
    font-size:12px;
'>

This is an automated verification email.

</td>

</tr>

</table>


</td>

</tr>

</table>

</body>

</html>
";


            using (MailMessage mail = new MailMessage())
            {
                mail.From =
                    new MailAddress(
                        senderEmail,
                        senderName
                    );

                mail.To.Add(receiverEmail);

                mail.Subject =
                    "Student Registration - Email Verification OTP";

                mail.Body = body;

                mail.IsBodyHtml = true;


                using (SmtpClient smtp =
                    new SmtpClient(
                        "smtp.gmail.com",
                        587
                    ))
                {
                    smtp.EnableSsl = true;

                    smtp.UseDefaultCredentials = false;

                    smtp.Credentials =
                        new NetworkCredential(
                            senderEmail,
                            appPassword
                        );

                    smtp.Send(mail);
                }
            }
        }
        protected void btnSendOTP_Click(
    object sender,
    EventArgs e)
        {
            lblOTPStatus.Text = "";

            try
            {
                string email = txtEmail.Text.Trim();

                if (string.IsNullOrWhiteSpace(email))
                {
                    throw new Exception("Please enter an email address.");
                }

                if (EmailExists(email))
                {
                    pnlOTP.Visible = true;

                    lblOTPStatus.ForeColor =
                        System.Drawing.Color.Red;

                    lblOTPStatus.Text =
                        "A student is already registered with this Email Address.";

                    return;
                }

                GenerateAndSendOTP();

                pnlOTP.Visible = true;

                lblOTPStatus.ForeColor =
                    System.Drawing.Color.Green;

                lblOTPStatus.Text =
                    "OTP sent successfully. Please check your email.";
            }
            catch (Exception ex)
            {
                pnlOTP.Visible = true;

                lblOTPStatus.ForeColor =
                    System.Drawing.Color.Red;

                lblOTPStatus.Text =
                    Server.HtmlEncode(ex.Message);
            }
        }
        protected void btnVerifyOTP_Click(
    object sender,
    EventArgs e)
        {
            pnlOTP.Visible = true;


            if (Session["OTP"] == null ||
                Session["OTPEmail"] == null ||
                Session["OTPExpiry"] == null)
            {
                ShowOTPError(
                    "No active OTP was found. Please request a new OTP."
                );

                return;
            }


            string enteredOTP =
                txtOTP.Text.Trim();

            string savedOTP =
                Session["OTP"].ToString();

            string otpEmail =
                Session["OTPEmail"].ToString();


            DateTime expiry =
                (DateTime)Session["OTPExpiry"];


            // Email changed after OTP was sent

            if (!string.Equals(
                txtEmail.Text.Trim(),
                otpEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                Session["EmailVerified"] = false;

                ShowOTPError(
                    "The email address was changed. Please request a new OTP."
                );

                return;
            }


            // OTP expired

            if (DateTime.Now > expiry)
            {
                Session["EmailVerified"] = false;

                ShowOTPError(
                    "OTP has expired. Please resend the OTP."
                );

                return;
            }


            // Empty OTP

            if (string.IsNullOrWhiteSpace(enteredOTP))
            {
                ShowOTPError(
                    "Please enter the OTP."
                );

                return;
            }


            // Wrong OTP

            if (enteredOTP != savedOTP)
            {
                ShowOTPError(
                    "Invalid OTP. Please try again."
                );

                return;
            }


            // Successful verification

            Session["EmailVerified"] = true;


            // OTP cannot be reused

            Session.Remove("OTP");
            Session.Remove("OTPExpiry");


            lblOTPStatus.ForeColor =
                System.Drawing.Color.Green;

            lblOTPStatus.Text =
                "Email verified successfully.";

            txtOTP.Enabled = false;

            btnVerifyOTP.Enabled = false;

            btnResendOTP.Visible = false;

            btnSendOTP.Enabled = false;
        }
        private void ShowOTPError(string message)
        {
            lblOTPStatus.ForeColor =
                System.Drawing.Color.Red;

            lblOTPStatus.Text = message;
        }
        protected void btnResendOTP_Click(
    object sender,
    EventArgs e)
        {
            pnlOTP.Visible = true;

            try
            {
                GenerateAndSendOTP();

                txtOTP.Text = "";

                lblOTPStatus.ForeColor =
                    System.Drawing.Color.Green;

                lblOTPStatus.Text =
                    "A new OTP has been sent to your email.";
            }
            catch (Exception ex)
            {
                ShowOTPError(ex.Message);
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCountries();

                ddlState.Items.Clear();
                ddlState.Items.Add(new ListItem("Select State", ""));

                ddlDistrict.Items.Clear();
                ddlDistrict.Items.Add(new ListItem("Select District", ""));

                // Add this line
                LoadAdvertisement();
            }
        }
        private void LoadAdvertisement()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["StudentDBConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT TOP 1
                Title,
                Description,
                ImagePath
            FROM Advertisements
            WHERE IsActive = 1
            ORDER BY DisplayOrder";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblAdvertisementTitle.Text = reader["Title"].ToString();
                            lblAdvertisementDescription.Text = reader["Description"].ToString();
                            imgAdvertisement.ImageUrl = reader["ImagePath"].ToString();

                            string script = @"
window.onload = function () {
    setTimeout(function () {
        $('#advertisementModal').modal('show');
    }, 300);
};";

                            ClientScript.RegisterStartupScript(
                                this.GetType(),
                                "ShowAd",
                                script,
                                true);
                        }
                    }
                }
            }
        }
        private void LoadCountries()
        {
            ddlCountry.Items.Clear();

            ddlCountry.Items.Add(new ListItem("Select Country", ""));
            ddlCountry.Items.Add(new ListItem("India", "India"));
            ddlCountry.Items.Add(new ListItem("United States", "United States"));
            ddlCountry.Items.Add(new ListItem("United Kingdom", "United Kingdom"));
            ddlCountry.Items.Add(new ListItem("Canada", "Canada"));
            ddlCountry.Items.Add(new ListItem("Australia", "Australia"));
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlState.Items.Clear();
            ddlDistrict.Items.Clear();

            ddlState.Items.Add(new ListItem("Select State", ""));
            ddlDistrict.Items.Add(new ListItem("Select District", ""));

            switch (ddlCountry.SelectedValue)
            {
                case "India":
                    ddlState.Items.Add(new ListItem("Maharashtra", "Maharashtra"));
                    ddlState.Items.Add(new ListItem("Karnataka", "Karnataka"));
                    ddlState.Items.Add(new ListItem("Goa", "Goa"));
                    ddlState.Items.Add(new ListItem("Gujarat", "Gujarat"));
                    ddlState.Items.Add(new ListItem("Tamil Nadu", "Tamil Nadu"));
                    break;

                case "United States":
                    ddlState.Items.Add(new ListItem("California", "California"));
                    ddlState.Items.Add(new ListItem("Texas", "Texas"));
                    ddlState.Items.Add(new ListItem("Florida", "Florida"));
                    ddlState.Items.Add(new ListItem("New York", "New York"));
                    break;

                case "United Kingdom":
                    ddlState.Items.Add(new ListItem("England", "England"));
                    ddlState.Items.Add(new ListItem("Scotland", "Scotland"));
                    ddlState.Items.Add(new ListItem("Wales", "Wales"));
                    ddlState.Items.Add(new ListItem("Northern Ireland", "Northern Ireland"));
                    break;

                case "Canada":
                    ddlState.Items.Add(new ListItem("Ontario", "Ontario"));
                    ddlState.Items.Add(new ListItem("Quebec", "Quebec"));
                    ddlState.Items.Add(new ListItem("Alberta", "Alberta"));
                    ddlState.Items.Add(new ListItem("British Columbia", "British Columbia"));
                    break;

                case "Australia":
                    ddlState.Items.Add(new ListItem("New South Wales", "New South Wales"));
                    ddlState.Items.Add(new ListItem("Victoria", "Victoria"));
                    ddlState.Items.Add(new ListItem("Queensland", "Queensland"));
                    ddlState.Items.Add(new ListItem("Western Australia", "Western Australia"));
                    break;
            }
        }

        protected void ddlState_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlDistrict.Items.Clear();
            ddlDistrict.Items.Add(new ListItem("Select District", ""));

            switch (ddlState.SelectedValue)
            {
                // India
                case "Maharashtra":
                    ddlDistrict.Items.Add(new ListItem("Kolhapur", "Kolhapur"));
                    ddlDistrict.Items.Add(new ListItem("Pune", "Pune"));
                    ddlDistrict.Items.Add(new ListItem("Mumbai", "Mumbai"));
                    ddlDistrict.Items.Add(new ListItem("Sangli", "Sangli"));
                    ddlDistrict.Items.Add(new ListItem("Satara", "Satara"));
                    ddlDistrict.Items.Add(new ListItem("Nashik", "Nashik"));
                    ddlDistrict.Items.Add(new ListItem("Nagpur", "Nagpur"));
                    break;

                case "Karnataka":
                    ddlDistrict.Items.Add(new ListItem("Bengaluru Urban", "Bengaluru Urban"));
                    ddlDistrict.Items.Add(new ListItem("Belagavi", "Belagavi"));
                    ddlDistrict.Items.Add(new ListItem("Mysuru", "Mysuru"));
                    ddlDistrict.Items.Add(new ListItem("Dharwad", "Dharwad"));
                    ddlDistrict.Items.Add(new ListItem("Ballari", "Ballari"));
                    break;

                case "Goa":
                    ddlDistrict.Items.Add(new ListItem("North Goa", "North Goa"));
                    ddlDistrict.Items.Add(new ListItem("South Goa", "South Goa"));
                    break;

                case "Gujarat":
                    ddlDistrict.Items.Add(new ListItem("Ahmedabad", "Ahmedabad"));
                    ddlDistrict.Items.Add(new ListItem("Surat", "Surat"));
                    ddlDistrict.Items.Add(new ListItem("Vadodara", "Vadodara"));
                    ddlDistrict.Items.Add(new ListItem("Rajkot", "Rajkot"));
                    break;

                case "Tamil Nadu":
                    ddlDistrict.Items.Add(new ListItem("Chennai", "Chennai"));
                    ddlDistrict.Items.Add(new ListItem("Coimbatore", "Coimbatore"));
                    ddlDistrict.Items.Add(new ListItem("Madurai", "Madurai"));
                    ddlDistrict.Items.Add(new ListItem("Salem", "Salem"));
                    break;

                // United States
                case "California":
                    ddlDistrict.Items.Add(new ListItem("Los Angeles County", "Los Angeles County"));
                    ddlDistrict.Items.Add(new ListItem("San Diego County", "San Diego County"));
                    ddlDistrict.Items.Add(new ListItem("Orange County", "Orange County"));
                    break;

                case "Texas":
                    ddlDistrict.Items.Add(new ListItem("Harris County", "Harris County"));
                    ddlDistrict.Items.Add(new ListItem("Dallas County", "Dallas County"));
                    ddlDistrict.Items.Add(new ListItem("Travis County", "Travis County"));
                    break;

                case "Florida":
                    ddlDistrict.Items.Add(new ListItem("Miami-Dade County", "Miami-Dade County"));
                    ddlDistrict.Items.Add(new ListItem("Orange County", "Orange County"));
                    ddlDistrict.Items.Add(new ListItem("Broward County", "Broward County"));
                    break;

                case "New York":
                    ddlDistrict.Items.Add(new ListItem("New York County", "New York County"));
                    ddlDistrict.Items.Add(new ListItem("Kings County", "Kings County"));
                    ddlDistrict.Items.Add(new ListItem("Queens County", "Queens County"));
                    break;

                // United Kingdom
                case "England":
                    ddlDistrict.Items.Add(new ListItem("Greater London", "Greater London"));
                    ddlDistrict.Items.Add(new ListItem("Greater Manchester", "Greater Manchester"));
                    ddlDistrict.Items.Add(new ListItem("West Midlands", "West Midlands"));
                    break;

                case "Scotland":
                    ddlDistrict.Items.Add(new ListItem("Glasgow", "Glasgow"));
                    ddlDistrict.Items.Add(new ListItem("Edinburgh", "Edinburgh"));
                    ddlDistrict.Items.Add(new ListItem("Aberdeen", "Aberdeen"));
                    break;

                case "Wales":
                    ddlDistrict.Items.Add(new ListItem("Cardiff", "Cardiff"));
                    ddlDistrict.Items.Add(new ListItem("Swansea", "Swansea"));
                    break;

                case "Northern Ireland":
                    ddlDistrict.Items.Add(new ListItem("Belfast", "Belfast"));
                    ddlDistrict.Items.Add(new ListItem("Derry", "Derry"));
                    break;

                // Canada
                case "Ontario":
                    ddlDistrict.Items.Add(new ListItem("Toronto", "Toronto"));
                    ddlDistrict.Items.Add(new ListItem("Ottawa", "Ottawa"));
                    ddlDistrict.Items.Add(new ListItem("Hamilton", "Hamilton"));
                    break;

                case "Quebec":
                    ddlDistrict.Items.Add(new ListItem("Montreal", "Montreal"));
                    ddlDistrict.Items.Add(new ListItem("Quebec City", "Quebec City"));
                    break;

                case "Alberta":
                    ddlDistrict.Items.Add(new ListItem("Calgary", "Calgary"));
                    ddlDistrict.Items.Add(new ListItem("Edmonton", "Edmonton"));
                    break;

                case "British Columbia":
                    ddlDistrict.Items.Add(new ListItem("Vancouver", "Vancouver"));
                    ddlDistrict.Items.Add(new ListItem("Victoria", "Victoria"));
                    break;

                // Australia
                case "New South Wales":
                    ddlDistrict.Items.Add(new ListItem("Sydney", "Sydney"));
                    ddlDistrict.Items.Add(new ListItem("Newcastle", "Newcastle"));
                    break;

                case "Victoria":
                    ddlDistrict.Items.Add(new ListItem("Melbourne", "Melbourne"));
                    ddlDistrict.Items.Add(new ListItem("Geelong", "Geelong"));
                    break;

                case "Queensland":
                    ddlDistrict.Items.Add(new ListItem("Brisbane", "Brisbane"));
                    ddlDistrict.Items.Add(new ListItem("Gold Coast", "Gold Coast"));
                    break;

                case "Western Australia":
                    ddlDistrict.Items.Add(new ListItem("Perth", "Perth"));
                    ddlDistrict.Items.Add(new ListItem("Bunbury", "Bunbury"));
                    break;
            }
        }


        // =====================================================
        // REGISTER STUDENT
        // =====================================================
        // =====================================================
        // CHECK DUPLICATE EMAIL
        // =====================================================

        private bool EmailExists(string email)
        {
            string connectionString =
                ConfigurationManager
                    .ConnectionStrings["StudentDBConnection"]
                    .ConnectionString;

            const string query =
                "SELECT TOP 1 1 FROM Students WHERE Email = @Email";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Email",
                        System.Data.SqlDbType.NVarChar,
                        150
                    ).Value = email.Trim();

                    connection.Open();

                    object result = command.ExecuteScalar();

                    return result != null;
                }
            }
        }
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            if (Session["EmailVerified"] == null ||
    !(bool)Session["EmailVerified"])
            {
                ShowError(
                    "Please verify the email address before registration."
                );

                return;
            }


            if (Session["OTPEmail"] == null ||
                !string.Equals(
                    Session["OTPEmail"].ToString(),
                    txtEmail.Text.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                Session["EmailVerified"] = false;

                ShowError(
                    "Please verify the current email address before registration."
                );

                return;
            }

            try
            {
                // Required field validation

                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    ShowError("Please enter the student's full name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    ShowError("Please enter an email address.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(hfMobileNumber.Value))
                {
                    ShowError("Please enter a valid mobile number.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtDOB.Text))
                {
                    ShowError("Please select the date of birth.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlGender.SelectedValue))
                {
                    ShowError("Please select a gender.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlCountry.SelectedValue))
                {
                    ShowError("Please select a country.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlState.SelectedValue))
                {
                    ShowError("Please select a state.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlDistrict.SelectedValue))
                {
                    ShowError("Please select a district.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlCourse.SelectedValue))
                {
                    ShowError("Please select a course.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlSemester.SelectedValue))
                {
                    ShowError("Please select a semester.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    ShowError("Please enter the student's address.");
                    return;
                }


                // Date of birth validation

                DateTime dateOfBirth;

                if (!DateTime.TryParse(txtDOB.Text, out dateOfBirth))
                {
                    ShowError("Please enter a valid date of birth.");
                    return;
                }

                if (dateOfBirth.Date > DateTime.Today)
                {
                    ShowError("Date of birth cannot be in the future.");
                    return;
                }


                // Profile photo validation

                if (!fuProfilePhoto.HasFile)
                {
                    ShowError("Please upload a profile photo.");
                    return;
                }

                string extension =
                    Path.GetExtension(fuProfilePhoto.FileName)
                        .ToLowerInvariant();

                string[] allowedExtensions =
                {
                    ".jpg",
                    ".jpeg",
                    ".png"
                };

                if (Array.IndexOf(allowedExtensions, extension) < 0)
                {
                    ShowError("Only JPG, JPEG and PNG profile photos are allowed.");
                    return;
                }


                // Maximum photo size = 5 MB

                const int maxFileSize = 5 * 1024 * 1024;

                if (fuProfilePhoto.PostedFile.ContentLength > maxFileSize)
                {
                    ShowError("Profile photo must be 5 MB or smaller.");
                    return;
                }


                // Get connection string

                string connectionString =
                    ConfigurationManager
                        .ConnectionStrings["StudentDBConnection"]
                        .ConnectionString;

                string email = txtEmail.Text.Trim();


                // Check duplicate email

                // Check duplicate email

                if (EmailExists(email))
                {
                    ShowError(
                        "A student is already registered with this Email Address."
                    );

                    return;
                }


                // Generate unique photo filename

                string uniqueFileName =
                    Guid.NewGuid().ToString("N") + extension;


                string uploadFolder =
                    Server.MapPath("~/Uploads/Students/");


                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }


                string physicalFilePath =
                    Path.Combine(
                        uploadFolder,
                        uniqueFileName
                    );


                string databasePhotoPath =
                    "~/Uploads/Students/" + uniqueFileName;


                // Save photo

                fuProfilePhoto.SaveAs(physicalFilePath);


                // SQL INSERT

                string insertQuery = @"
                    INSERT INTO Students
                    (
                        FullName,
                        Email,
                        MobileNumber,
                        Country,
                        State,
                        District,
                        Address,
                        Gender,
                        DateOfBirth,
                        Course,
                        Semester,
                        ProfilePhoto,
                        EmailVerified
                    )
                    VALUES
                    (
                        @FullName,
                        @Email,
                        @MobileNumber,
                        @Country,
                        @State,
                        @District,
                        @Address,
                        @Gender,
                        @DateOfBirth,
                        @Course,
                        @Semester,
                        @ProfilePhoto,
                        @EmailVerified
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);
                ";


                int studentId;


                try
                {
                    using (SqlConnection connection =
                        new SqlConnection(connectionString))
                    {
                        using (SqlCommand command =
                            new SqlCommand(insertQuery, connection))
                        {

                            command.Parameters.AddWithValue(
                                "@FullName",
                                txtFullName.Text.Trim()
                            );

                            command.Parameters.AddWithValue(
                                "@Email",
                                email
                            );

                            command.Parameters.AddWithValue(
                                "@MobileNumber",
                                hfMobileNumber.Value.Trim()
                            );

                            command.Parameters.AddWithValue(
                                "@Country",
                                ddlCountry.SelectedValue
                            );

                            command.Parameters.AddWithValue(
                                "@State",
                                ddlState.SelectedValue
                            );

                            command.Parameters.AddWithValue(
                                "@District",
                                ddlDistrict.SelectedValue
                            );

                            command.Parameters.AddWithValue(
                                "@Address",
                                txtAddress.Text.Trim()
                            );

                            command.Parameters.AddWithValue(
                                "@Gender",
                                ddlGender.SelectedValue
                            );

                            command.Parameters.AddWithValue(
                                "@DateOfBirth",
                                dateOfBirth
                            );

                            command.Parameters.AddWithValue(
                                "@Course",
                                ddlCourse.SelectedValue
                            );

                            command.Parameters.AddWithValue(
                                "@Semester",
                                ddlSemester.SelectedValue
                            );

                            command.Parameters.AddWithValue(
                                "@ProfilePhoto",
                                databasePhotoPath
                            );

                            // Temporary until OTP is implemented
                            command.Parameters.AddWithValue(
                                "@EmailVerified",
                                true
                            );


                            connection.Open();


                            studentId =
                                Convert.ToInt32(
                                    command.ExecuteScalar()
                                );
                        }
                    }
                }
                catch
                {
                    // Delete uploaded photo if DB insertion fails

                    if (File.Exists(physicalFilePath))
                    {
                        File.Delete(physicalFilePath);
                    }

                    throw;
                }


                // Clear form after successful registration

                // -----------------------------------------------------
                // Send Registration Confirmation Email
                // -----------------------------------------------------

                try
                {
                    EmailHelper.SendRegistrationConfirmation(
                        email,
                        txtFullName.Text.Trim(),
                        studentId,
                        ddlCourse.SelectedValue
                    );
                }
                catch
                {
                    // Registration should still succeed even if email fails
                }


                // -----------------------------------------------------
                // Send Admin Notification Email
                // -----------------------------------------------------

                try
                {
                    EmailHelper.SendAdminNotification(
                        txtFullName.Text.Trim(),
                        email,
                        ddlCourse.SelectedValue,
                        studentId
                    );
                }
                catch
                {
                    // Ignore email errors
                }


                // -----------------------------------------------------
                // Clear Form
                // -----------------------------------------------------

                ClearForm();

                lblMessage.ForeColor =
                    System.Drawing.Color.Green;

                lblMessage.Text =
                    "Student registered successfully. Student ID: "
                    + studentId;
            }
            catch (Exception)
            {
                ShowError(
                    "Registration could not be completed. Please check the entered details and try again."
                );
            }
        }



        // =====================================================
        // DISPLAY ERROR
        // =====================================================

        private void ShowError(string message)
        {
            lblMessage.ForeColor =
                System.Drawing.Color.Red;

            lblMessage.Text = message;
        }



        // =====================================================
        // CLEAR FORM
        // =====================================================

        private void ClearForm()
        {
            txtFullName.Text = "";
            txtEmail.Text = "";

            txtMobile.Text = "";
            hfMobileNumber.Value = "";

            txtDOB.Text = "";

            ddlGender.SelectedIndex = 0;


            // Reset Country

            LoadCountries();


            // Reset State

            ddlState.Items.Clear();

            ddlState.Items.Add(
                new ListItem(
                    "Select State",
                    ""
                )
            );


            // Reset District

            ddlDistrict.Items.Clear();

            ddlDistrict.Items.Add(
                new ListItem(
                    "Select District",
                    ""
                )
            );


            ddlCourse.SelectedIndex = 0;
            ddlSemester.SelectedIndex = 0;

            txtAddress.Text = "";
            Session.Remove("OTP");
            Session.Remove("OTPEmail");
            Session.Remove("OTPExpiry");
            Session.Remove("EmailVerified");

            txtOTP.Text = "";

            txtOTP.Enabled = true;

            btnVerifyOTP.Enabled = true;

            btnSendOTP.Enabled = true;

            btnResendOTP.Visible = true;

            pnlOTP.Visible = false;

            lblOTPStatus.Text = "";
        }



        // =====================================================
        // CLEAR BUTTON
        // =====================================================

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();

            lblMessage.Text = "";
        }


    }
}