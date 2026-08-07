using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;

namespace Student_Registration_system
{
    public partial class AdvertisementAddEdit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    LoadAdvertisement();
                }
            }
        }
        private void LoadAdvertisement()
        {
            int advertisementID = Convert.ToInt32(Request.QueryString["id"]);

            string connectionString =
                ConfigurationManager.ConnectionStrings["StudentDBConnection"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT
                            Title,
                            Description,
                            DisplayOrder,
                            IsActive,
                            ImagePath
                         FROM Advertisements
                         WHERE AdvertisementID=@AdvertisementID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AdvertisementID", advertisementID);

                    con.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtTitle.Text = reader["Title"].ToString();

                        txtDescription.Text = reader["Description"].ToString();

                        txtDisplayOrder.Text = reader["DisplayOrder"].ToString();

                        chkActive.Checked = Convert.ToBoolean(reader["IsActive"]);
                    }
                }
            }

            btnSave.Text = "Update Advertisement";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["StudentDBConnection"].ConnectionString;

            string imagePath = "";

            // Check if a new image is uploaded
            if (fuImage.HasFile)
            {
                string extension = Path.GetExtension(fuImage.FileName).ToLower();

                string fileName = Guid.NewGuid().ToString() + extension;

                string folder = Server.MapPath("~/Uploads/Advertisements/");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string fullPath = Path.Combine(folder, fileName);

                fuImage.SaveAs(fullPath);

                imagePath = "Uploads/Advertisements/" + fileName;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd;

                // EDIT MODE
                if (Request.QueryString["id"] != null)
                {
                    int advertisementID = Convert.ToInt32(Request.QueryString["id"]);

                    string query;

                    if (fuImage.HasFile)
                    {
                        query = @"UPDATE Advertisements
                          SET Title=@Title,
                              Description=@Description,
                              ImagePath=@ImagePath,
                              DisplayOrder=@DisplayOrder,
                              IsActive=@IsActive,
                              UpdatedDate=GETDATE()
                          WHERE AdvertisementID=@AdvertisementID";
                    }
                    else
                    {
                        query = @"UPDATE Advertisements
                          SET Title=@Title,
                              Description=@Description,
                              DisplayOrder=@DisplayOrder,
                              IsActive=@IsActive,
                              UpdatedDate=GETDATE()
                          WHERE AdvertisementID=@AdvertisementID";
                    }

                    cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@AdvertisementID", advertisementID);
                }
                else
                {
                    // ADD MODE
                    string query = @"INSERT INTO Advertisements
                            (Title,Description,ImagePath,DisplayOrder,IsActive,CreatedDate)
                            VALUES
                            (@Title,@Description,@ImagePath,@DisplayOrder,@IsActive,GETDATE())";

                    cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                }

                cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                if (Request.QueryString["id"] != null && fuImage.HasFile)
                {
                    cmd.Parameters.AddWithValue("@ImagePath", imagePath);
                }

                cmd.Parameters.AddWithValue("@DisplayOrder", Convert.ToInt32(txtDisplayOrder.Text));
                cmd.Parameters.AddWithValue("@IsActive", chkActive.Checked);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            Response.Redirect("~/AdvertisementManagement.aspx");
        }

    }
}