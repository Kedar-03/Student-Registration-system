using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class FacultyAvailability : System.Web.UI.Page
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
                LoadFaculty();
                LoadSubjects();
                LoadDivisions();
                LoadWorkingDays();
                LoadPeriods();

                LoadFacultyAvailability();
            }
        }


        // =====================================================
        // FACULTY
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
                        EmployeeCode
                    FROM Faculty
                    WHERE IsActive = 1
                    ORDER BY FacultyName";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlFaculty.DataSource = dt;

                    ddlFaculty.DataTextField =
                        "FacultyName";

                    ddlFaculty.DataValueField =
                        "FacultyID";

                    ddlFaculty.DataBind();
                }
            }

            ddlFaculty.Items.Insert(
                0,
                new ListItem(
                    "-- Select Faculty --",
                    ""));
        }


        // =====================================================
        // SUBJECTS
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
                        Semester
                    FROM Subjects
                    WHERE IsActive = 1
                    ORDER BY Course, Semester, SubjectName";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlSubject.DataSource = dt;

                    ddlSubject.DataTextField =
                        "SubjectName";

                    ddlSubject.DataValueField =
                        "SubjectID";

                    ddlSubject.DataBind();
                }
            }

            ddlSubject.Items.Insert(
                0,
                new ListItem(
                    "-- Select Subject --",
                    ""));
        }


        // =====================================================
        // DIVISIONS
        // =====================================================

        private void LoadDivisions()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        DivisionID,
                        DivisionName,
                        Course,
                        Semester,
                        ClassStrength
                    FROM Divisions
                    WHERE IsActive = 1
                    ORDER BY
                        Course,
                        Semester,
                        DivisionName";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlDivision.DataSource = dt;

                    ddlDivision.DataTextField =
                        "DivisionName";

                    ddlDivision.DataValueField =
                        "DivisionID";

                    ddlDivision.DataBind();
                }
            }

            ddlDivision.Items.Insert(
                0,
                new ListItem(
                    "-- Select Division --",
                    ""));
        }


        // =====================================================
        // WORKING DAYS
        // =====================================================

        private void LoadWorkingDays()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        WorkingDayID,
                        DayName
                    FROM WorkingDays
                    WHERE IsWorkingDay = 1
                    ORDER BY WorkingDayID";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlWorkingDay.DataSource = dt;

                    ddlWorkingDay.DataTextField =
                        "DayName";

                    ddlWorkingDay.DataValueField =
                        "WorkingDayID";

                    ddlWorkingDay.DataBind();
                }
            }

            ddlWorkingDay.Items.Insert(
                0,
                new ListItem(
                    "-- Select Day --",
                    ""));
        }


        // =====================================================
        // PERIODS
        // =====================================================

        private void LoadPeriods()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
            SELECT
                PeriodID,
                PeriodNumber,
                PeriodName,
                StartTime,
                EndTime,
                IsBreak
            FROM Periods
            WHERE IsActive = 1
            ORDER BY PeriodNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlPeriod.Items.Clear();

                    ddlPeriod.Items.Add(
                        new ListItem(
                            "-- Select Period --",
                            ""));

                    foreach (DataRow row in dt.Rows)
                    {
                        string text =
                            row["PeriodName"].ToString();

                        // SQL Server TIME is returned as TimeSpan
                        if (row["StartTime"] != DBNull.Value &&
                            row["EndTime"] != DBNull.Value)
                        {
                            TimeSpan startTime =
                                (TimeSpan)row["StartTime"];

                            TimeSpan endTime =
                                (TimeSpan)row["EndTime"];

                            text +=
                                " (" +
                                startTime.ToString(@"hh\:mm") +
                                " - " +
                                endTime.ToString(@"hh\:mm") +
                                ")";
                        }

                        // Identify break periods
                        if (row["IsBreak"] != DBNull.Value &&
                            Convert.ToBoolean(row["IsBreak"]))
                        {
                            text += " - BREAK";
                        }

                        ddlPeriod.Items.Add(
                            new ListItem(
                                text,
                                row["PeriodID"].ToString()));
                    }
                }
            }
        }

        // =====================================================
        // SAVE
        // =====================================================

        protected void btnSaveAvailability_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlFaculty.SelectedValue))
            {
                ShowMessage(
                    "Please select a faculty member.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlSubject.SelectedValue))
            {
                ShowMessage(
                    "Please select a subject.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlDivision.SelectedValue))
            {
                ShowMessage(
                    "Please select a division.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlWorkingDay.SelectedValue))
            {
                ShowMessage(
                    "Please select a working day.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlPeriod.SelectedValue))
            {
                ShowMessage(
                    "Please select a period.");

                return;
            }


            int facultyID =
                Convert.ToInt32(
                    ddlFaculty.SelectedValue);

            int subjectID =
                Convert.ToInt32(
                    ddlSubject.SelectedValue);

            int divisionID =
                Convert.ToInt32(
                    ddlDivision.SelectedValue);

            int workingDayID =
                Convert.ToInt32(
                    ddlWorkingDay.SelectedValue);

            int periodID =
                Convert.ToInt32(
                    ddlPeriod.SelectedValue);

            bool isAvailable =
                ddlAvailability.SelectedValue == "1";


            // =================================================
            // VALIDATE SUBJECT / DIVISION COMPATIBILITY
            // =================================================

            if (!IsSubjectCompatibleWithDivision(
                subjectID,
                divisionID))
            {
                ShowMessage(
                    "The selected subject does not belong to the selected course/semester.");

                return;
            }


            // =================================================
            // BREAK VALIDATION
            // =================================================

            if (IsBreakPeriod(periodID))
            {
                ShowMessage(
                    "A break period cannot be assigned as faculty availability.");

                return;
            }


            // =================================================
            // DUPLICATE CHECK
            // =================================================

            if (AvailabilityExists(
                facultyID,
                subjectID,
                divisionID,
                workingDayID,
                periodID))
            {
                ShowMessage(
                    "This faculty availability record already exists.");

                return;
            }


            // =================================================
            // INSERT
            // =================================================

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO FacultyAvailability
                    (
                        FacultyID,
                        SubjectID,
                        DivisionID,
                        WorkingDayID,
                        PeriodID,
                        IsAvailable
                    )
                    VALUES
                    (
                        @FacultyID,
                        @SubjectID,
                        @DivisionID,
                        @WorkingDayID,
                        @PeriodID,
                        @IsAvailable
                    )";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@FacultyID",
                        facultyID);

                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        subjectID);

                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);

                    cmd.Parameters.AddWithValue(
                        "@WorkingDayID",
                        workingDayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    cmd.Parameters.AddWithValue(
                        "@IsAvailable",
                        isAvailable);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }


            ShowMessage(
                "Faculty availability saved successfully.");

            ClearFields();

            LoadFacultyAvailability();
        }


        // =====================================================
        // SUBJECT / DIVISION VALIDATION
        // =====================================================

        private bool IsSubjectCompatibleWithDivision(
            int subjectID,
            int divisionID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM Subjects s
                    INNER JOIN Divisions d
                        ON s.Course = d.Course
                        AND s.Semester = d.Semester
                    WHERE
                        s.SubjectID = @SubjectID
                        AND d.DivisionID = @DivisionID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        subjectID);

                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }


        // =====================================================
        // BREAK CHECK
        // =====================================================

        private bool IsBreakPeriod(
            int periodID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT IsBreak
                    FROM Periods
                    WHERE PeriodID = @PeriodID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    con.Open();

                    object result =
                        cmd.ExecuteScalar();

                    if (result == null ||
                        result == DBNull.Value)
                    {
                        return false;
                    }

                    return Convert.ToBoolean(result);
                }
            }
        }


        // =====================================================
        // DUPLICATE CHECK
        // =====================================================

        private bool AvailabilityExists(
            int facultyID,
            int subjectID,
            int divisionID,
            int workingDayID,
            int periodID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM FacultyAvailability
                    WHERE
                        FacultyID = @FacultyID
                        AND SubjectID = @SubjectID
                        AND DivisionID = @DivisionID
                        AND WorkingDayID = @WorkingDayID
                        AND PeriodID = @PeriodID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@FacultyID",
                        facultyID);

                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        subjectID);

                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);

                    cmd.Parameters.AddWithValue(
                        "@WorkingDayID",
                        workingDayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    return count > 0;
                }
            }
        }


        // =====================================================
        // LOAD TABLE
        // =====================================================

        private void LoadFacultyAvailability()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        fa.FacultyAvailabilityID,

                        f.FacultyName,

                        s.SubjectName,

                        d.DivisionName,

                        wd.DayName,

                        p.PeriodName,

                        CONVERT(
                            VARCHAR(5),
                            p.StartTime,
                            108
                        ) AS StartTime,

                        CONVERT(
                            VARCHAR(5),
                            p.EndTime,
                            108
                        ) AS EndTime,

                        fa.IsAvailable

                    FROM FacultyAvailability fa

                    INNER JOIN Faculty f
                        ON fa.FacultyID =
                           f.FacultyID

                    INNER JOIN Subjects s
                        ON fa.SubjectID =
                           s.SubjectID

                    INNER JOIN Divisions d
                        ON fa.DivisionID =
                           d.DivisionID

                    INNER JOIN WorkingDays wd
                        ON fa.WorkingDayID =
                           wd.WorkingDayID

                    INNER JOIN Periods p
                        ON fa.PeriodID =
                           p.PeriodID

                    ORDER BY
                        f.FacultyName,
                        wd.WorkingDayID,
                        p.PeriodNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    gvFacultyAvailability.DataSource =
                        dt;

                    gvFacultyAvailability.DataBind();
                }
            }
        }


        // =====================================================
        // DELETE
        // =====================================================

        protected void gvFacultyAvailability_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName ==
                "DeleteAvailability")
            {
                int availabilityID =
                    Convert.ToInt32(
                        e.CommandArgument);

                DeleteAvailability(
                    availabilityID);

                LoadFacultyAvailability();

                ShowMessage(
                    "Faculty availability deleted successfully.");
            }
        }


        private void DeleteAvailability(
            int availabilityID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    DELETE FROM FacultyAvailability
                    WHERE FacultyAvailabilityID =
                          @FacultyAvailabilityID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@FacultyAvailabilityID",
                        availabilityID);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }


        // =====================================================
        // RESET
        // =====================================================

        protected void btnReset_Click(
            object sender,
            EventArgs e)
        {
            ClearFields();
        }


        private void ClearFields()
        {
            if (ddlFaculty.Items.Count > 0)
                ddlFaculty.SelectedIndex = 0;

            if (ddlSubject.Items.Count > 0)
                ddlSubject.SelectedIndex = 0;

            if (ddlDivision.Items.Count > 0)
                ddlDivision.SelectedIndex = 0;

            if (ddlWorkingDay.Items.Count > 0)
                ddlWorkingDay.SelectedIndex = 0;

            if (ddlPeriod.Items.Count > 0)
                ddlPeriod.SelectedIndex = 0;

            ddlAvailability.SelectedValue = "1";
        }


        // =====================================================
        // MESSAGE
        // =====================================================

        private void ShowMessage(
            string message)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "FacultyAvailabilityMessage",
                "alert('" +
                message.Replace(
                    "'",
                    "\\'") +
                "');",
                true);
        }
    }
}