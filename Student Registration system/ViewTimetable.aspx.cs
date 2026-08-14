using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class ViewTimetable : System.Web.UI.Page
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


        // =========================================================
        // PAGE LOAD
        // =========================================================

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


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        DivisionID,
                        DivisionName,
                        Course,
                        Semester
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
                        ddlAcademicYear.SelectedValue);

                    cmd.Parameters.AddWithValue(
                        "@InstituteID",
                        ddlInstitute.SelectedValue);


                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);


                        foreach (DataRow row in dt.Rows)
                        {
                            ddlDivision.Items.Add(
                                new ListItem(
                                    row["DivisionName"]
                                    + " - "
                                    + row["Course"]
                                    + " - Sem "
                                    + row["Semester"],
                                    row["DivisionID"]
                                    .ToString()));
                        }
                    }
                }
            }
        }


        protected void ddlAcademicYear_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadDivisions();
        }


        protected void ddlInstitute_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadDivisions();
        }


        // =========================================================
        // VIEW TIMETABLE
        // =========================================================

        protected void btnView_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlDivision.SelectedValue))
            {
                ShowMessage(
                    "Please select a division.");

                return;
            }


            int divisionID =
                Convert.ToInt32(
                    ddlDivision.SelectedValue);


            LoadEditControls(divisionID);

            BuildTimetableGrid(divisionID);


            /*
             * IMPORTANT:
             *
             * pnlEdit must remain rendered.
             * JavaScript needs the panel in the HTML.
             *
             * We hide it using CSS instead of
             * Visible = false.
             */

            pnlTimetable.Visible = true;

            pnlEdit.Visible = true;

            pnlEdit.Style["display"] = "none";

            hdnTimetableID.Value = "";

            lblEditMessage.Text = "";
        }


        // =========================================================
        // BUILD WEEKLY GRID
        // =========================================================

        private void BuildTimetableGrid(
            int divisionID)
        {
            tblTimetable.Rows.Clear();


            DataTable days =
                GetWorkingDays();

            DataTable periods =
                GetPeriods();

            DataTable timetable =
                GetTimetable(divisionID);


            // -----------------------------------------------------
            // HEADER
            // -----------------------------------------------------

            TableHeaderRow header =
                new TableHeaderRow();


            TableHeaderCell firstHeader =
                new TableHeaderCell();

            firstHeader.Text =
                "Period / Time";


            header.Cells.Add(
                firstHeader);


            foreach (DataRow day in days.Rows)
            {
                TableHeaderCell cell =
                    new TableHeaderCell();

                cell.Text =
                    day["DayName"].ToString();

                header.Cells.Add(cell);
            }


            tblTimetable.Rows.Add(header);


            // -----------------------------------------------------
            // PERIOD ROWS
            // -----------------------------------------------------

            foreach (DataRow period in periods.Rows)
            {
                TableRow row =
                    new TableRow();


                TableCell periodCell =
                    new TableCell();

                periodCell.CssClass =
                    "period-cell";


                string periodName =
                    period["PeriodName"]
                    .ToString();

                string start =
                    period["StartTime"]
                    .ToString();

                string end =
                    period["EndTime"]
                    .ToString();


                periodCell.Text =
                    "<span class='period-name'>"
                    + periodName
                    + "</span>"
                    + "<span class='period-time'>"
                    + start
                    + " - "
                    + end
                    + "</span>";


                row.Cells.Add(
                    periodCell);


                foreach (DataRow day
                    in days.Rows)
                {
                    TableCell cell =
                        new TableCell();


                    int dayID =
                        Convert.ToInt32(
                            day["WorkingDayID"]);

                    int periodID =
                        Convert.ToInt32(
                            period["PeriodID"]);


                    // -------------------------------------------------
                    // BREAK
                    // -------------------------------------------------

                    if (Convert.ToBoolean(
                        period["IsBreak"]))
                    {
                        cell.CssClass =
                            "break-slot";

                        cell.Text =
                            string.IsNullOrWhiteSpace(
                                period["BreakName"]
                                .ToString())
                            ? "BREAK"
                            : period["BreakName"]
                                .ToString();

                        row.Cells.Add(cell);

                        continue;
                    }


                    // -------------------------------------------------
                    // FIND TIMETABLE ENTRY
                    // -------------------------------------------------

                    DataRow[] matches =
                        timetable.Select(
                            "WorkingDayID = "
                            + dayID
                            + " AND PeriodID = "
                            + periodID);


                    if (matches.Length == 0)
                    {
                        cell.Text =
                            "<div class='empty-slot'>"
                            + "Free"
                            + "</div>";
                    }
                    else
                    {
                        DataRow item =
                            matches[0];


                        string timetableID =
                            item["TimetableID"]
                            .ToString();


                        string subjectName =
                            Server.HtmlEncode(
                                item["SubjectName"]
                                .ToString());


                        string facultyName =
                            Server.HtmlEncode(
                                item["FacultyName"]
                                .ToString());


                        string roomNumber =
                            Server.HtmlEncode(
                                item["RoomNumber"]
                                .ToString());


                        string text =
                            "<div class='subject-box'>"

                            + "<div class='subject-name'>"
                            + subjectName
                            + "</div>"

                            + "<div class='subject-detail'>"
                            + "Faculty: "
                            + facultyName
                            + "<br/>"
                            + "Room: "
                            + roomNumber
                            + "</div>"

                            + "<button type='button' "
                            + "class='edit-button' "
                            + "onclick=\"openEdit('"
                            + timetableID
                            + "')\">"
                            + "Edit"
                            + "</button>"

                            + "</div>";


                        cell.Text = text;
                    }


                    row.Cells.Add(cell);
                }


                tblTimetable.Rows.Add(row);
            }
        }


        // =========================================================
        // GET DAYS
        // =========================================================

        private DataTable GetWorkingDays()
        {
            DataTable dt =
                new DataTable();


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
                    new SqlDataAdapter(
                        query,
                        con))
                {
                    da.Fill(dt);
                }
            }


            return dt;
        }


        // =========================================================
        // GET PERIODS
        // =========================================================

        private DataTable GetPeriods()
        {
            DataTable dt =
                new DataTable();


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
                        IsBreak,
                        BreakName
                    FROM Periods
                    WHERE IsActive = 1
                    ORDER BY PeriodNumber";


                using (SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        con))
                {
                    da.Fill(dt);
                }
            }


            return dt;
        }


        // =========================================================
        // GET TIMETABLE
        // =========================================================

        private DataTable GetTimetable(
            int divisionID)
        {
            DataTable dt =
                new DataTable();


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        t.TimetableID,
                        t.WorkingDayID,
                        t.PeriodID,
                        t.SubjectID,
                        t.FacultyID,
                        t.RoomID,
                        s.SubjectName,
                        f.FacultyName,
                        r.RoomNumber
                    FROM Timetable t

                    INNER JOIN Subjects s
                        ON t.SubjectID = s.SubjectID

                    INNER JOIN Faculty f
                        ON t.FacultyID = f.FacultyID

                    INNER JOIN Rooms r
                        ON t.RoomID = r.RoomID

                    WHERE
                        t.DivisionID = @DivisionID

                    ORDER BY
                        t.WorkingDayID,
                        t.PeriodID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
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
        // EDIT CONTROLS
        // =========================================================

        private void LoadEditControls(
            int divisionID)
        {
            LoadEditSubjects(
                divisionID);

            LoadEditFaculty();

            LoadEditDays();

            LoadEditPeriods();

            LoadEditRooms();
        }


        // =========================================================
        // EDIT SUBJECTS
        // =========================================================

        private void LoadEditSubjects(
            int divisionID)
        {
            ddlEditSubject.Items.Clear();


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT DISTINCT
                        s.SubjectID,
                        s.SubjectName
                    FROM Subjects s

                    INNER JOIN Divisions d
                        ON s.Course = d.Course
                        AND s.Semester = d.Semester

                    WHERE
                        d.DivisionID = @DivisionID
                        AND s.IsActive = 1

                    ORDER BY
                        s.SubjectName";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);


                    using (SqlDataAdapter da =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt =
                            new DataTable();

                        da.Fill(dt);


                        ddlEditSubject.DataSource =
                            dt;

                        ddlEditSubject.DataTextField =
                            "SubjectName";

                        ddlEditSubject.DataValueField =
                            "SubjectID";

                        ddlEditSubject.DataBind();
                    }
                }
            }
        }


        // =========================================================
        // EDIT FACULTY
        // =========================================================

        private void LoadEditFaculty()
        {
            ddlEditFaculty.Items.Clear();


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        FacultyID,
                        FacultyName
                    FROM Faculty
                    WHERE IsActive = 1
                    ORDER BY FacultyName";


                using (SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        con))
                {
                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);


                    ddlEditFaculty.DataSource =
                        dt;

                    ddlEditFaculty.DataTextField =
                        "FacultyName";

                    ddlEditFaculty.DataValueField =
                        "FacultyID";

                    ddlEditFaculty.DataBind();
                }
            }
        }


        // =========================================================
        // EDIT DAYS
        // =========================================================

        private void LoadEditDays()
        {
            ddlEditDay.Items.Clear();


            DataTable dt =
                GetWorkingDays();


            ddlEditDay.DataSource =
                dt;

            ddlEditDay.DataTextField =
                "DayName";

            ddlEditDay.DataValueField =
                "WorkingDayID";

            ddlEditDay.DataBind();
        }


        // =========================================================
        // EDIT PERIODS
        // =========================================================

        private void LoadEditPeriods()
        {
            ddlEditPeriod.Items.Clear();


            DataTable dt =
                GetPeriods();


            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToBoolean(
                    row["IsBreak"]))
                {
                    continue;
                }


                ddlEditPeriod.Items.Add(
                    new ListItem(
                        row["PeriodName"].ToString(),
                        row["PeriodID"].ToString()));
            }
        }


        // =========================================================
        // EDIT ROOMS
        // =========================================================

        private void LoadEditRooms()
        {
            ddlEditRoom.Items.Clear();


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        RoomID,
                        RoomNumber
                    FROM Rooms
                    WHERE IsActive = 1
                    ORDER BY RoomNumber";


                using (SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        con))
                {
                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);


                    ddlEditRoom.DataSource =
                        dt;

                    ddlEditRoom.DataTextField =
                        "RoomNumber";

                    ddlEditRoom.DataValueField =
                        "RoomID";

                    ddlEditRoom.DataBind();
                }
            }
        }


        // =========================================================
        // GET CURRENT TIMETABLE ENTRY
        // =========================================================

        private DataTable GetTimetableEntry(
            int timetableID)
        {
            DataTable dt =
                new DataTable();


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        TimetableID,
                        DivisionID,
                        SubjectID,
                        FacultyID,
                        RoomID,
                        WorkingDayID,
                        PeriodID
                    FROM Timetable
                    WHERE TimetableID = @TimetableID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@TimetableID",
                        timetableID);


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
        // OPEN EDIT ENTRY
        // =========================================================

        private void LoadSelectedTimetableEntry(
            int timetableID)
        {
            DataTable dt =
                GetTimetableEntry(timetableID);


            if (dt.Rows.Count == 0)
            {
                ShowMessage(
                    "The selected timetable entry could not be found.");

                return;
            }


            DataRow row =
                dt.Rows[0];


            /*
             * Select the current values in all dropdowns.
             */

            SetDropDownValue(
                ddlEditSubject,
                row["SubjectID"].ToString());


            SetDropDownValue(
                ddlEditFaculty,
                row["FacultyID"].ToString());


            SetDropDownValue(
                ddlEditDay,
                row["WorkingDayID"].ToString());


            SetDropDownValue(
                ddlEditPeriod,
                row["PeriodID"].ToString());


            SetDropDownValue(
                ddlEditRoom,
                row["RoomID"].ToString());


            /*
             * Store selected timetable ID.
             */

            hdnTimetableID.Value =
                timetableID.ToString();


            /*
             * Keep panel rendered.
             */

            pnlTimetable.Visible = true;

            pnlEdit.Visible = true;

            pnlEdit.Style["display"] = "block";
        }


        // =========================================================
        // DROPDOWN VALUE HELPER
        // =========================================================

        private void SetDropDownValue(
            DropDownList dropdown,
            string value)
        {
            ListItem item =
                dropdown.Items.FindByValue(value);


            if (item != null)
            {
                dropdown.ClearSelection();

                item.Selected = true;
            }
        }


        // =========================================================
        // SAVE EDIT
        // =========================================================

        protected void btnSaveEdit_Click(
            object sender,
            EventArgs e)
        {
            lblEditMessage.Text = "";


            /*
             * IMPORTANT:
             *
             * Read TimetableID from HiddenField.
             *
             * Do NOT use ViewState["EditingTimetableID"].
             */

            string timetableIDValue =
                hdnTimetableID.Value;


            if (string.IsNullOrWhiteSpace(
                timetableIDValue))
            {
                ShowMessage(
                    "Please select a timetable entry to edit.");

                return;
            }


            int timetableID;


            if (!int.TryParse(
                timetableIDValue,
                out timetableID))
            {
                ShowMessage(
                    "Invalid timetable entry selected.");

                return;
            }


            /*
             * Validate dropdown selections.
             */

            if (string.IsNullOrWhiteSpace(
                ddlEditSubject.SelectedValue))
            {
                ShowEditError(
                    "Please select a subject.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlEditFaculty.SelectedValue))
            {
                ShowEditError(
                    "Please select a faculty member.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlEditDay.SelectedValue))
            {
                ShowEditError(
                    "Please select a working day.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlEditPeriod.SelectedValue))
            {
                ShowEditError(
                    "Please select a period.");

                return;
            }


            if (string.IsNullOrWhiteSpace(
                ddlEditRoom.SelectedValue))
            {
                ShowEditError(
                    "Please select a room.");

                return;
            }


            int subjectID =
                Convert.ToInt32(
                    ddlEditSubject.SelectedValue);


            int facultyID =
                Convert.ToInt32(
                    ddlEditFaculty.SelectedValue);


            int dayID =
                Convert.ToInt32(
                    ddlEditDay.SelectedValue);


            int periodID =
                Convert.ToInt32(
                    ddlEditPeriod.SelectedValue);


            int roomID =
                Convert.ToInt32(
                    ddlEditRoom.SelectedValue);


            int divisionID =
                GetTimetableDivision(
                    timetableID);


            /*
             * Validate all timetable constraints.
             */

            string conflict =
                ValidateEdit(
                    timetableID,
                    divisionID,
                    subjectID,
                    facultyID,
                    roomID,
                    dayID,
                    periodID);


            if (!string.IsNullOrEmpty(
                conflict))
            {
                ShowEditError(
                    "❌ " + conflict);

                return;
            }


            /*
             * Update database.
             */

            UpdateTimetable(
                timetableID,
                subjectID,
                facultyID,
                roomID,
                dayID,
                periodID);


            /*
             * Success.
             */

            ShowEditSuccess(
                "✓ Timetable updated successfully.");


            /*
             * Refresh timetable grid.
             */

            BuildTimetableGrid(
                divisionID);


            /*
             * Keep edit panel visible.
             */

            pnlTimetable.Visible = true;

            pnlEdit.Visible = true;

            pnlEdit.Style["display"] = "block";
        }


        // =========================================================
        // VALIDATE EDIT
        // =========================================================

        private string ValidateEdit(
            int timetableID,
            int divisionID,
            int subjectID,
            int facultyID,
            int roomID,
            int dayID,
            int periodID)
        {
            // -----------------------------------------------------
            // BREAK CHECK
            // -----------------------------------------------------

            if (IsBreakPeriod(periodID))
            {
                return
                    "The selected period is a break period.";
            }


            // -----------------------------------------------------
            // FACULTY AVAILABILITY
            // -----------------------------------------------------

            if (!FacultyAvailable(
                facultyID,
                subjectID,
                divisionID,
                dayID,
                periodID))
            {
                return
                    "Faculty is not available for this subject, division, day and period.";
            }


            // -----------------------------------------------------
            // ROOM AVAILABILITY
            // -----------------------------------------------------

            if (!RoomAvailable(
                roomID,
                dayID,
                periodID))
            {
                return
                    "The selected room is not available during this period.";
            }


            // -----------------------------------------------------
            // ROOM CAPACITY
            // -----------------------------------------------------

            int classStrength =
                GetClassStrength(
                    divisionID);


            int capacity =
                GetRoomCapacity(
                    roomID);


            if (capacity < classStrength)
            {
                return
                    "Capacity conflict: class strength is "
                    + classStrength
                    + " but room capacity is "
                    + capacity
                    + ".";
            }


            // -----------------------------------------------------
            // LAB REQUIREMENT
            // -----------------------------------------------------

            if (SubjectRequiresLab(
                subjectID))
            {
                string roomType =
                    GetRoomType(
                        roomID);


                if (roomType.IndexOf(
                    "Lab",
                    StringComparison.OrdinalIgnoreCase)
                    < 0)
                {
                    return
                        "Lab conflict: this subject requires a laboratory.";
                }
            }


            // -----------------------------------------------------
            // DIVISION CONFLICT
            // -----------------------------------------------------

            if (ExistsConflict(
                "DivisionID",
                divisionID,
                timetableID,
                dayID,
                periodID))
            {
                return
                    "Class conflict: this division already has another subject in this period.";
            }


            // -----------------------------------------------------
            // FACULTY CONFLICT
            // -----------------------------------------------------

            if (ExistsConflict(
                "FacultyID",
                facultyID,
                timetableID,
                dayID,
                periodID))
            {
                return
                    "Faculty conflict: this faculty member is already assigned in this period.";
            }


            // -----------------------------------------------------
            // ROOM CONFLICT
            // -----------------------------------------------------

            if (ExistsConflict(
                "RoomID",
                roomID,
                timetableID,
                dayID,
                periodID))
            {
                return
                    "Room conflict: this room is already occupied in this period.";
            }


            return "";
        }


        // =========================================================
        // BREAK CHECK
        // =========================================================

        private bool IsBreakPeriod(
            int periodID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT IsBreak FROM Periods WHERE PeriodID=@PeriodID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);


                    con.Open();


                    object result =
                        cmd.ExecuteScalar();


                    return result != null
                        && Convert.ToBoolean(result);
                }
            }
        }


        // =========================================================
        // FACULTY AVAILABILITY
        // =========================================================

        private bool FacultyAvailable(
            int facultyID,
            int subjectID,
            int divisionID,
            int dayID,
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
                        AND WorkingDayID = @DayID
                        AND PeriodID = @PeriodID
                        AND IsAvailable = 1";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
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
                        "@DayID",
                        dayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);


                    con.Open();


                    return Convert.ToInt32(
                        cmd.ExecuteScalar()) > 0;
                }
            }
        }


        // =========================================================
        // ROOM AVAILABILITY
        // =========================================================

        private bool RoomAvailable(
            int roomID,
            int dayID,
            int periodID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM RoomAvailability
                    WHERE
                        RoomID = @RoomID
                        AND WorkingDayID = @DayID
                        AND PeriodID = @PeriodID
                        AND IsAvailable = 1";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);

                    cmd.Parameters.AddWithValue(
                        "@DayID",
                        dayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);


                    con.Open();


                    return Convert.ToInt32(
                        cmd.ExecuteScalar()) > 0;
                }
            }
        }


        // =========================================================
        // CLASS STRENGTH
        // =========================================================

        private int GetClassStrength(
            int divisionID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT ClassStrength FROM Divisions WHERE DivisionID=@DivisionID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@DivisionID",
                        divisionID);


                    con.Open();


                    object result =
                        cmd.ExecuteScalar();


                    if (result == null)
                    {
                        return 0;
                    }


                    return Convert.ToInt32(result);
                }
            }
        }


        // =========================================================
        // ROOM CAPACITY
        // =========================================================

        private int GetRoomCapacity(
            int roomID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT Capacity FROM Rooms WHERE RoomID=@RoomID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);


                    con.Open();


                    object result =
                        cmd.ExecuteScalar();


                    if (result == null)
                    {
                        return 0;
                    }


                    return Convert.ToInt32(result);
                }
            }
        }


        // =========================================================
        // ROOM TYPE
        // =========================================================

        private string GetRoomType(
            int roomID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT RoomType FROM Rooms WHERE RoomID=@RoomID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);


                    con.Open();


                    object result =
                        cmd.ExecuteScalar();


                    return Convert.ToString(result);
                }
            }
        }


        // =========================================================
        // SUBJECT LAB REQUIREMENT
        // =========================================================

        private bool SubjectRequiresLab(
            int subjectID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT RequiresLab FROM Subjects WHERE SubjectID=@SubjectID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        subjectID);


                    con.Open();


                    object result =
                        cmd.ExecuteScalar();


                    if (result == null)
                    {
                        return false;
                    }


                    return Convert.ToBoolean(result);
                }
            }
        }


        // =========================================================
        // CONFLICT CHECK
        // =========================================================

        private bool ExistsConflict(
            string columnName,
            int value,
            int timetableID,
            int dayID,
            int periodID)
        {
            /*
             * columnName is controlled internally.
             * It is never directly supplied by the user.
             */

            string query =
                "SELECT COUNT(*) FROM Timetable "
                + "WHERE " + columnName + " = @Value "
                + "AND WorkingDayID = @DayID "
                + "AND PeriodID = @PeriodID "
                + "AND TimetableID <> @TimetableID";


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@Value",
                        value);

                    cmd.Parameters.AddWithValue(
                        "@DayID",
                        dayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    cmd.Parameters.AddWithValue(
                        "@TimetableID",
                        timetableID);


                    con.Open();


                    return Convert.ToInt32(
                        cmd.ExecuteScalar()) > 0;
                }
            }
        }


        // =========================================================
        // UPDATE TIMETABLE
        // =========================================================

        private void UpdateTimetable(
            int timetableID,
            int subjectID,
            int facultyID,
            int roomID,
            int dayID,
            int periodID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    UPDATE Timetable
                    SET
                        SubjectID = @SubjectID,
                        FacultyID = @FacultyID,
                        RoomID = @RoomID,
                        WorkingDayID = @DayID,
                        PeriodID = @PeriodID
                    WHERE
                        TimetableID = @TimetableID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@SubjectID",
                        subjectID);

                    cmd.Parameters.AddWithValue(
                        "@FacultyID",
                        facultyID);

                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);

                    cmd.Parameters.AddWithValue(
                        "@DayID",
                        dayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    cmd.Parameters.AddWithValue(
                        "@TimetableID",
                        timetableID);


                    con.Open();


                    cmd.ExecuteNonQuery();
                }
            }
        }


        // =========================================================
        // GET DIVISION
        // =========================================================

        private int GetTimetableDivision(
            int timetableID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query =
                    "SELECT DivisionID FROM Timetable WHERE TimetableID=@ID";


                using (SqlCommand cmd =
                    new SqlCommand(
                        query,
                        con))
                {
                    cmd.Parameters.AddWithValue(
                        "@ID",
                        timetableID);


                    con.Open();


                    object result =
                        cmd.ExecuteScalar();


                    if (result == null)
                    {
                        return 0;
                    }


                    return Convert.ToInt32(result);
                }
            }
        }


        // =========================================================
        // CANCEL EDIT
        // =========================================================

        protected void btnCancelEdit_Click(
            object sender,
            EventArgs e)
        {
            hdnTimetableID.Value = "";

            pnlTimetable.Visible = true;

            pnlEdit.Visible = true;

            pnlEdit.Style["display"] = "none";

            lblEditMessage.Text = "";
        }


        // =========================================================
        // SUCCESS MESSAGE
        // =========================================================

        private void ShowEditSuccess(
            string message)
        {
            lblEditMessage.Text =
                message;

            lblEditMessage.CssClass =
                "info-message success-message";
        }


        // =========================================================
        // ERROR MESSAGE
        // =========================================================

        private void ShowEditError(
            string message)
        {
            lblEditMessage.Text =
                message;

            lblEditMessage.CssClass =
                "info-message error-message";
        }


        // =========================================================
        // GENERAL MESSAGE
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
    }
}