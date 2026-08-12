using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Student_Registration_system
{
    public partial class AdvertisementManagement : System.Web.UI.Page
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


        // ==========================================
        // PAGE LOAD
        // ==========================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdvertisements();
            }
        }


        // ==========================================
        // LOAD ADVERTISEMENTS
        // ==========================================

        private void LoadAdvertisements()
        {
            string query = @"
                SELECT
                    AdvertisementID,
                    Title,
                    ImagePath,
                    DisplayOrder,
                    IsActive
                FROM Advertisements
                ORDER BY DisplayOrder ASC, AdvertisementID ASC";


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvAdvertisements.DataSource = dt;

                    gvAdvertisements.DataBind();
                }
            }
        }


        // ==========================================
        // TOGGLE ACTIVE / INACTIVE
        // ==========================================

        private void ToggleAdvertisement(
            int advertisementID)
        {
            string query = @"
                UPDATE Advertisements
                SET IsActive =
                    CASE
                        WHEN IsActive = 1 THEN 0
                        ELSE 1
                    END
                WHERE AdvertisementID = @AdvertisementID";


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd =
                    new SqlCommand(query, con))
                {
                    cmd.Parameters.Add(
                        "@AdvertisementID",
                        SqlDbType.Int).Value =
                        advertisementID;

                    con.Open();

                    cmd.ExecuteNonQuery();
                }
            }
        }


        // ==========================================
        // DELETE ADVERTISEMENT
        // ==========================================

        private void DeleteAdvertisement(
            int advertisementID)
        {
            string imagePath = "";


            using (SqlConnection con =
                new SqlConnection(ConnectionString))
            {
                con.Open();


                // ==================================
                // GET IMAGE PATH
                // ==================================

                string getQuery = @"
                    SELECT ImagePath
                    FROM Advertisements
                    WHERE AdvertisementID = @AdvertisementID";


                using (SqlCommand getCmd =
                    new SqlCommand(getQuery, con))
                {
                    getCmd.Parameters.Add(
                        "@AdvertisementID",
                        SqlDbType.Int).Value =
                        advertisementID;

                    object result =
                        getCmd.ExecuteScalar();

                    if (result != null &&
                        result != DBNull.Value)
                    {
                        imagePath =
                            result.ToString();
                    }
                }


                // ==================================
                // DELETE DATABASE RECORD
                // ==================================

                string deleteQuery = @"
                    DELETE FROM Advertisements
                    WHERE AdvertisementID = @AdvertisementID";


                using (SqlCommand deleteCmd =
                    new SqlCommand(deleteQuery, con))
                {
                    deleteCmd.Parameters.Add(
                        "@AdvertisementID",
                        SqlDbType.Int).Value =
                        advertisementID;

                    deleteCmd.ExecuteNonQuery();
                }
            }


            // ==================================
            // DELETE IMAGE FILE
            // ==================================

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                string fullPath =
                    Server.MapPath("~/" + imagePath);

                try
                {
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }
                catch
                {
                    // Database record has already been deleted.
                    // Image deletion failure should not
                    // prevent the page from loading.
                }
            }
        }


        // ==========================================
        // GRIDVIEW ROW COMMAND
        // ==========================================

        protected void gvAdvertisements_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null)
            {
                return;
            }


            int advertisementID;


            if (!int.TryParse(
                e.CommandArgument.ToString(),
                out advertisementID))
            {
                return;
            }


            // ==================================
            // EDIT
            // ==================================

            if (e.CommandName ==
                "EditAdvertisement")
            {
                Response.Redirect(
                    "~/AdvertisementAddEdit.aspx?id="
                    + advertisementID);

                return;
            }


            // ==================================
            // ACTIVATE / DEACTIVATE
            // ==================================

            if (e.CommandName ==
                "ToggleAdvertisement")
            {
                ToggleAdvertisement(
                    advertisementID);

                LoadAdvertisements();

                return;
            }


            // ==================================
            // DELETE
            // ==================================

            if (e.CommandName ==
                "DeleteAdvertisement")
            {
                DeleteAdvertisement(
                    advertisementID);

                LoadAdvertisements();

                return;
            }
        }
    }
}