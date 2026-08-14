using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class AcademicSetup : System.Web.UI.Page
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
            if (!IsPostBack)
            {
                LoadAcademicYears();
                LoadInstitutes();
                LoadDivisions();
                LoadSubjects();
                LoadFaculty();
            }
        }


        // =====================================================
        // ACADEMIC YEAR + INSTITUTE
        // =====================================================

        protected void btnSaveAcademic_Click(object sender, EventArgs e)
        {
            string academicYear = txtAcademicYear.Text.Trim();
            string instituteName = txtInstituteName.Text.Trim();
            string instituteCode = txtInstituteCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(academicYear))
            {
                ShowMessage("Please enter academic year.");
                return;
            }

            if (string.IsNullOrWhiteSpace(instituteName))
            {
                ShowMessage("Please enter institute name.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                con.Open();

                // Check academic year
                int academicYearID;

                using (SqlCommand checkYear = new SqlCommand(
                    "SELECT AcademicYearID FROM AcademicYears WHERE AcademicYear=@AcademicYear",
                    con))
                {
                    checkYear.Parameters.AddWithValue(
                        "@AcademicYear",
                        academicYear);

                    object result = checkYear.ExecuteScalar();

                    if (result != null)
                    {
                        academicYearID = Convert.ToInt32(result);
                    }
                    else
                    {
                        using (SqlCommand insertYear = new SqlCommand(
                            @"INSERT INTO AcademicYears
                              (AcademicYear, IsActive)
                              VALUES
                              (@AcademicYear, 1);
                              SELECT SCOPE_IDENTITY();",
                            con))
                        {
                            insertYear.Parameters.AddWithValue(
                                "@AcademicYear",
                                academicYear);

                            academicYearID =
                                Convert.ToInt32(insertYear.ExecuteScalar());
                        }
                    }
                }


                // Check institute
                using (SqlCommand checkInstitute = new SqlCommand(
                    @"SELECT InstituteID
                      FROM Institutes
                      WHERE InstituteName=@InstituteName",
                    con))
                {
                    checkInstitute.Parameters.AddWithValue(
                        "@InstituteName",
                        instituteName);

                    object result =
                        checkInstitute.ExecuteScalar();

                    if (result == null)
                    {
                        using (SqlCommand insertInstitute = new SqlCommand(
                            @"INSERT INTO Institutes
                              (
                                  InstituteName,
                                  InstituteCode,
                                  IsActive
                              )
                              VALUES
                              (
                                  @InstituteName,
                                  @InstituteCode,
                                  1
                              )",
                            con))
                        {
                            insertInstitute.Parameters.AddWithValue(
                                "@InstituteName",
                                instituteName);

                            insertInstitute.Parameters.AddWithValue(
                                "@InstituteCode",
                                string.IsNullOrWhiteSpace(instituteCode)
                                    ? (object)DBNull.Value
                                    : instituteCode);

                            insertInstitute.ExecuteNonQuery();
                        }
                    }
                }
            }

            ShowMessage("Academic year and institute saved successfully.");

            ClearAcademicFields();

            LoadAcademicYears();
            LoadInstitutes();
        }


        // =====================================================
        // DIVISION
        // =====================================================

        protected void btnSaveDivision_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlDivisionAcademicYear.SelectedValue))
            {
                ShowMessage("Please select academic year.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlDivisionInstitute.SelectedValue))
            {
                ShowMessage("Please select institute.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ddlDivisionCourse.SelectedValue))
            {
                ShowMessage("Please select course.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDivisionSemester.Text.Trim()))
            {
                ShowMessage("Please enter semester.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDivisionName.Text.Trim()))
            {
                ShowMessage("Please enter division.");
                return;
            }

            int strength;

            if (!int.TryParse(
                txtClassStrength.Text.Trim(),
                out strength) ||
                strength < 1)
            {
                ShowMessage("Please enter a valid class strength.");
                return;
            }


            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO Divisions
                    (
                        AcademicYearID,
                        InstituteID,
                        Course,
                        Semester,
                        DivisionName,
                        ClassStrength,
                        IsActive
                    )
                    VALUES
                    (
                        @AcademicYearID,
                        @InstituteID,
                        @Course,
                        @Semester,
                        @DivisionName,
                        @ClassStrength,
                        1
                    )";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@AcademicYearID",
                        ddlDivisionAcademicYear.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@InstituteID",
                        ddlDivisionInstitute.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@Course",
                        ddlDivisionCourse.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@Semester",
                        txtDivisionSemester.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@DivisionName",
                        txtDivisionName.Text.Trim());

                    cmd.Parameters.AddWithValue(
                        "@ClassStrength",
                        strength);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Division saved successfully.");

            ClearDivisionFields();

            LoadDivisions();
        }


        // =====================================================
        // SUBJECT
        // =====================================================

        protected void btnSaveSubject_Click(object sender, EventArgs e)
        {
            string code = txtSubjectCode.Text.Trim();
            string name = txtSubjectName.Text.Trim();
            string course = ddlSubjectCourse.SelectedValue;
            string semester = txtSubjectSemester.Text.Trim();
            string type = ddlSubjectType.SelectedValue;

            int weeklyHours;

            if (string.IsNullOrWhiteSpace(code))
            {
                ShowMessage("Please enter subject code.");
                return;
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter subject name.");
                return;
            }

            if (string.IsNullOrWhiteSpace(course))
            {
                ShowMessage("Please select course.");
                return;
            }

            if (string.IsNullOrWhiteSpace(semester))
            {
                ShowMessage("Please enter semester.");
                return;
            }

            if (string.IsNullOrWhiteSpace(type))
            {
                ShowMessage("Please select subject type.");
                return;
            }

            if (!int.TryParse(
                txtWeeklyHours.Text.Trim(),
                out weeklyHours) ||
                weeklyHours < 1)
            {
                ShowMessage("Please enter valid weekly hours.");
                return;
            }


            bool requiresLab =
                type.Equals(
                    "Practical",
                    StringComparison.OrdinalIgnoreCase);


            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO Subjects
                    (
                        SubjectCode,
                        SubjectName,
                        Course,
                        Semester,
                        SubjectType,
                        WeeklyHours,
                        RequiresLab,
                        IsActive
                    )
                    VALUES
                    (
                        @SubjectCode,
                        @SubjectName,
                        @Course,
                        @Semester,
                        @SubjectType,
                        @WeeklyHours,
                        @RequiresLab,
                        1
                    )";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SubjectCode",
                        code);

                    cmd.Parameters.AddWithValue(
                        "@SubjectName",
                        name);

                    cmd.Parameters.AddWithValue(
                        "@Course",
                        course);

                    cmd.Parameters.AddWithValue(
                        "@Semester",
                        semester);

                    cmd.Parameters.AddWithValue(
                        "@SubjectType",
                        type);

                    cmd.Parameters.AddWithValue(
                        "@WeeklyHours",
                        weeklyHours);

                    cmd.Parameters.AddWithValue(
                        "@RequiresLab",
                        requiresLab);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Subject saved successfully.");

            ClearSubjectFields();

            LoadSubjects();
        }


        // =====================================================
        // FACULTY
        // =====================================================

        protected void btnSaveFaculty_Click(object sender, EventArgs e)
        {
            string name = txtFacultyName.Text.Trim();
            string employeeCode = txtEmployeeCode.Text.Trim();
            string email = txtFacultyEmail.Text.Trim();
            string mobile = txtFacultyMobile.Text.Trim();
            string department = txtFacultyDepartment.Text.Trim();


            if (string.IsNullOrWhiteSpace(name))
            {
                ShowMessage("Please enter faculty name.");
                return;
            }

            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                ShowMessage("Please enter employee code.");
                return;
            }


            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO Faculty
                    (
                        FacultyName,
                        EmployeeCode,
                        Email,
                        MobileNumber,
                        Department,
                        IsActive
                    )
                    VALUES
                    (
                        @FacultyName,
                        @EmployeeCode,
                        @Email,
                        @MobileNumber,
                        @Department,
                        1
                    )";

                using (SqlCommand cmd =
                       new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@FacultyName",
                        name);

                    cmd.Parameters.AddWithValue(
                        "@EmployeeCode",
                        employeeCode);

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        string.IsNullOrWhiteSpace(email)
                            ? (object)DBNull.Value
                            : email);

                    cmd.Parameters.AddWithValue(
                        "@MobileNumber",
                        string.IsNullOrWhiteSpace(mobile)
                            ? (object)DBNull.Value
                            : mobile);

                    cmd.Parameters.AddWithValue(
                        "@Department",
                        string.IsNullOrWhiteSpace(department)
                            ? (object)DBNull.Value
                            : department);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage("Faculty saved successfully.");

            ClearFacultyFields();

            LoadFaculty();
        }


        // =====================================================
        // LOAD ACADEMIC YEARS
        // =====================================================

        private void LoadAcademicYears()
        {
            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        AcademicYearID,
                        AcademicYear
                    FROM AcademicYears
                    WHERE IsActive = 1
                    ORDER BY AcademicYear DESC";

                using (SqlDataAdapter da =
                       new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlDivisionAcademicYear.DataSource = dt;

                    ddlDivisionAcademicYear.DataTextField =
                        "AcademicYear";

                    ddlDivisionAcademicYear.DataValueField =
                        "AcademicYearID";

                    ddlDivisionAcademicYear.DataBind();
                }
            }

            ddlDivisionAcademicYear.Items.Insert(
                0,
                new System.Web.UI.WebControls.ListItem(
                    "-- Select Academic Year --",
                    ""));
        }


        // =====================================================
        // LOAD INSTITUTES
        // =====================================================

        private void LoadInstitutes()
        {
            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        InstituteID,
                        InstituteName
                    FROM Institutes
                    WHERE IsActive = 1
                    ORDER BY InstituteName";

                using (SqlDataAdapter da =
                       new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlDivisionInstitute.DataSource = dt;

                    ddlDivisionInstitute.DataTextField =
                        "InstituteName";

                    ddlDivisionInstitute.DataValueField =
                        "InstituteID";

                    ddlDivisionInstitute.DataBind();
                }
            }

            ddlDivisionInstitute.Items.Insert(
                0,
                new System.Web.UI.WebControls.ListItem(
                    "-- Select Institute --",
                    ""));
        }


        // =====================================================
        // LOAD DIVISIONS
        // =====================================================

        private void LoadDivisions()
        {
            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        d.DivisionID,
                        a.AcademicYear,
                        i.InstituteName,
                        d.Course,
                        d.Semester,
                        d.DivisionName,
                        d.ClassStrength
                    FROM Divisions d
                    INNER JOIN AcademicYears a
                        ON d.AcademicYearID =
                           a.AcademicYearID
                    INNER JOIN Institutes i
                        ON d.InstituteID =
                           i.InstituteID
                    ORDER BY
                        a.AcademicYear DESC,
                        d.Course,
                        d.Semester,
                        d.DivisionName";

                using (SqlDataAdapter da =
                       new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvDivisions.DataSource = dt;

                    gvDivisions.DataBind();
                }
            }
        }


        // =====================================================
        // LOAD SUBJECTS
        // =====================================================

        private void LoadSubjects()
        {
            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        SubjectID,
                        SubjectCode,
                        SubjectName,
                        Course,
                        Semester,
                        SubjectType,
                        WeeklyHours
                    FROM Subjects
                    ORDER BY
                        Course,
                        Semester,
                        SubjectName";

                using (SqlDataAdapter da =
                       new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvSubjects.DataSource = dt;

                    gvSubjects.DataBind();
                }
            }
        }


        // =====================================================
        // LOAD FACULTY
        // =====================================================

        private void LoadFaculty()
        {
            using (SqlConnection con =
                   new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        FacultyID,
                        FacultyName,
                        EmployeeCode,
                        Email,
                        Department
                    FROM Faculty
                    ORDER BY FacultyName";

                using (SqlDataAdapter da =
                       new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvFaculty.DataSource = dt;

                    gvFaculty.DataBind();
                }
            }
        }


        // =====================================================
        // RESET
        // =====================================================

        protected void btnResetAcademic_Click(
            object sender,
            EventArgs e)
        {
            ClearAcademicFields();
        }


        protected void btnResetDivision_Click(
            object sender,
            EventArgs e)
        {
            ClearDivisionFields();
        }


        protected void btnResetSubject_Click(
            object sender,
            EventArgs e)
        {
            ClearSubjectFields();
        }


        protected void btnResetFaculty_Click(
            object sender,
            EventArgs e)
        {
            ClearFacultyFields();
        }


        private void ClearAcademicFields()
        {
            txtAcademicYear.Text = "";
            txtInstituteName.Text = "";
            txtInstituteCode.Text = "";
        }


        private void ClearDivisionFields()
        {
            ddlDivisionAcademicYear.SelectedIndex = 0;
            ddlDivisionInstitute.SelectedIndex = 0;
            ddlDivisionCourse.SelectedIndex = 0;

            txtDivisionSemester.Text = "";
            txtDivisionName.Text = "";
            txtClassStrength.Text = "";
        }


        private void ClearSubjectFields()
        {
            txtSubjectCode.Text = "";
            txtSubjectName.Text = "";

            ddlSubjectCourse.SelectedIndex = 0;
            ddlSubjectType.SelectedIndex = 0;

            txtSubjectSemester.Text = "";
            txtWeeklyHours.Text = "1";
        }


        private void ClearFacultyFields()
        {
            txtFacultyName.Text = "";
            txtEmployeeCode.Text = "";
            txtFacultyEmail.Text = "";
            txtFacultyMobile.Text = "";
            txtFacultyDepartment.Text = "";
        }


        // =====================================================
        // MESSAGE
        // =====================================================

        private void ShowMessage(string message)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "AcademicSetupMessage",
                "alert('" +
                message.Replace("'", "\\'") +
                "');",
                true);
        }
    }
}