using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;

namespace Student_Registration_system
{
    public static class EmailHelper
    {
        public static void SendApprovalEmail(
            string email,
            string studentName)
        {
            string subject =
                "Student Registration Approved";

            string body = $@"
<html>

<body style='font-family:Arial;background:#f4f6f8;padding:30px;'>

<div style='max-width:600px;
background:white;
padding:30px;
border-radius:10px;
margin:auto;'>

<h2 style='color:#16a34a;'>
Application Approved
</h2>

<p>
Dear <b>{studentName}</b>,
</p>

<p>
Congratulations!

Your student registration has been approved by the Administrator.
</p>

<p>
You can now log in to the Student Registration Portal.
</p>

<br/>

Regards,

<br/>

<b>Student Registration Team</b>

</div>

</body>

</html>";

            SendEmail(email, subject, body);
        }

        public static void SendRejectionEmail(
            string email,
            string studentName,
            string remark)
        {
            string subject =
                "Student Registration Rejected";

            string body = $@"
<html>

<body style='font-family:Arial;background:#f4f6f8;padding:30px;'>

<div style='max-width:600px;
background:white;
padding:30px;
border-radius:10px;
margin:auto;'>

<h2 style='color:#dc2626;'>
Application Rejected
</h2>

<p>
Dear <b>{studentName}</b>,
</p>

<p>
Unfortunately your application has been rejected.
</p>

<p>

<b>Reason:</b>

<br/><br/>

{remark}

</p>

<p>
You may contact the administrator for more information.
</p>

<br/>

Regards,

<br/>

<b>Student Registration Team</b>

</div>

</body>

</html>";

            SendEmail(email, subject, body);
        }
        public static void SendRegistrationConfirmation(
    string email,
    string studentName,
    int studentId,
    string course)
        {
            string subject =
                "Student Registration Successful";

            string body = $@"
<html>

<body style='font-family:Arial;background:#f4f6f8;padding:30px;'>

<div style='max-width:600px;
background:white;
padding:30px;
border-radius:10px;
margin:auto;'>

<h2 style='color:#2563eb;'>
Registration Successful
</h2>

<p>
Dear <b>{studentName}</b>,
</p>

<p>
Thank you for registering with the
<b>Student Registration System</b>.
</p>

<table style='width:100%;border-collapse:collapse;margin-top:20px;'>

<tr>
<td><b>Student ID</b></td>
<td>{studentId}</td>
</tr>

<tr>
<td><b>Course</b></td>
<td>{course}</td>
</tr>

<tr>
<td><b>Status</b></td>
<td>Pending Approval</td>
</tr>

<tr>
<td><b>Registration Date</b></td>
<td>{DateTime.Now:dd MMM yyyy hh:mm tt}</td>
</tr>

</table>

<p style='margin-top:25px;'>

Your registration has been received successfully.

The Administrator will review your application.

You will receive another email once your application has been approved or rejected.

</p>

<br/>

Regards,

<br/>

<b>Student Registration Team</b>

</div>

</body>

</html>";

            SendEmail(
                email,
                subject,
                body);
        }
        public static void SendAdminNotification(
    string studentName,
    string email,
    string course,
    int studentId)
        {
            string adminEmail =
                ConfigurationManager.AppSettings["AdminEmail"];

            string subject =
                "New Student Registration";

            string body = $@"
<html>

<body style='font-family:Arial;background:#f4f6f8;padding:30px;'>

<div style='max-width:600px;
background:white;
padding:30px;
border-radius:10px;
margin:auto;'>

<h2 style='color:#2563eb;'>
New Registration Received
</h2>

<p>
A new student has completed registration.
</p>

<table style='width:100%;border-collapse:collapse;'>

<tr>
<td><b>Student ID</b></td>
<td>{studentId}</td>
</tr>

<tr>
<td><b>Name</b></td>
<td>{studentName}</td>
</tr>

<tr>
<td><b>Email</b></td>
<td>{email}</td>
</tr>

<tr>
<td><b>Course</b></td>
<td>{course}</td>
</tr>

<tr>
<td><b>Submitted</b></td>
<td>{DateTime.Now:dd MMM yyyy hh:mm tt}</td>
</tr>

</table>

<p style='margin-top:25px;'>

Please review the application from the Admin Panel.

</p>

<br/>

<b>Student Registration System</b>

</div>

</body>

</html>";

            SendEmail(
                adminEmail,
                subject,
                body);
        }
        private static void SendEmail(
            string receiver,
            string subject,
            string body)
        {
            string senderEmail =
                ConfigurationManager
                .AppSettings["SenderEmail"];

            string senderName =
                ConfigurationManager
                .AppSettings["SenderName"];

            string password =
                ConfigurationManager
                .AppSettings["EmailAppPassword"];

            using (MailMessage mail =
                new MailMessage())
            {
                mail.From =
                    new MailAddress(
                        senderEmail,
                        senderName);

                mail.To.Add(receiver);

                mail.Subject = subject;

                mail.Body = body;

                mail.IsBodyHtml = true;

                using (SmtpClient smtp =
                    new SmtpClient(
                        "smtp.gmail.com",
                        587))
                {
                    smtp.EnableSsl = true;

                    smtp.Credentials =
                        new NetworkCredential(
                            senderEmail,
                            password);

                    smtp.Send(mail);
                }
            }
        }
    }
}