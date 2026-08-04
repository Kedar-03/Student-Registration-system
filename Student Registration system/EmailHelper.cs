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