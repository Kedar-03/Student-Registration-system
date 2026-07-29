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
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent direct access without login
            if (Session["StudentID"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadStudentProfile();
            }
        }
        private void LoadStudentProfile()
        {
            try
            {
                int studentId =
                    Convert.ToInt32(Session["StudentID"]);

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
                Country,
                State,
                District,
                Address,
                Gender,
                DateOfBirth,
                ProfilePhoto
            FROM Students
            WHERE StudentID = @StudentID";

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@StudentID",
                            SqlDbType.Int
                        ).Value = studentId;

                        connection.Open();

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                Session.Clear();

                                Response.Redirect(
                                    "~/Login.aspx"
                                );

                                return;
                            }


                            string fullName =
                                Convert.ToString(
                                    reader["FullName"]
                                );


                            lblWelcomeName.Text =
                                Server.HtmlEncode(fullName);

                            lblProfileName.Text =
                                Server.HtmlEncode(fullName);

                            lblStudentID.Text =
                                Convert.ToString(
                                    reader["StudentID"]
                                );

                            lblFullName.Text =
                                Server.HtmlEncode(fullName);

                            lblEmail.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Email"]
                                    )
                                );

                            lblMobile.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["MobileNumber"]
                                    )
                                );

                            lblCountry.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Country"]
                                    )
                                );

                            lblState.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["State"]
                                    )
                                );

                            lblDistrict.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["District"]
                                    )
                                );

                            lblAddress.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Address"]
                                    )
                                );

                            lblGender.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Gender"]
                                    )
                                );


                            if (reader["DateOfBirth"] != DBNull.Value)
                            {
                                lblDOB.Text =
                                    Convert.ToDateTime(
                                        reader["DateOfBirth"]
                                    ).ToString("dd MMMM yyyy");
                            }
                            else
                            {
                                lblDOB.Text = "-";
                            }


                            string photoPath =
                                Convert.ToString(
                                    reader["ProfilePhoto"]
                                );

                            if (!string.IsNullOrWhiteSpace(photoPath))
                            {
                                imgProfile.ImageUrl =
                                    ResolveUrl(photoPath);
                            }
                            else
                            {
                                imgProfile.ImageUrl =
                                    ResolveUrl(
                                        "~/Uploads/Students/default.png"
                                    );
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblDashboardMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblDashboardMessage.Text =
                    "Unable to load your profile information.";
            }
        }
        protected void btnLogout_Click(
    object sender,
    EventArgs e)
        {
            Session.Clear();
            Session.Abandon();

            Response.Redirect("~/Login.aspx");
        }
        protected void btnEditProfile_Click(
    object sender,
    EventArgs e)
        {
            Response.Redirect("~/UpdateProfile.aspx");
        }
    }
}


