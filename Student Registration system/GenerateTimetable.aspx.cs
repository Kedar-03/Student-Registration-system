using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class GenerateTimetable : System.Web.UI.Page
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

                ddlDivision.Items.Clear();

                ddlDivision.Items.Add(
                    new ListItem(
                        "-- Select Division --",
                        ""));
            }
        }

        // =========================================================
        // ACADEMIC YEARS
        // =========================================================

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

                    ddlAcademicYear.DataSource = dt;
                    ddlAcademicYear.DataTextField =
                        "AcademicYear";
                    ddlAcademicYear.DataValueField =
                        "AcademicYearID";

                    ddlAcademicYear.DataBind();
                }
            }

            ddlAcademicYear.Items.Insert(
                0,
                new ListItem(
                    "-- Select Academic Year --",
                    ""));
        }

        // =========================================================
        // INSTITUTES
        // =========================================================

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

                    ddlInstitute.DataSource = dt;
                    ddlInstitute.DataTextField =
                        "InstituteName";
                    ddlInstitute.DataValueField =
                        "InstituteID";

                    ddlInstitute.DataBind();
                }
            }

            ddlInstitute.Items.Insert(
                0,
                new ListItem(
                    "-- Select Institute --",
                    ""));
        }

        // =========================================================
        // DIVISIONS
        // =========================================================

        private void LoadDivisions()
        {
            ddlDivision.Items.Clear();

            ddlDivision.Items.Add(
                new ListItem(
                    "-- Select Division --",
                    ""));

            if (string.IsNullOrWhiteSpace(
                ddlAcademicYear.SelectedValue))
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(
                ddlInstitute.SelectedValue))
            {
                return;
            }

            int academicYearID =
                Convert.ToInt32(
                    ddlAcademicYear.SelectedValue);

            int instituteID =
                Convert.ToInt32(
                    ddlInstitute.SelectedValue);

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
                    WHERE
                        AcademicYearID = @AcademicYearID
                        AND InstituteID = @InstituteID
                        AND IsActive = 1
                    ORDER BY
                        Course,
                        Semester,
                        DivisionName";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@AcademicYearID",
                        academicYearID);

                    cmd.Parameters.AddWithValue(
                        "@InstituteID",
                        instituteID);

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);

                        foreach (DataRow row in dt.Rows)
                        {
                            string text =
                                row["DivisionName"].ToString()
                                + " - "
                                + row["Course"].ToString()
                                + " - Sem "
                                + row["Semester"].ToString();

                            ddlDivision.Items.Add(
                                new ListItem(
                                    text,
                                    row["DivisionID"].ToString()));
                        }
                    }
                }
            }
        }

        // =========================================================
        // ACADEMIC YEAR CHANGED
        // =========================================================

        protected void ddlAcademicYear_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadDivisions();
            ClearDivisionInformation();
        }

        // =========================================================
        // INSTITUTE CHANGED
        // =========================================================

        protected void ddlInstitute_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadDivisions();
            ClearDivisionInformation();
        }

        // =========================================================
        // GENERATE TIMETABLE
        // =========================================================

        protected void btnGenerate_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlAcademicYear.SelectedValue))
            {
                ShowMessage(
                    "Please select an academic year.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                ddlInstitute.SelectedValue))
            {
                ShowMessage(
                    "Please select an institute.");

                return;
            }

            if (string.IsNullOrWhiteSpace(
                ddlDivision.SelectedValue))
            {
                ShowMessage(
                    "Please select a division.");

                return;
            }

            int academicYearID =
                Convert.ToInt32(
                    ddlAcademicYear.SelectedValue);

            int instituteID =
                Convert.ToInt32(
                    ddlInstitute.SelectedValue);

            int divisionID =
                Convert.ToInt32(
                    ddlDivision.SelectedValue);

            DataTable division =
                GetDivision(divisionID);

            if (division.Rows.Count == 0)
            {
                ShowMessage(
                    "Selected division could not be found.");

                return;
            }

            DataTable subjects =
                GetDivisionSubjects(divisionID);

            if (subjects.Rows.Count == 0)
            {
                ShowMessage(
                    "No active subjects were found for this division.");

                return;
            }

            int classStrength =
                Convert.ToInt32(
                    division.Rows[0]["ClassStrength"]);

            List<TimetableEntry> generatedEntries =
                new List<TimetableEntry>();

            List<string> conflicts =
                new List<string>();

            bool success =
                GenerateSchedule(
                    academicYearID,
                    instituteID,
                    divisionID,
                    classStrength,
                    subjects,
                    generatedEntries,
                    conflicts);

            if (!success)
            {
                pnlResult.Visible = true;

                DisplayConflicts(
                    generatedEntries,
                    conflicts);

                return;
            }

            SaveGeneratedTimetable(
                academicYearID,
                instituteID,
                divisionID,
                generatedEntries);

            DisplayGeneratedTimetable(
                generatedEntries);

            ShowMessage(
                "Timetable generated successfully.");
        }

        // =========================================================
        // GET DIVISION
        // =========================================================

        private DataTable GetDivision(
            int divisionID)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        DivisionID,
                        AcademicYearID,
                        InstituteID,
                        Course,
                        Semester,
                        DivisionName,
                        ClassStrength
                    FROM Divisions
                    WHERE
                        DivisionID = @DivisionID
                        AND IsActive = 1";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            if (dt.Rows.Count > 0)
            {
                lblCourse.Text =
                    dt.Rows[0]["Course"].ToString();

                lblSemester.Text =
                    dt.Rows[0]["Semester"].ToString();

                lblClassStrength.Text =
                    dt.Rows[0]["ClassStrength"].ToString();
            }

            return dt;
        }

        // =========================================================
        // GET SUBJECTS
        // =========================================================

        private DataTable GetDivisionSubjects(
            int divisionID)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        s.SubjectID,
                        s.SubjectCode,
                        s.SubjectName,
                        s.Course,
                        s.Semester,
                        s.SubjectType,
                        s.WeeklyHours,
                        s.RequiresLab
                    FROM Subjects s
                    INNER JOIN Divisions d
                        ON s.Course = d.Course
                        AND s.Semester = d.Semester
                    WHERE
                        d.DivisionID = @DivisionID
                        AND s.IsActive = 1
                    ORDER BY
                        s.WeeklyHours DESC,
                        s.SubjectName";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // =========================================================
        // MAIN GENERATION ENGINE
        // =========================================================

        private bool GenerateSchedule(
            int academicYearID,
            int instituteID,
            int divisionID,
            int classStrength,
            DataTable subjects,
            List<TimetableEntry> entries,
            List<string> conflicts)
        {
            DataTable slots =
                GetWorkingSlots();

            if (slots.Rows.Count == 0)
            {
                conflicts.Add(
                    "No working periods are configured.");

                return false;
            }

            HashSet<string> facultySlots =
                new HashSet<string>();

            HashSet<string> roomSlots =
                new HashSet<string>();

            HashSet<string> divisionSlots =
                new HashSet<string>();

            foreach (DataRow subjectRow in subjects.Rows)
            {
                int subjectID =
                    Convert.ToInt32(
                        subjectRow["SubjectID"]);

                string subjectName =
                    subjectRow["SubjectName"].ToString();

                int weeklyHours =
                    Convert.ToInt32(
                        subjectRow["WeeklyHours"]);

                bool requiresLab =
                    Convert.ToBoolean(
                        subjectRow["RequiresLab"]);

                if (weeklyHours <= 0)
                {
                    continue;
                }

                DataTable facultyOptions =
                    GetFacultyOptions(
                        subjectID,
                        divisionID);

                if (facultyOptions.Rows.Count == 0)
                {
                    conflicts.Add(
                        subjectName +
                        ": No faculty is assigned to this subject and division.");

                    continue;
                }

                int scheduledHours = 0;

                foreach (DataRow facultyRow
                    in facultyOptions.Rows)
                {
                    if (scheduledHours >= weeklyHours)
                    {
                        break;
                    }

                    int facultyID =
                        Convert.ToInt32(
                            facultyRow["FacultyID"]);

                    foreach (DataRow slot
                        in slots.Rows)
                    {
                        if (scheduledHours >= weeklyHours)
                        {
                            break;
                        }

                        int workingDayID =
                            Convert.ToInt32(
                                slot["WorkingDayID"]);

                        int periodID =
                            Convert.ToInt32(
                                slot["PeriodID"]);

                        string divisionKey =
                            divisionID
                            + "_" +
                            workingDayID
                            + "_" +
                            periodID;

                        if (divisionSlots.Contains(
                            divisionKey))
                        {
                            continue;
                        }

                        string facultyKey =
                            facultyID
                            + "_" +
                            workingDayID
                            + "_" +
                            periodID;

                        if (facultySlots.Contains(
                            facultyKey))
                        {
                            continue;
                        }

                        if (!IsFacultyAvailable(
                            facultyID,
                            subjectID,
                            divisionID,
                            workingDayID,
                            periodID))
                        {
                            continue;
                        }

                        DataRow room =
                            FindAvailableRoom(
                                workingDayID,
                                periodID,
                                classStrength,
                                requiresLab,
                                roomSlots);

                        if (room == null)
                        {
                            continue;
                        }

                        int roomID =
                            Convert.ToInt32(
                                room["RoomID"]);

                        string roomKey =
                            roomID
                            + "_" +
                            workingDayID
                            + "_" +
                            periodID;

                        if (roomSlots.Contains(
                            roomKey))
                        {
                            continue;
                        }

                        TimetableEntry entry =
                            new TimetableEntry();

                        entry.AcademicYearID =
                            academicYearID;

                        entry.InstituteID =
                            instituteID;

                        entry.DivisionID =
                            divisionID;

                        entry.SubjectID =
                            subjectID;

                        entry.SubjectName =
                            subjectName;

                        entry.FacultyID =
                            facultyID;

                        entry.FacultyName =
                            facultyRow["FacultyName"]
                            .ToString();

                        entry.RoomID =
                            roomID;

                        entry.RoomNumber =
                            room["RoomNumber"]
                            .ToString();

                        entry.WorkingDayID =
                            workingDayID;

                        entry.DayName =
                            slot["DayName"]
                            .ToString();

                        entry.PeriodID =
                            periodID;

                        entry.PeriodName =
                            slot["PeriodName"]
                            .ToString();

                        entry.StartTime =
                            slot["StartTime"]
                            .ToString();

                        entry.EndTime =
                            slot["EndTime"]
                            .ToString();

                        entries.Add(entry);

                        divisionSlots.Add(
                            divisionKey);

                        facultySlots.Add(
                            facultyKey);

                        roomSlots.Add(
                            roomKey);

                        scheduledHours++;
                    }
                }

                if (scheduledHours < weeklyHours)
                {
                    conflicts.Add(
                        subjectName +
                        ": Required " +
                        weeklyHours +
                        " hour(s), but only " +
                        scheduledHours +
                        " hour(s) could be scheduled.");
                }
            }

            return conflicts.Count == 0;
        }

        // =========================================================
        // GET WORKING SLOTS
        // =========================================================

        private DataTable GetWorkingSlots()
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        wd.WorkingDayID,
                        wd.DayName,
                        p.PeriodID,
                        p.PeriodName,
                        p.StartTime,
                        p.EndTime
                    FROM WorkingDays wd
                    CROSS JOIN Periods p
                    WHERE
                        wd.IsWorkingDay = 1
                        AND p.IsActive = 1
                        AND p.IsBreak = 0
                    ORDER BY
                        wd.WorkingDayID,
                        p.PeriodNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }

            return dt;
        }

        // =========================================================
        // GET FACULTY
        // =========================================================

        private DataTable GetFacultyOptions(
            int subjectID,
            int divisionID)
        {
            DataTable dt =
                new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT DISTINCT
                        f.FacultyID,
                        f.FacultyName
                    FROM FacultyAvailability fa
                    INNER JOIN Faculty f
                        ON fa.FacultyID = f.FacultyID
                    WHERE
                        fa.SubjectID = @SubjectID
                        AND fa.DivisionID = @DivisionID
                        AND fa.IsAvailable = 1
                        AND f.IsActive = 1
                    ORDER BY
                        f.FacultyName";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        subjectID);

                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }

        // =========================================================
        // CHECK FACULTY AVAILABILITY
        // =========================================================

        private bool IsFacultyAvailable(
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
                        AND PeriodID = @PeriodID
                        AND IsAvailable = 1";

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

        // =========================================================
        // FIND AVAILABLE ROOM
        // =========================================================

        private DataRow FindAvailableRoom(
            int workingDayID,
            int periodID,
            int classStrength,
            bool requiresLab,
            HashSet<string> usedRooms)
        {
            DataTable rooms =
                new DataTable();

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        r.RoomID,
                        r.RoomNumber,
                        r.RoomType,
                        r.Capacity,
                        r.Building
                    FROM Rooms r
                    INNER JOIN RoomAvailability ra
                        ON r.RoomID = ra.RoomID
                    WHERE
                        r.IsActive = 1
                        AND ra.WorkingDayID = @WorkingDayID
                        AND ra.PeriodID = @PeriodID
                        AND ra.IsAvailable = 1
                        AND r.Capacity >= @ClassStrength";

                if (requiresLab)
                {
                    query += @"
                        AND
                        (
                            r.RoomType LIKE '%Lab%'
                            OR r.RoomType LIKE '%Laboratory%'
                        )";
                }

                query += @"
                    ORDER BY
                        r.Capacity ASC,
                        r.RoomNumber";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@WorkingDayID",
                        workingDayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    cmd.Parameters.AddWithValue(
                        "@ClassStrength",
                        classStrength);

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        da.Fill(rooms);
                    }
                }
            }

            foreach (DataRow room in rooms.Rows)
            {
                int roomID =
                    Convert.ToInt32(
                        room["RoomID"]);

                string key =
                    roomID
                    + "_"
                    + workingDayID
                    + "_"
                    + periodID;

                if (!usedRooms.Contains(key))
                {
                    return room;
                }
            }

            return null;
        }

        // =========================================================
        // SAVE GENERATED TIMETABLE
        // =========================================================

        private void SaveGeneratedTimetable(
            int academicYearID,
            int instituteID,
            int divisionID,
            List<TimetableEntry> entries)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                con.Open();

                SqlTransaction transaction =
                    con.BeginTransaction();

                try
                {
                    // Remove previous timetable
                    string deleteQuery = @"
                        DELETE FROM Timetable
                        WHERE DivisionID = @DivisionID";

                    using (SqlCommand deleteCmd =
                        new SqlCommand(
                            deleteQuery,
                            con,
                            transaction))
                    {
                        deleteCmd.Parameters.AddWithValue(
                            "@DivisionID",
                            divisionID);

                        deleteCmd.ExecuteNonQuery();
                    }

                    foreach (TimetableEntry entry
                        in entries)
                    {
                        string insertQuery = @"
                            INSERT INTO Timetable
                            (
                                AcademicYearID,
                                InstituteID,
                                DivisionID,
                                SubjectID,
                                FacultyID,
                                RoomID,
                                WorkingDayID,
                                PeriodID
                            )
                            VALUES
                            (
                                @AcademicYearID,
                                @InstituteID,
                                @DivisionID,
                                @SubjectID,
                                @FacultyID,
                                @RoomID,
                                @WorkingDayID,
                                @PeriodID
                            )";

                        using (SqlCommand cmd =
                            new SqlCommand(
                                insertQuery,
                                con,
                                transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@AcademicYearID",
                                academicYearID);

                            cmd.Parameters.AddWithValue(
                                "@InstituteID",
                                instituteID);

                            cmd.Parameters.AddWithValue(
                                "@DivisionID",
                                divisionID);

                            cmd.Parameters.AddWithValue(
                                "@SubjectID",
                                entry.SubjectID);

                            cmd.Parameters.AddWithValue(
                                "@FacultyID",
                                entry.FacultyID);

                            cmd.Parameters.AddWithValue(
                                "@RoomID",
                                entry.RoomID);

                            cmd.Parameters.AddWithValue(
                                "@WorkingDayID",
                                entry.WorkingDayID);

                            cmd.Parameters.AddWithValue(
                                "@PeriodID",
                                entry.PeriodID);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();

                    throw;
                }
            }
        }

        // =========================================================
        // DISPLAY GENERATED TIMETABLE
        // =========================================================

        private void DisplayGeneratedTimetable(
            List<TimetableEntry> entries)
        {
            DataTable dt =
                new DataTable();

            dt.Columns.Add("Day");
            dt.Columns.Add("Period");
            dt.Columns.Add("Time");
            dt.Columns.Add("Subject");
            dt.Columns.Add("Faculty");
            dt.Columns.Add("Room");

            foreach (TimetableEntry entry
                in entries)
            {
                DataRow row =
                    dt.NewRow();

                row["Day"] =
                    entry.DayName;

                row["Period"] =
                    entry.PeriodName;

                row["Time"] =
                    entry.StartTime
                    + " - "
                    + entry.EndTime;

                row["Subject"] =
                    entry.SubjectName;

                row["Faculty"] =
                    entry.FacultyName;

                row["Room"] =
                    entry.RoomNumber;

                dt.Rows.Add(row);
            }

            gvGeneratedTimetable.DataSource =
                dt;

            gvGeneratedTimetable.DataBind();

            pnlResult.Visible = true;
        }

        // =========================================================
        // DISPLAY CONFLICTS
        // =========================================================

        private void DisplayConflicts(
            List<TimetableEntry> entries,
            List<string> conflicts)
        {
            DataTable dt =
                new DataTable();

            dt.Columns.Add("Status");
            dt.Columns.Add("Details");

            foreach (TimetableEntry entry
                in entries)
            {
                DataRow row =
                    dt.NewRow();

                row["Status"] =
                    "Scheduled";

                row["Details"] =
                    entry.DayName
                    + " | "
                    + entry.PeriodName
                    + " | "
                    + entry.SubjectName
                    + " | "
                    + entry.FacultyName
                    + " | "
                    + entry.RoomNumber;

                dt.Rows.Add(row);
            }

            foreach (string conflict
                in conflicts)
            {
                DataRow row =
                    dt.NewRow();

                row["Status"] =
                    "Conflict";

                row["Details"] =
                    conflict;

                dt.Rows.Add(row);
            }

            gvGeneratedTimetable.DataSource =
                dt;

            gvGeneratedTimetable.DataBind();

            pnlResult.Visible = true;

            ShowMessage(
                "Timetable could not be completely generated. " +
                "Please review the conflicts shown below.");
        }

        // =========================================================
        // RESET
        // =========================================================

        protected void btnReset_Click(
            object sender,
            EventArgs e)
        {
            ddlAcademicYear.SelectedIndex = 0;

            ddlInstitute.SelectedIndex = 0;

            ddlDivision.Items.Clear();

            ddlDivision.Items.Add(
                new ListItem(
                    "-- Select Division --",
                    ""));

            ClearDivisionInformation();

            pnlResult.Visible = false;
        }

        // =========================================================
        // CLEAR INFORMATION
        // =========================================================

        private void ClearDivisionInformation()
        {
            lblCourse.Text =
                "Not selected";

            lblSemester.Text =
                "Not selected";

            lblClassStrength.Text =
                "Not selected";
        }

        // =========================================================
        // MESSAGE
        // =========================================================

        private void ShowMessage(
            string message)
        {
            string safeMessage =
                message
                .Replace("\\", "\\\\")
                .Replace("'", "\\'")
                .Replace("\r", "")
                .Replace("\n", "\\n");

            ClientScript.RegisterStartupScript(
                this.GetType(),
                "TimetableMessage",
                "alert('" +
                safeMessage +
                "');",
                true);
        }

        // =========================================================
        // TIMETABLE ENTRY CLASS
        // =========================================================

        private class TimetableEntry
        {
            public int AcademicYearID { get; set; }
            public int InstituteID { get; set; }
            public int DivisionID { get; set; }

            public int SubjectID { get; set; }
            public string SubjectName { get; set; }

            public int FacultyID { get; set; }
            public string FacultyName { get; set; }

            public int RoomID { get; set; }
            public string RoomNumber { get; set; }

            public int WorkingDayID { get; set; }
            public string DayName { get; set; }

            public int PeriodID { get; set; }
            public string PeriodName { get; set; }

            public string StartTime { get; set; }
            public string EndTime { get; set; }
        }
    }
}