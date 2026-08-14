using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class RoomManagement : System.Web.UI.Page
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
            }
        }


        // =====================================================
        // LOAD ROOMS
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
                        RoomType,
                        Capacity,
                        Building,
                        IsActive
                    FROM Rooms
                    ORDER BY RoomType, RoomNumber";

                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvRooms.DataSource = dt;

                    gvRooms.DataBind();
                }
            }
        }


        // =====================================================
        // SAVE ROOM
        // =====================================================

        protected void btnSaveRoom_Click(
            object sender,
            EventArgs e)
        {
            string roomNumber =
                txtRoomNumber.Text.Trim();

            string roomType =
                ddlRoomType.SelectedValue;

            string building =
                txtBuilding.Text.Trim();

            int capacity;


            if (string.IsNullOrWhiteSpace(roomNumber))
            {
                ShowMessage(
                    "Please enter room number.");

                return;
            }


            if (string.IsNullOrWhiteSpace(roomType))
            {
                ShowMessage(
                    "Please select room type.");

                return;
            }


            if (!int.TryParse(
                txtCapacity.Text.Trim(),
                out capacity) ||
                capacity <= 0)
            {
                ShowMessage(
                    "Please enter a valid room capacity.");

                return;
            }


            if (string.IsNullOrWhiteSpace(building))
            {
                ShowMessage(
                    "Please enter building name.");

                return;
            }


            // Check duplicate room number

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Rooms
                    WHERE RoomNumber = @RoomNumber";

                using (SqlCommand cmd =
                    new SqlCommand(checkQuery, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomNumber",
                        roomNumber);

                    con.Open();

                    int count =
                        Convert.ToInt32(
                            cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        ShowMessage(
                            "This room number already exists.");

                        return;
                    }
                }
            }


            // Insert room

            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    INSERT INTO Rooms
                    (
                        RoomNumber,
                        RoomType,
                        Capacity,
                        Building,
                        IsActive
                    )
                    VALUES
                    (
                        @RoomNumber,
                        @RoomType,
                        @Capacity,
                        @Building,
                        1
                    )";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomNumber",
                        roomNumber);

                    cmd.Parameters.AddWithValue(
                        "@RoomType",
                        roomType);

                    cmd.Parameters.AddWithValue(
                        "@Capacity",
                        capacity);

                    cmd.Parameters.AddWithValue(
                        "@Building",
                        building);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }


            ShowMessage(
                "Room saved successfully.");

            ClearFields();

            LoadRooms();
        }


        // =====================================================
        // EDIT ROOM
        // =====================================================

        private void LoadRoomForEdit(
            int roomID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    SELECT
                        RoomNumber,
                        RoomType,
                        Capacity,
                        Building
                    FROM Rooms
                    WHERE RoomID = @RoomID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);

                    con.Open();

                    using (SqlDataReader reader =
                        cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtRoomNumber.Text =
                                reader["RoomNumber"].ToString();

                            ddlRoomType.SelectedValue =
                                reader["RoomType"].ToString();

                            txtCapacity.Text =
                                reader["Capacity"].ToString();

                            txtBuilding.Text =
                                reader["Building"].ToString();
                        }
                    }
                }
            }
        }


        // =====================================================
        // ROW COMMAND
        // =====================================================

        protected void gvRooms_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            int roomID =
                Convert.ToInt32(e.CommandArgument);


            if (e.CommandName == "EditRoom")
            {
                LoadRoomForEdit(roomID);

                ShowMessage(
                    "Room details loaded. You can edit the values and save them as a new room.");
            }


            else if (e.CommandName == "DeleteRoom")
            {
                DeleteRoom(roomID);

                LoadRooms();

                ShowMessage(
                    "Room deleted successfully.");
            }
        }


        // =====================================================
        // DELETE ROOM
        // =====================================================

        private void DeleteRoom(
            int roomID)
        {
            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                string query = @"
                    DELETE FROM Rooms
                    WHERE RoomID = @RoomID";

                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue(
                        "@RoomID",
                        roomID);

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }


        // =====================================================
        // RESET
        // =====================================================

        protected void btnResetRoom_Click(
            object sender,
            EventArgs e)
        {
            ClearFields();
        }


        private void ClearFields()
        {
            txtRoomNumber.Text = "";

            ddlRoomType.SelectedIndex = 0;

            txtCapacity.Text = "";

            txtBuilding.Text = "";
        }


        // =====================================================
        // MESSAGE
        // =====================================================

        private void ShowMessage(
            string message)
        {
            ClientScript.RegisterStartupScript(
                this.GetType(),
                "RoomMessage",
                "alert('" +
                message.Replace(
                    "'",
                    "\\'") +
                "');",
                true);
        }
    }
}