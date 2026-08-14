using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class RoomAvailability : System.Web.UI.Page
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
                LoadRooms();
                LoadWorkingDays();
                LoadPeriods();
                LoadAvailability();
            }
        }


        // =====================================================
        // ROOMS
        // =====================================================

        private void LoadRooms()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        RoomID,
                        RoomNumber,
                        RoomType
                    FROM Rooms
                    WHERE IsActive = 1
                    ORDER BY RoomType, RoomNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    ddlRoom.DataSource = dt;

                    ddlRoom.DataTextField =
                        "RoomNumber";

                    ddlRoom.DataValueField =
                        "RoomID";

                    ddlRoom.DataBind();
                }
            }

            ddlRoom.Items.Insert(
                0,
                new ListItem(
                    "-- Select Room --",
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
                        CONVERT(VARCHAR(5), StartTime, 108)
                            AS StartTime,
                        CONVERT(VARCHAR(5), EndTime, 108)
                            AS EndTime,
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
                            row["PeriodName"].ToString()
                            + " ("
                            + row["StartTime"].ToString()
                            + " - "
                            + row["EndTime"].ToString()
                            + ")";

                        if (Convert.ToBoolean(
                            row["IsBreak"]))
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
        // SAVE AVAILABILITY
        // =====================================================

        protected void btnSaveAvailability_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                ddlRoom.SelectedValue))
            {
                ShowMessage(
                    "Please select a room.");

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


            int roomID =
                Convert.ToInt32(
                    ddlRoom.SelectedValue);

            int dayID =
                Convert.ToInt32(
                    ddlWorkingDay.SelectedValue);

            int periodID =
                Convert.ToInt32(
                    ddlPeriod.SelectedValue);

            bool isAvailable =
                ddlAvailability.SelectedValue == "1";


            // Prevent duplicate record

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM RoomAvailability
                    WHERE RoomID = @RoomID
                      AND WorkingDayID = @WorkingDayID
                      AND PeriodID = @PeriodID";

                using (SqlCommand cmd =
                    new SqlCommand(checkQuery, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);

                    cmd.Parameters.AddWithValue(
                        "@WorkingDayID",
                        dayID);

                    cmd.Parameters.AddWithValue(
                        "@PeriodID",
                        periodID);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ShowMessage(
                            "Availability for this room, day and period already exists.");

                        return;
                    }
                }
            }


            // Insert

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO RoomAvailability
                    (
                        RoomID,
                        WorkingDayID,
                        PeriodID,
                        IsAvailable
                    )
                    VALUES
                    (
                        @RoomID,
                        @WorkingDayID,
                        @PeriodID,
                        @IsAvailable
                    )";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);

                    cmd.Parameters.AddWithValue(
                        "@WorkingDayID",
                        dayID);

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
                "Room availability saved successfully.");

            ClearFields();

            LoadAvailability();
        }


        // =====================================================
        // LOAD AVAILABILITY
        // =====================================================

        private void LoadAvailability()
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        ra.RoomAvailabilityID,
                        r.RoomNumber,
                        r.RoomType,
                        wd.DayName,
                        p.PeriodName,

                        CONVERT(VARCHAR(5),
                            p.StartTime, 108)
                            AS StartTime,

                        CONVERT(VARCHAR(5),
                            p.EndTime, 108)
                            AS EndTime,

                        ra.IsAvailable

                    FROM RoomAvailability ra

                    INNER JOIN Rooms r
                        ON ra.RoomID = r.RoomID

                    INNER JOIN WorkingDays wd
                        ON ra.WorkingDayID =
                           wd.WorkingDayID

                    INNER JOIN Periods p
                        ON ra.PeriodID =
                           p.PeriodID

                    ORDER BY
                        r.RoomNumber,
                        wd.WorkingDayID,
                        p.PeriodNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    gvAvailability.DataSource = dt;

                    gvAvailability.DataBind();
                }
            }
        }


        // =====================================================
        // DELETE
        // =====================================================

        protected void gvAvailability_RowCommand(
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

                LoadAvailability();

                ShowMessage(
                    "Availability record deleted successfully.");
            }
        }


        private void DeleteAvailability(
            int availabilityID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    DELETE FROM RoomAvailability
                    WHERE RoomAvailabilityID =
                          @RoomAvailabilityID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomAvailabilityID",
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
            if (ddlRoom.Items.Count > 0)
                ddlRoom.SelectedIndex = 0;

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
                "RoomAvailabilityMessage",
                "alert('" +
                message.Replace(
                    "'",
                    "\\'") +
                "');",
                true);
        }
    }
}