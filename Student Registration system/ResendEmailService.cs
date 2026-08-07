using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Student_Registration_system
{
    public class ResendEmailService
    {
        public static async Task<bool> SendTestEmail(
            string receiverEmail)
        {
            try
            {
                string apiKey =
                    ConfigurationManager.AppSettings["ResendApiKey"];

                using (HttpClient client =
                    new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization =
                        new System.Net.Http.Headers.AuthenticationHeaderValue(
                            "Bearer",
                            apiKey);

                    var email = new
                    {
                        from = "onboarding@resend.dev",
                        to = receiverEmail,
                        subject = "Resend API Test",
                        html = @"
<h2>Hello!</h2>

<p>
This email was sent successfully using the
<b>Resend Email API</b>.
</p>"
                    };

                    string json =
                        JsonConvert.SerializeObject(email);

                    HttpContent content =
                        new StringContent(
                            json,
                            Encoding.UTF8,
                            "application/json");

                    HttpResponseMessage response =
                        await client.PostAsync(
                            "https://api.resend.com/emails",
                            content);

                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}