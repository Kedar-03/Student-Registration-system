using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class Dashboard : System.Web.UI.Page
    {
        // =====================================================
        // PAGE LOAD
        // =====================================================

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


        // =====================================================
        // LOAD STUDENT PROFILE
        // =====================================================

        private void LoadStudentProfile()
        {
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
                        RegistrationDate,
                        LastLoginDate,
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
                            // Student not found
                            if (!reader.Read())
                            {
                                Session.Clear();
                                Session.Abandon();

                                Response.Redirect(
                                    "~/Login.aspx"
                                );

                                return;
                            }


                            // =====================================
                            // FULL NAME
                            // =====================================

                            string fullName =
                                Convert.ToString(
                                    reader["FullName"]
                                );


                            lblWelcomeName.Text =
                                Server.HtmlEncode(fullName);


                            lblProfileName.Text =
                                Server.HtmlEncode(fullName);


                            lblFullName.Text =
                                Server.HtmlEncode(fullName);


                            // =====================================
                            // STUDENT ID
                            // =====================================

                            lblStudentID.Text =
                                Convert.ToString(
                                    reader["StudentID"]
                                );


                            // =====================================
                            // EMAIL
                            // =====================================

                            lblEmail.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Email"]
                                    )
                                );


                            // =====================================
                            // MOBILE NUMBER
                            // =====================================

                            lblMobile.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["MobileNumber"]
                                    )
                                );


                            // =====================================
                            // GENDER
                            // =====================================

                            lblGender.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Gender"]
                                    )
                                );


                            // =====================================
                            // DATE OF BIRTH
                            // =====================================

                            if (reader["DateOfBirth"] != DBNull.Value)
                            {
                                lblDOB.Text =
                                    Convert.ToDateTime(
                                        reader["DateOfBirth"]
                                    ).ToString(
                                        "dd MMMM yyyy"
                                    );
                            }
                            else
                            {
                                lblDOB.Text = "-";
                            }


                            // =====================================
                            // REGISTRATION DATE
                            // =====================================

                            if (reader["RegistrationDate"] != DBNull.Value)
                            {
                                lblRegistrationDate.Text =
                                    Convert.ToDateTime(
                                        reader["RegistrationDate"]
                                    ).ToString(
                                        "dd MMM yyyy hh:mm tt"
                                    );
                            }
                            else
                            {
                                lblRegistrationDate.Text = "-";
                            }


                            // =====================================
                            // LAST LOGIN DATE & TIME
                            // =====================================

                            if (reader["LastLoginDate"] != DBNull.Value)
                            {
                                lblLastLogin.Text =
                                    Convert.ToDateTime(
                                        reader["LastLoginDate"]
                                    ).ToString(
                                        "dd MMM yyyy hh:mm tt"
                                    );
                            }
                            else
                            {
                                lblLastLogin.Text =
                                    "First Login";
                            }


                            // =====================================
                            // COUNTRY
                            // =====================================

                            lblCountry.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Country"]
                                    )
                                );


                            // =====================================
                            // STATE
                            // =====================================

                            lblState.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["State"]
                                    )
                                );


                            // =====================================
                            // DISTRICT
                            // =====================================

                            lblDistrict.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["District"]
                                    )
                                );


                            // =====================================
                            // ADDRESS
                            // =====================================

                            lblAddress.Text =
                                Server.HtmlEncode(
                                    Convert.ToString(
                                        reader["Address"]
                                    )
                                );


                            // =====================================
                            // PROFILE PHOTO
                            // =====================================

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


        // =====================================================
        // EDIT PROFILE
        // =====================================================

        protected void btnEditProfile_Click(
            object sender,
            EventArgs e)
        {
            Response.Redirect(
                "~/UpdateProfile.aspx"
            );
        }


        // =====================================================
        // CHANGE PASSWORD
        // =====================================================

        protected void btnChangePassword_Click(
            object sender,
            EventArgs e)
        {
            Response.Redirect(
                "~/ChangePassword.aspx"
            );
        }


        // =====================================================
        // LOGOUT
        // =====================================================

        protected void btnLogout_Click(
            object sender,
            EventArgs e)
        {
            Session.Clear();

            Session.Abandon();


            Response.Redirect(
                "~/Login.aspx"
            );
        }
    }
}