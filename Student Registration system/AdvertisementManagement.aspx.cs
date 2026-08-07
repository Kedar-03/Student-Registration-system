using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.IO;
using System.Data.SqlClient;

namespace Student_Registration_system
{
    public partial class AdvertisementManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdvertisements();
            }
        }
        private void LoadAdvertisements()
        {
            string connectionString = ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT
                            AdvertisementID,
                            Title,
                            ImagePath,
                            DisplayOrder,
                            IsActive
                         FROM Advertisements
                         ORDER BY DisplayOrder";

                using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    gvAdvertisements.DataSource = dt;

                    gvAdvertisements.DataBind();
                }
            }
        }
        private void DeleteAdvertisement(int advertisementID)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["StudentDBConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // First get image path
                string imagePath = "";

                SqlCommand getCmd = new SqlCommand(
                    "SELECT ImagePath FROM Advertisements WHERE AdvertisementID=@AdvertisementID",
                    con);

                getCmd.Parameters.AddWithValue("@AdvertisementID", advertisementID);

                con.Open();

                object result = getCmd.ExecuteScalar();

                if (result != null)
                {
                    imagePath = result.ToString();
                }

                // Delete database record
                SqlCommand deleteCmd = new SqlCommand(
                    "DELETE FROM Advertisements WHERE AdvertisementID=@AdvertisementID",
                    con);

                deleteCmd.Parameters.AddWithValue("@AdvertisementID", advertisementID);

                deleteCmd.ExecuteNonQuery();

                con.Close();

                // Delete image from Uploads folder
                if (!string.IsNullOrEmpty(imagePath))
                {
                    string fullPath = Server.MapPath("~/" + imagePath);

                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }
            }
        }
        protected void gvAdvertisements_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int advertisementID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditAdvertisement")
            {
                Response.Redirect("~/AdvertisementAddEdit.aspx?id=" + advertisementID);
            }

            else if (e.CommandName == "DeleteAdvertisement")
            {
                DeleteAdvertisement(advertisementID);

                LoadAdvertisements();
            }
        }
        
       
    }
}