using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class UpdateProfile : System.Web.UI.Page
    {
        private string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["StudentDBConnection"]
                    .ConnectionString;
            }
        }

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
                LoadCountries();
                LoadStudentData();
            }
        }


        // ========================================
        // LOAD COUNTRIES
        // ========================================

        private void LoadCountries()
        {
            ddlCountry.Items.Clear();

            ddlCountry.Items.Add(
                new ListItem("Select Country", "")
            );

            ddlCountry.Items.Add(
                new ListItem("India", "India")
            );

            ddlCountry.Items.Add(
                new ListItem("United States", "United States")
            );

            ddlCountry.Items.Add(
                new ListItem("United Kingdom", "United Kingdom")
            );

            ddlCountry.Items.Add(
                new ListItem("Canada", "Canada")
            );

            ddlCountry.Items.Add(
                new ListItem("Australia", "Australia")
            );
        }


        // ========================================
        // LOAD STATES
        // ========================================

        private void LoadStates(string country)
        {
            ddlState.Items.Clear();

            ddlState.Items.Add(
                new ListItem("Select State", "")
            );

            if (country == "India")
            {
                ddlState.Items.Add(
                    new ListItem("Maharashtra", "Maharashtra")
                );

                ddlState.Items.Add(
                    new ListItem("Karnataka", "Karnataka")
                );

                ddlState.Items.Add(
                    new ListItem("Goa", "Goa")
                );

                ddlState.Items.Add(
                    new ListItem("Gujarat", "Gujarat")
                );
            }
            else if (country == "United States")
            {
                ddlState.Items.Add(
                    new ListItem("California", "California")
                );

                ddlState.Items.Add(
                    new ListItem("Texas", "Texas")
                );

                ddlState.Items.Add(
                    new ListItem("New York", "New York")
                );
            }
            else if (country == "United Kingdom")
            {
                ddlState.Items.Add(
                    new ListItem("England", "England")
                );

                ddlState.Items.Add(
                    new ListItem("Scotland", "Scotland")
                );

                ddlState.Items.Add(
                    new ListItem("Wales", "Wales")
                );
            }
            else if (country == "Canada")
            {
                ddlState.Items.Add(
                    new ListItem("Ontario", "Ontario")
                );

                ddlState.Items.Add(
                    new ListItem("Quebec", "Quebec")
                );

                ddlState.Items.Add(
                    new ListItem("British Columbia", "British Columbia")
                );
            }
            else if (country == "Australia")
            {
                ddlState.Items.Add(
                    new ListItem(
                        "New South Wales",
                        "New South Wales"
                    )
                );

                ddlState.Items.Add(
                    new ListItem("Victoria", "Victoria")
                );

                ddlState.Items.Add(
                    new ListItem("Queensland", "Queensland")
                );
            }
        }


        // ========================================
        // LOAD DISTRICTS
        // ========================================

        private void LoadDistricts(string state)
        {
            ddlDistrict.Items.Clear();

            ddlDistrict.Items.Add(
                new ListItem("Select District", "")
            );


            if (state == "Maharashtra")
            {
                ddlDistrict.Items.Add(
                    new ListItem("Kolhapur", "Kolhapur")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Pune", "Pune")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Mumbai", "Mumbai")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Sangli", "Sangli")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Satara", "Satara")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Nashik", "Nashik")
                );
            }
            else if (state == "Karnataka")
            {
                ddlDistrict.Items.Add(
                    new ListItem("Belagavi", "Belagavi")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Bengaluru", "Bengaluru")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Dharwad", "Dharwad")
                );
            }
            else if (state == "Goa")
            {
                ddlDistrict.Items.Add(
                    new ListItem("North Goa", "North Goa")
                );

                ddlDistrict.Items.Add(
                    new ListItem("South Goa", "South Goa")
                );
            }
            else if (state == "Gujarat")
            {
                ddlDistrict.Items.Add(
                    new ListItem("Ahmedabad", "Ahmedabad")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Surat", "Surat")
                );

                ddlDistrict.Items.Add(
                    new ListItem("Vadodara", "Vadodara")
                );
            }
            else
            {
                // Temporary fallback for other states/provinces
                ddlDistrict.Items.Add(
                    new ListItem(state, state)
                );
            }
        }


        // ========================================
        // LOAD LOGGED-IN STUDENT
        // ========================================

        private void LoadStudentData()
        {
            try
            {
                int studentId =
                    Convert.ToInt32(Session["StudentID"]);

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
                        ProfilePhoto
                    FROM Students
                    WHERE StudentID = @StudentID";


                using (SqlConnection connection =
                    new SqlConnection(ConnectionString))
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


                            // -----------------------
                            // Basic information
                            // -----------------------

                            txtStudentID.Text =
                                Convert.ToString(
                                    reader["StudentID"]
                                );

                            txtFullName.Text =
                                Convert.ToString(
                                    reader["FullName"]
                                );

                            txtEmail.Text =
                                Convert.ToString(
                                    reader["Email"]
                                );

                            txtMobile.Text =
                                Convert.ToString(
                                    reader["MobileNumber"]
                                );

                            txtAddress.Text =
                                Convert.ToString(
                                    reader["Address"]
                                );


                            // -----------------------
                            // Location
                            // -----------------------

                            string country =
                                Convert.ToString(
                                    reader["Country"]
                                );

                            string state =
                                Convert.ToString(
                                    reader["State"]
                                );

                            string district =
                                Convert.ToString(
                                    reader["District"]
                                );


                            SelectOrAdd(
                                ddlCountry,
                                country
                            );


                            LoadStates(country);

                            SelectOrAdd(
                                ddlState,
                                state
                            );


                            LoadDistricts(state);

                            SelectOrAdd(
                                ddlDistrict,
                                district
                            );


                            // -----------------------
                            // Profile photo
                            // -----------------------

                            string photoPath =
                                Convert.ToString(
                                    reader["ProfilePhoto"]
                                );

                            if (!string.IsNullOrWhiteSpace(photoPath))
                            {
                                imgCurrentPhoto.ImageUrl =
                                    ResolveUrl(photoPath);
                            }
                            else
                            {
                                imgCurrentPhoto.ImageUrl =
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
                lblUpdateMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblUpdateMessage.Text =
                    "Unable to load your profile information.";
            }
        }


        // Allows existing database locations to appear even
        // when they are not yet in our temporary location list.
        private void SelectOrAdd(
            DropDownList dropdown,
            string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            ListItem item =
                dropdown.Items.FindByValue(value);

            if (item == null)
            {
                dropdown.Items.Add(
                    new ListItem(value, value)
                );
            }

            dropdown.SelectedValue = value;
        }


        // ========================================
        // COUNTRY CHANGED
        // ========================================

        protected void ddlCountry_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadStates(
                ddlCountry.SelectedValue
            );

            ddlDistrict.Items.Clear();

            ddlDistrict.Items.Add(
                new ListItem(
                    "Select District",
                    ""
                )
            );
        }


        // ========================================
        // STATE CHANGED
        // ========================================

        protected void ddlState_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadDistricts(
                ddlState.SelectedValue
            );
        }


        // ========================================
        // BACK
        // ========================================

        protected void btnBackDashboard_Click(
            object sender,
            EventArgs e)
        {
            Response.Redirect(
                "~/Dashboard.aspx"
            );
        }


        // ========================================
        // UPDATE - NEXT STEP
        // ========================================

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["StudentID"] == null)
                {
                    Response.Redirect("~/Login.aspx");
                    return;
                }

                // -----------------------------
                // Basic validation
                // -----------------------------

                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    ShowError("Please enter your full name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMobile.Text))
                {
                    ShowError("Please enter your mobile number.");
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

                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    ShowError("Please enter your address.");
                    return;
                }


                int studentId =
                    Convert.ToInt32(Session["StudentID"]);

                string photoPath = GetExistingPhoto(studentId);


                // -----------------------------
                // New profile photo
                // -----------------------------

                if (fuNewPhoto.HasFile)
                {
                    string extension =
                        System.IO.Path.GetExtension(
                            fuNewPhoto.FileName
                        ).ToLower();

                    string[] allowedExtensions =
                    {
                ".jpg",
                ".jpeg",
                ".png"
            };

                    if (!allowedExtensions.Contains(extension))
                    {
                        ShowError(
                            "Only JPG, JPEG and PNG images are allowed."
                        );

                        return;
                    }


                    // Maximum 5 MB
                    if (fuNewPhoto.PostedFile.ContentLength >
                        5 * 1024 * 1024)
                    {
                        ShowError(
                            "Profile photo must be smaller than 5 MB."
                        );

                        return;
                    }


                    string newFileName =
                        "student_" +
                        studentId +
                        "_" +
                        DateTime.Now.ToString("yyyyMMddHHmmss") +
                        extension;


                    string folder =
                        Server.MapPath(
                            "~/Uploads/Students/"
                        );


                    if (!System.IO.Directory.Exists(folder))
                    {
                        System.IO.Directory.CreateDirectory(folder);
                    }


                    string physicalPath =
                        System.IO.Path.Combine(
                            folder,
                            newFileName
                        );


                    fuNewPhoto.SaveAs(physicalPath);


                    photoPath =
                        "~/Uploads/Students/" +
                        newFileName;
                }


                // -----------------------------
                // Update database
                // -----------------------------

                string query = @"
            UPDATE Students

            SET
                FullName = @FullName,
                MobileNumber = @MobileNumber,
                Country = @Country,
                State = @State,
                District = @District,
                Address = @Address,
                ProfilePhoto = @ProfilePhoto

            WHERE StudentID = @StudentID";


                using (SqlConnection connection =
                    new SqlConnection(ConnectionString))
                {
                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@FullName",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            txtFullName.Text.Trim();


                        command.Parameters.Add(
                            "@MobileNumber",
                            SqlDbType.NVarChar,
                            30
                        ).Value =
                            txtMobile.Text.Trim();


                        command.Parameters.Add(
                            "@Country",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            ddlCountry.SelectedValue;


                        command.Parameters.Add(
                            "@State",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            ddlState.SelectedValue;


                        command.Parameters.Add(
                            "@District",
                            SqlDbType.NVarChar,
                            100
                        ).Value =
                            ddlDistrict.SelectedValue;


                        command.Parameters.Add(
                            "@Address",
                            SqlDbType.NVarChar,
                            500
                        ).Value =
                            txtAddress.Text.Trim();


                        command.Parameters.Add(
                            "@ProfilePhoto",
                            SqlDbType.NVarChar,
                            500
                        ).Value =
                            string.IsNullOrWhiteSpace(photoPath)
                            ? (object)DBNull.Value
                            : photoPath;


                        command.Parameters.Add(
                            "@StudentID",
                            SqlDbType.Int
                        ).Value =
                            studentId;


                        connection.Open();

                        int rowsAffected =
                            command.ExecuteNonQuery();


                        if (rowsAffected > 0)
                        {
                            Session["StudentName"] =
                                    txtFullName.Text.Trim();
                            // Update current image immediately
                            if (!string.IsNullOrWhiteSpace(photoPath))
                            {
                                imgCurrentPhoto.ImageUrl =
                                    ResolveUrl(photoPath);
                            }


                            lblUpdateMessage.ForeColor =
                                System.Drawing.Color.Green;

                            lblUpdateMessage.Text =
                                "Profile updated successfully.";
                        }
                        else
                        {
                            ShowError(
                                "Profile could not be updated."
                            );
                        }
                    }
                }
            }
            catch (Exception)
            {
                ShowError(
                    "An error occurred while updating your profile."
                );
            }
        }
        private string GetExistingPhoto(int studentId)
        {
            string query = @"
        SELECT ProfilePhoto
        FROM Students
        WHERE StudentID = @StudentID";


            using (SqlConnection connection =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@StudentID",
                        SqlDbType.Int
                    ).Value = studentId;


                    connection.Open();

                    object result =
                        command.ExecuteScalar();


                    if (result == null ||
                        result == DBNull.Value)
                    {
                        return "";
                    }

                    return result.ToString();
                }
            }
        }


        private void ShowError(string message)
        {
            lblUpdateMessage.ForeColor =
                System.Drawing.Color.Red;

            lblUpdateMessage.Text = message;
        }
    }
}