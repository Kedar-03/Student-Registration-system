using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class WorkingSchedule : System.Web.UI.Page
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
                LoadWorkingDays();
                LoadPeriods();
                LoadScheduleSettings();
            }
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
                    SELECT DayName, IsWorkingDay
                    FROM WorkingDays
                    ORDER BY WorkingDayID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    con.Open();

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string day =
                                reader["DayName"].ToString();

                            bool active =
                                Convert.ToBoolean(
                                    reader["IsWorkingDay"]);

                            SetDayCheckbox(day, active);
                        }
                    }
                }
            }
        }


        private void SetDayCheckbox(
            string day,
            bool value)
        {
            switch (day)
            {
                case "Monday":
                    chkMonday.Checked = value;
                    break;

                case "Tuesday":
                    chkTuesday.Checked = value;
                    break;

                case "Wednesday":
                    chkWednesday.Checked = value;
                    break;

                case "Thursday":
                    chkThursday.Checked = value;
                    break;

                case "Friday":
                    chkFriday.Checked = value;
                    break;

                case "Saturday":
                    chkSaturday.Checked = value;
                    break;

                case "Sunday":
                    chkSunday.Checked = value;
                    break;
            }
        }


        protected void btnSaveDays_Click(
            object sender,
            EventArgs e)
        {
            SaveDay("Monday", chkMonday.Checked);
            SaveDay("Tuesday", chkTuesday.Checked);
            SaveDay("Wednesday", chkWednesday.Checked);
            SaveDay("Thursday", chkThursday.Checked);
            SaveDay("Friday", chkFriday.Checked);
            SaveDay("Saturday", chkSaturday.Checked);
            SaveDay("Sunday", chkSunday.Checked);

            ShowMessage(
                "Working days saved successfully.");
        }


        private void SaveDay(
            string dayName,
            bool isWorking)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    UPDATE WorkingDays
                    SET IsWorkingDay = @IsWorkingDay
                    WHERE DayName = @DayName";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@IsWorkingDay",
                        isWorking);

                    cmd.Parameters.AddWithValue(
                        "@DayName",
                        dayName);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }


        // =====================================================
        // PERIOD TYPE
        // =====================================================

        protected void ddlPeriodType_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            bool isBreak =
                ddlPeriodType.SelectedValue == "Break";

            txtBreakName.Enabled = isBreak;

            if (!isBreak)
            {
                txtBreakName.Text = "";
            }
        }


        // =====================================================
        // SAVE PERIOD
        // =====================================================

        protected void btnSavePeriod_Click(
            object sender,
            EventArgs e)
        {
            int periodNumber;

            if (!int.TryParse(
                txtPeriodNumber.Text.Trim(),
                out periodNumber) ||
                periodNumber < 1)
            {
                ShowMessage(
                    "Please enter a valid period number.");

                return;
            }


            string periodName =
                txtPeriodName.Text.Trim();

            if (string.IsNullOrWhiteSpace(periodName))
            {
                periodName =
                    ddlPeriodType.SelectedValue == "Break"
                    ? "Break"
                    : "Period " + periodNumber;
            }


            TimeSpan startTime;
            TimeSpan endTime;

            if (!TimeSpan.TryParse(
                txtStartTime.Text,
                out startTime))
            {
                ShowMessage(
                    "Please select a valid start time.");

                return;
            }


            if (!TimeSpan.TryParse(
                txtEndTime.Text,
                out endTime))
            {
                ShowMessage(
                    "Please select a valid end time.");

                return;
            }


            if (endTime <= startTime)
            {
                ShowMessage(
                    "End time must be later than start time.");

                return;
            }


            bool isBreak =
                ddlPeriodType.SelectedValue == "Break";


            string breakName =
                txtBreakName.Text.Trim();


            if (isBreak &&
                string.IsNullOrWhiteSpace(breakName))
            {
                breakName = "Break";
            }


            // Check duplicate period number
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Periods
                    WHERE PeriodNumber = @PeriodNumber";

                using (SqlCommand checkCmd =
                    new SqlCommand(checkQuery, con))
                {
                    checkCmd.Parameters.AddWithValue(
                        "@PeriodNumber",
                        periodNumber);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ShowMessage(
                            "This period number already exists.");

                        return;
                    }
                }
            }


            // Insert period
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO Periods
                    (
                        PeriodNumber,
                        PeriodName,
                        StartTime,
                        EndTime,
                        IsBreak,
                        BreakName,
                        IsActive
                    )
                    VALUES
                    (
                        @PeriodNumber,
                        @PeriodName,
                        @StartTime,
                        @EndTime,
                        @IsBreak,
                        @BreakName,
                        1
                    )";


                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@PeriodNumber",
                        periodNumber);

                    cmd.Parameters.AddWithValue(
                        "@PeriodName",
                        periodName);

                    cmd.Parameters.AddWithValue(
                        "@StartTime",
                        startTime);

                    cmd.Parameters.AddWithValue(
                        "@EndTime",
                        endTime);

                    cmd.Parameters.AddWithValue(
                        "@IsBreak",
                        isBreak);

                    cmd.Parameters.AddWithValue(
                        "@BreakName",
                        isBreak &&
                        !string.IsNullOrWhiteSpace(breakName)
                            ? (object)breakName
                            : DBNull.Value);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }


            ShowMessage(
                isBreak
                ? "Break added successfully."
                : "Period added successfully.");

            ClearPeriodFields();

            LoadPeriods();
        }


        // =====================================================
        // LOAD PERIODS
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
                        CONVERT(VARCHAR(5), StartTime, 108)
                            AS StartTime,
                        CONVERT(VARCHAR(5), EndTime, 108)
                            AS EndTime,
                        IsBreak,
                        BreakName
                    FROM Periods
                    WHERE IsActive = 1
                    ORDER BY PeriodNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    gvPeriods.DataSource = dt;

                    gvPeriods.DataBind();
                }
            }
        }


        // =====================================================
        // DELETE PERIOD
        // =====================================================

        protected void gvPeriods_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName ==
                "DeletePeriod")
            {
                int periodID =
                    Convert.ToInt32(
                        e.CommandArgument);

                DeletePeriod(periodID);

                LoadPeriods();

                ShowMessage(
                    "Period deleted successfully.");
            }
        }


        private void DeletePeriod(
            int periodID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    DELETE FROM Periods
                    WHERE PeriodID = @PeriodID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }


        // =====================================================
        // SCHEDULE SETTINGS
        // =====================================================

        private void LoadScheduleSettings()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT TOP 1
                        MaxClassesPerDay
                    FROM ScheduleSettings
                    ORDER BY ScheduleSettingsID DESC";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    con.Open();

                    object result =
                        cmd.ExecuteScalar();

                    if (result != null)
                    {
                        txtMaxClassesPerDay.Text =
                            result.ToString();
                    }
                }
            }
        }


        protected void btnSaveSettings_Click(
            object sender,
            EventArgs e)
        {
            int maxClasses;

            if (!int.TryParse(
                txtMaxClassesPerDay.Text.Trim(),
                out maxClasses) ||
                maxClasses < 1)
            {
                ShowMessage(
                    "Please enter a valid maximum class limit.");

                return;
            }


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                con.Open();


                string checkQuery = @"
                    SELECT TOP 1
                        ScheduleSettingsID
                    FROM ScheduleSettings
                    ORDER BY ScheduleSettingsID DESC";


                object existingID;


                using (SqlCommand checkCmd =
                    new SqlCommand(checkQuery, con))
                {
                    existingID =
                        checkCmd.ExecuteScalar();
                }


                if (existingID != null)
                {
                    string updateQuery = @"
                        UPDATE ScheduleSettings
                        SET MaxClassesPerDay =
                            @MaxClassesPerDay
                        WHERE ScheduleSettingsID =
                            @ScheduleSettingsID";


                    using (SqlCommand cmd =
                        new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaxClassesPerDay",
                            maxClasses);

                        cmd.Parameters.AddWithValue(
                            "@ScheduleSettingsID",
                            existingID);

                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string insertQuery = @"
                        INSERT INTO ScheduleSettings
                        (
                            MaxClassesPerDay
                        )
                        VALUES
                        (
                            @MaxClassesPerDay
                        )";


                    using (SqlCommand cmd =
                        new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue(
                            "@MaxClassesPerDay",
                            maxClasses);

                        cmd.ExecuteNonQuery();
                    }
                }
            }


            ShowMessage(
                "Schedule settings saved successfully.");
        }


        // =====================================================
        // RESET
        // =====================================================

        protected void btnResetPeriod_Click(
            object sender,
            EventArgs e)
        {
            ClearPeriodFields();
        }


        private void ClearPeriodFields()
        {
            txtPeriodNumber.Text = "";

            txtPeriodName.Text = "";

            txtStartTime.Text = "";

            txtEndTime.Text = "";

            txtBreakName.Text = "";

            ddlPeriodType.SelectedValue =
                "Period";

            txtBreakName.Enabled = false;
        }


        // =====================================================
        // MESSAGE
        // =====================================================

        private void ShowMessage(
            string message)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "ScheduleMessage",
                "alert('" +
                message.Replace(
                    "'",
                    "\\'") +
                "');",
                true);
        }
    }
}