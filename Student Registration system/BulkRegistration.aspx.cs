using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class BulkRegistration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCountries();

                ddlBulkState.Items.Clear();
                ddlBulkState.Items.Add(
                    new ListItem("Select State", "")
                );

                ddlBulkDistrict.Items.Clear();
                ddlBulkDistrict.Items.Add(
                    new ListItem("Select District", "")
                );

                Session["BulkStudents"] = CreateStudentTable();

                BindStudentGrid();
            }
        }
        private DataTable CreateStudentTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("FullName", typeof(string));
            dt.Columns.Add("Email", typeof(string));
            dt.Columns.Add("MobileNumber", typeof(string));
            dt.Columns.Add("DateOfBirth", typeof(DateTime));
            dt.Columns.Add("Gender", typeof(string));
            dt.Columns.Add("Country", typeof(string));
            dt.Columns.Add("State", typeof(string));
            dt.Columns.Add("District", typeof(string));
            dt.Columns.Add("Course", typeof(string));
            dt.Columns.Add("Semester", typeof(string));
            dt.Columns.Add("Address", typeof(string));

            return dt;
        }

        private DataTable GetStudentTable()
        {
            if (Session["BulkStudents"] == null)
            {
                Session["BulkStudents"] = CreateStudentTable();
            }

            return (DataTable)Session["BulkStudents"];
        }

        private void BindStudentGrid()
        {
            DataTable dt = GetStudentTable();

            gvBulkStudents.DataSource = dt;
            gvBulkStudents.DataBind();

            lblTemporaryCount.Text =
                dt.Rows.Count == 1
                ? "1 Record"
                : dt.Rows.Count + " Records";
        }


        private void LoadCountries()
        {
            ddlBulkCountry.Items.Clear();

            ddlBulkCountry.Items.Add(
                new ListItem("Select Country", "")
            );

            ddlBulkCountry.Items.Add(
                new ListItem("India", "India")
            );

            ddlBulkCountry.Items.Add(
                new ListItem(
                    "United States",
                    "United States"
                )
            );

            ddlBulkCountry.Items.Add(
                new ListItem(
                    "United Kingdom",
                    "United Kingdom"
                )
            );

            ddlBulkCountry.Items.Add(
                new ListItem("Canada", "Canada")
            );

            ddlBulkCountry.Items.Add(
                new ListItem("Australia", "Australia")
            );
        }


        protected void ddlBulkCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkState.Items.Clear();
            ddlBulkDistrict.Items.Clear();

            ddlBulkState.Items.Add(
                new ListItem("Select State", "")
            );

            ddlBulkDistrict.Items.Add(
                new ListItem("Select District", "")
            );

            switch (ddlBulkCountry.SelectedValue)
            {
                case "India":
                    ddlBulkState.Items.Add(new ListItem("Maharashtra", "Maharashtra"));
                    ddlBulkState.Items.Add(new ListItem("Karnataka", "Karnataka"));
                    ddlBulkState.Items.Add(new ListItem("Goa", "Goa"));
                    ddlBulkState.Items.Add(new ListItem("Gujarat", "Gujarat"));
                    ddlBulkState.Items.Add(new ListItem("Tamil Nadu", "Tamil Nadu"));
                    break;

                case "United States":
                    ddlBulkState.Items.Add(new ListItem("California", "California"));
                    ddlBulkState.Items.Add(new ListItem("Texas", "Texas"));
                    ddlBulkState.Items.Add(new ListItem("Florida", "Florida"));
                    ddlBulkState.Items.Add(new ListItem("New York", "New York"));
                    break;

                case "United Kingdom":
                    ddlBulkState.Items.Add(new ListItem("England", "England"));
                    ddlBulkState.Items.Add(new ListItem("Scotland", "Scotland"));
                    ddlBulkState.Items.Add(new ListItem("Wales", "Wales"));
                    ddlBulkState.Items.Add(new ListItem("Northern Ireland", "Northern Ireland"));
                    break;

                case "Canada":
                    ddlBulkState.Items.Add(new ListItem("Ontario", "Ontario"));
                    ddlBulkState.Items.Add(new ListItem("Quebec", "Quebec"));
                    ddlBulkState.Items.Add(new ListItem("Alberta", "Alberta"));
                    ddlBulkState.Items.Add(new ListItem("British Columbia", "British Columbia"));
                    break;

                case "Australia":
                    ddlBulkState.Items.Add(new ListItem("New South Wales", "New South Wales"));
                    ddlBulkState.Items.Add(new ListItem("Victoria", "Victoria"));
                    ddlBulkState.Items.Add(new ListItem("Queensland", "Queensland"));
                    ddlBulkState.Items.Add(new ListItem("Western Australia", "Western Australia"));
                    break;
            }
        }


        protected void ddlBulkState_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBulkDistrict.Items.Clear();

            ddlBulkDistrict.Items.Add(
                new ListItem("Select District", "")
            );

            switch (ddlBulkState.SelectedValue)
            {
                // INDIA

                case "Maharashtra":
                    ddlBulkDistrict.Items.Add(new ListItem("Kolhapur", "Kolhapur"));
                    ddlBulkDistrict.Items.Add(new ListItem("Pune", "Pune"));
                    ddlBulkDistrict.Items.Add(new ListItem("Mumbai", "Mumbai"));
                    ddlBulkDistrict.Items.Add(new ListItem("Sangli", "Sangli"));
                    ddlBulkDistrict.Items.Add(new ListItem("Satara", "Satara"));
                    ddlBulkDistrict.Items.Add(new ListItem("Nashik", "Nashik"));
                    ddlBulkDistrict.Items.Add(new ListItem("Nagpur", "Nagpur"));
                    break;

                case "Karnataka":
                    ddlBulkDistrict.Items.Add(new ListItem("Bengaluru Urban", "Bengaluru Urban"));
                    ddlBulkDistrict.Items.Add(new ListItem("Belagavi", "Belagavi"));
                    ddlBulkDistrict.Items.Add(new ListItem("Mysuru", "Mysuru"));
                    ddlBulkDistrict.Items.Add(new ListItem("Dharwad", "Dharwad"));
                    ddlBulkDistrict.Items.Add(new ListItem("Ballari", "Ballari"));
                    break;

                case "Goa":
                    ddlBulkDistrict.Items.Add(new ListItem("North Goa", "North Goa"));
                    ddlBulkDistrict.Items.Add(new ListItem("South Goa", "South Goa"));
                    break;

                case "Gujarat":
                    ddlBulkDistrict.Items.Add(new ListItem("Ahmedabad", "Ahmedabad"));
                    ddlBulkDistrict.Items.Add(new ListItem("Surat", "Surat"));
                    ddlBulkDistrict.Items.Add(new ListItem("Vadodara", "Vadodara"));
                    ddlBulkDistrict.Items.Add(new ListItem("Rajkot", "Rajkot"));
                    break;

                case "Tamil Nadu":
                    ddlBulkDistrict.Items.Add(new ListItem("Chennai", "Chennai"));
                    ddlBulkDistrict.Items.Add(new ListItem("Coimbatore", "Coimbatore"));
                    ddlBulkDistrict.Items.Add(new ListItem("Madurai", "Madurai"));
                    ddlBulkDistrict.Items.Add(new ListItem("Salem", "Salem"));
                    break;


                // UNITED STATES

                case "California":
                    ddlBulkDistrict.Items.Add(new ListItem("Los Angeles County", "Los Angeles County"));
                    ddlBulkDistrict.Items.Add(new ListItem("San Diego County", "San Diego County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Orange County", "Orange County"));
                    break;

                case "Texas":
                    ddlBulkDistrict.Items.Add(new ListItem("Harris County", "Harris County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Dallas County", "Dallas County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Travis County", "Travis County"));
                    break;

                case "Florida":
                    ddlBulkDistrict.Items.Add(new ListItem("Miami-Dade County", "Miami-Dade County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Orange County", "Orange County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Broward County", "Broward County"));
                    break;

                case "New York":
                    ddlBulkDistrict.Items.Add(new ListItem("New York County", "New York County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Kings County", "Kings County"));
                    ddlBulkDistrict.Items.Add(new ListItem("Queens County", "Queens County"));
                    break;


                // UNITED KINGDOM

                case "England":
                    ddlBulkDistrict.Items.Add(new ListItem("Greater London", "Greater London"));
                    ddlBulkDistrict.Items.Add(new ListItem("Greater Manchester", "Greater Manchester"));
                    ddlBulkDistrict.Items.Add(new ListItem("West Midlands", "West Midlands"));
                    break;

                case "Scotland":
                    ddlBulkDistrict.Items.Add(new ListItem("Glasgow", "Glasgow"));
                    ddlBulkDistrict.Items.Add(new ListItem("Edinburgh", "Edinburgh"));
                    ddlBulkDistrict.Items.Add(new ListItem("Aberdeen", "Aberdeen"));
                    break;

                case "Wales":
                    ddlBulkDistrict.Items.Add(new ListItem("Cardiff", "Cardiff"));
                    ddlBulkDistrict.Items.Add(new ListItem("Swansea", "Swansea"));
                    break;

                case "Northern Ireland":
                    ddlBulkDistrict.Items.Add(new ListItem("Belfast", "Belfast"));
                    ddlBulkDistrict.Items.Add(new ListItem("Derry", "Derry"));
                    break;


                // CANADA

                case "Ontario":
                    ddlBulkDistrict.Items.Add(new ListItem("Toronto", "Toronto"));
                    ddlBulkDistrict.Items.Add(new ListItem("Ottawa", "Ottawa"));
                    ddlBulkDistrict.Items.Add(new ListItem("Hamilton", "Hamilton"));
                    break;

                case "Quebec":
                    ddlBulkDistrict.Items.Add(new ListItem("Montreal", "Montreal"));
                    ddlBulkDistrict.Items.Add(new ListItem("Quebec City", "Quebec City"));
                    break;

                case "Alberta":
                    ddlBulkDistrict.Items.Add(new ListItem("Calgary", "Calgary"));
                    ddlBulkDistrict.Items.Add(new ListItem("Edmonton", "Edmonton"));
                    break;

                case "British Columbia":
                    ddlBulkDistrict.Items.Add(new ListItem("Vancouver", "Vancouver"));
                    ddlBulkDistrict.Items.Add(new ListItem("Victoria", "Victoria"));
                    break;


                // AUSTRALIA

                case "New South Wales":
                    ddlBulkDistrict.Items.Add(new ListItem("Sydney", "Sydney"));
                    ddlBulkDistrict.Items.Add(new ListItem("Newcastle", "Newcastle"));
                    break;

                case "Victoria":
                    ddlBulkDistrict.Items.Add(new ListItem("Melbourne", "Melbourne"));
                    ddlBulkDistrict.Items.Add(new ListItem("Geelong", "Geelong"));
                    break;

                case "Queensland":
                    ddlBulkDistrict.Items.Add(new ListItem("Brisbane", "Brisbane"));
                    ddlBulkDistrict.Items.Add(new ListItem("Gold Coast", "Gold Coast"));
                    break;

                case "Western Australia":
                    ddlBulkDistrict.Items.Add(new ListItem("Perth", "Perth"));
                    ddlBulkDistrict.Items.Add(new ListItem("Bunbury", "Bunbury"));
                    break;
            }
        }
        protected void btnAddRecord_Click(
     object sender,
     EventArgs e)
        {
            lblBulkMessage.Text = "";
            lblBulkMessage.ForeColor = System.Drawing.Color.Red;

            try
            {
                // Required fields

                if (string.IsNullOrWhiteSpace(txtBulkFullName.Text))
                {
                    ShowBulkError("Please enter the student's full name.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBulkEmail.Text))
                {
                    ShowBulkError("Please enter an email address.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBulkMobile.Text))
                {
                    ShowBulkError("Please enter a mobile number.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBulkDOB.Text))
                {
                    ShowBulkError("Please select the date of birth.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlBulkGender.SelectedValue))
                {
                    ShowBulkError("Please select a gender.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlBulkCountry.SelectedValue))
                {
                    ShowBulkError("Please select a country.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlBulkState.SelectedValue))
                {
                    ShowBulkError("Please select a state.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlBulkDistrict.SelectedValue))
                {
                    ShowBulkError("Please select a district.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlBulkCourse.SelectedValue))
                {
                    ShowBulkError("Please select a course.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlBulkSemester.SelectedValue))
                {
                    ShowBulkError("Please select a semester.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBulkAddress.Text))
                {
                    ShowBulkError("Please enter the student's address.");
                    return;
                }


                // DOB validation

                DateTime dob;

                if (!DateTime.TryParse(txtBulkDOB.Text, out dob))
                {
                    ShowBulkError("Please enter a valid date of birth.");
                    return;
                }

                if (dob.Date > DateTime.Today)
                {
                    ShowBulkError("Date of birth cannot be in the future.");
                    return;
                }


                string email = txtBulkEmail.Text.Trim();


                // Basic email validation

                try
                {
                    var emailAddress =
                        new System.Net.Mail.MailAddress(email);

                    if (!string.Equals(
                        emailAddress.Address,
                        email,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        ShowBulkError("Please enter a valid email address.");
                        return;
                    }
                }
                catch
                {
                    ShowBulkError("Please enter a valid email address.");
                    return;
                }


                DataTable dt = GetStudentTable();


                // Prevent duplicate email inside temporary list

                bool duplicateExists =
                    dt.AsEnumerable().Any(row =>
                        string.Equals(
                            row.Field<string>("Email"),
                            email,
                            StringComparison.OrdinalIgnoreCase
                        )
                    );

                if (duplicateExists)
                {
                    ShowBulkError(
                        "This Email Address already exists in the temporary list."
                    );

                    return;
                }


                // Add temporary record

                DataRow newRow = dt.NewRow();

                newRow["FullName"] =
                    txtBulkFullName.Text.Trim();

                newRow["Email"] = email;

                newRow["MobileNumber"] =
                    txtBulkMobile.Text.Trim();

                newRow["DateOfBirth"] = dob;

                newRow["Gender"] =
                    ddlBulkGender.SelectedValue;

                newRow["Country"] =
                    ddlBulkCountry.SelectedValue;

                newRow["State"] =
                    ddlBulkState.SelectedValue;

                newRow["District"] =
                    ddlBulkDistrict.SelectedValue;

                newRow["Course"] =
                    ddlBulkCourse.SelectedValue;

                newRow["Semester"] =
                    ddlBulkSemester.SelectedValue;

                newRow["Address"] =
                    txtBulkAddress.Text.Trim();


                dt.Rows.Add(newRow);

                Session["BulkStudents"] = dt;

                BindStudentGrid();

                ClearBulkEntryForm();


                lblBulkMessage.ForeColor =
                    System.Drawing.Color.Green;

                lblBulkMessage.Text =
                    "Student added to the temporary list successfully.";
            }
            catch
            {
                ShowBulkError(
                    "The student could not be added. Please check the entered information."
                );
            }
        }
        private void ShowBulkError(string message)
        {
            lblBulkMessage.ForeColor =
                System.Drawing.Color.Red;

            lblBulkMessage.Text = message;
        }


        private void ClearBulkEntryForm()
        {
            txtBulkFullName.Text = "";
            txtBulkEmail.Text = "";
            txtBulkMobile.Text = "";
            txtBulkDOB.Text = "";

            ddlBulkGender.SelectedIndex = 0;

            LoadCountries();

            ddlBulkState.Items.Clear();
            ddlBulkState.Items.Add(
                new ListItem("Select State", "")
            );

            ddlBulkDistrict.Items.Clear();
            ddlBulkDistrict.Items.Add(
                new ListItem("Select District", "")
            );

            ddlBulkCourse.SelectedIndex = 0;
            ddlBulkSemester.SelectedIndex = 0;

            txtBulkAddress.Text = "";
        }

        protected void btnRemoveSelected_Click(
            object sender,
            EventArgs e)
        {
            // Remove selected temporary records next
        }


        protected void btnClearAll_Click(
            object sender,
            EventArgs e)
        {
            // Clear temporary records next
        }


        protected void btnSaveAll_Click(
            object sender,
            EventArgs e)
        {
            // Bulk database insert next
        }
    }
}
