using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Student_Registration_system
{
    public partial class RichTextEditorQuill : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["StudentDBConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string content = Request.Unvalidated["hfContent"];
            if (string.IsNullOrWhiteSpace(title))
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "title",
                    "alert('Please enter document title.');",
                    true);

                return;
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "content",
                    "alert('Please enter document content.');",
                    true);

                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO QuillDocuments
                        (
                            DocumentTitle,
                            DocumentContent,
                            CreatedDate,
                            ModifiedDate,
                            CreatedBy,
                            Status
                        )
                        VALUES
                        (
                            @Title,
                            @Content,
                            GETDATE(),
                            GETDATE(),
                            @CreatedBy,
                            @Status
                        )";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Content", content);
                    cmd.Parameters.AddWithValue("@CreatedBy", "Admin");
                    cmd.Parameters.AddWithValue("@Status", 1);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "success",
                    "alert('Document saved successfully.');",
                    true);

                txtTitle.Text = "";
                hfContent.Value = "";
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(
                    this.GetType(),
                    "error",
                    "alert('Error : " + ex.Message.Replace("'", "") + "');",
                    true);
            }
        }
    }
}