using DocumentFormat.OpenXml.Office2010.Word;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
namespace Student_Registration_system
{
    public partial class RichTextEditor : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null) { Response.Redirect("~/AdminLogin.aspx"); return; }

            if (!IsPostBack)
            {
                LoadDocuments();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Document Title is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Document Content is required.";
                return;
            }

            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"

INSERT INTO RichTextDocuments(DocumentTitle,DocumentContent,CreatedDate,CreatedBy,Status)VALUES(@Title,@Content,GETDATE(),@CreatedBy,'Active')";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Title",
                        txtTitle.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Content",
                        txtContent.Text);

                    command.Parameters.AddWithValue(
                        "@CreatedBy",
                        Session["AdminName"] != null
                            ? Session["AdminName"].ToString()
                            : "Administrator");
                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            lblMessage.Text =
                "Document saved successfully.";
            LoadDocuments();

            txtTitle.Text = "";
            txtContent.Text = "";
        }
        private void LoadDocuments()
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
SELECT DocumentID,
       DocumentTitle,
       CreatedDate,
       ModifiedDate
FROM RichTextDocuments
ORDER BY CreatedDate DESC";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    gvDocuments.DataSource =
                        table;

                    gvDocuments.DataBind();
                }
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (string.IsNullOrWhiteSpace(hfDocumentID.Value))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please select a document to edit.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Document Title is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Document Content is required.";
                return;
            }

            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"

UPDATE RichTextDocumentsSETDocumentTitle = @Title,DocumentContent = @Content,ModifiedDate = GETDATE()WHEREDocumentID = @DocumentID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Title",
                        txtTitle.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@Content",
                        txtContent.Text);

                    command.Parameters.AddWithValue(
                        "@DocumentID",
                        Convert.ToInt32(hfDocumentID.Value));

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            lblMessage.Text =
                "Document updated successfully.";

            txtTitle.Text = "";
            txtContent.Text = "";
            hfDocumentID.Value = "";

            LoadDocuments();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtTitle.Text = "";

            txtContent.Text = "";

            hfDocumentID.Value = "";

            lblMessage.Text = "";

            pnlPreview.Visible = false;

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "ClearEditor",
                "ClearEditor();",
                true);
        }
        protected void btnPreview_Click(object sender, EventArgs e)
        {

        }
        protected void btnUploadImage_Click(
     object sender,
     EventArgs e)
        {
            if (!fuImage.HasFile)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "Please choose an image.";
                return;
            }

            string extension =
                System.IO.Path.GetExtension(fuImage.FileName).ToLower();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png" &&
                extension != ".gif")
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text =
                    "Only JPG, JPEG, PNG and GIF images are allowed.";
                return;
            }

            if (fuImage.PostedFile.ContentLength > 5 * 1024 * 1024)
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text =
                    "Image size must be less than 5 MB.";
                return;
            }

            string folder =
                Server.MapPath("~/Uploads/Documents/");

            if (!System.IO.Directory.Exists(folder))
            {
                System.IO.Directory.CreateDirectory(folder);
            }

            string fileName =
                Guid.NewGuid().ToString() + extension;

            string fullPath =
                System.IO.Path.Combine(folder, fileName);

            fuImage.SaveAs(fullPath);

            string imageUrl =
                ResolveUrl("~/Uploads/Documents/" + fileName);

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            lblMessage.Text =
                "Image uploaded successfully.";

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "InsertImage",
                "if(window.editor){ editor.setData(editor.getData() + '<p><img src=\"" +
                imageUrl +
                "\" style=\"max-width:100%;\" /></p>'); }",
                true);
        }
        private void LoadDocument(int documentId)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"

SELECTDocumentTitle,DocumentContentFROM RichTextDocumentsWHERE DocumentID=@DocumentID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DocumentID",
                        documentId);

                    connection.Open();

                    SqlDataReader reader =
                        command.ExecuteReader();

                    if (reader.Read())
                    {
                        hfDocumentID.Value =
                            documentId.ToString();

                        txtTitle.Text =
                            reader["DocumentTitle"].ToString();

                        txtContent.Text =
                            reader["DocumentContent"].ToString();
                    }
                }
            }
        }
        private void DeleteDocument(int documentId)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"

DELETE FROM RichTextDocumentsWHERE DocumentID=@DocumentID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DocumentID",
                        documentId);

                    connection.Open();

                    command.ExecuteNonQuery();
                }
            }

            lblMessage.ForeColor =
                System.Drawing.Color.Green;

            lblMessage.Text =
                "Document deleted successfully.";

            LoadDocuments();
        }
        private void PreviewDocument(int documentId)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"

SELECTDocumentContentFROM RichTextDocumentsWHERE DocumentID=@DocumentID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DocumentID",
                        documentId);

                    connection.Open();

                    object html =
                        command.ExecuteScalar();

                    litPreview.Text =
                        html.ToString();
                }
            }

            pnlPreview.Visible = true;
        }
        protected void btnClosePreview_Click(
    object sender,
    EventArgs e)
        {
            pnlPreview.Visible = false;
        }
        protected void gvDocuments_RowCommand(
       object sender,
       GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditDocument")
            {
                int documentId =
                    Convert.ToInt32(e.CommandArgument);

                LoadDocument(documentId);
            }

            else if (e.CommandName == "DeleteDocument")
            {
                int documentId =
                    Convert.ToInt32(e.CommandArgument);

                DeleteDocument(documentId);
            }
            else if (e.CommandName == "ViewDocument")
            {
                int documentId =
                    Convert.ToInt32(e.CommandArgument);

                PreviewDocument(documentId);
            }
        }
        private void SearchDocuments(string keyword)
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"

SELECTDocumentID,DocumentTitle,CreatedDate,ModifiedDateFROM RichTextDocumentsWHERE DocumentTitle LIKE @KeywordORDER BY CreatedDate DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@Keyword",
                        "%" + keyword + "%");

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        DataTable table =
                            new DataTable();

                        adapter.Fill(table);

                        gvDocuments.DataSource =
                            table;

                        gvDocuments.DataBind();
                    }
                }
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            SearchDocuments(txtSearch.Text.Trim());
        }
        protected void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";

            LoadDocuments();
        }
        protected void gvDocuments_PageIndexChanging(
    object sender,
    GridViewPageEventArgs e)
        {
            gvDocuments.PageIndex = e.NewPageIndex;

            LoadDocuments();
        }
        protected void gvDocuments_Sorting(
    object sender,
    GridViewSortEventArgs e)
        {
            string direction = "ASC";

            if (SortExpression == e.SortExpression)
            {
                direction = SortDirection == "ASC"
                    ? "DESC"
                    : "ASC";
            }

            SortExpression = e.SortExpression;
            SortDirection = direction;

            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = $@"

SELECTDocumentID,DocumentTitle,CreatedDate,ModifiedDateFROM RichTextDocumentsORDER BY {e.SortExpression} {direction}";

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    DataTable table =
                        new DataTable();

                    adapter.Fill(table);

                    gvDocuments.DataSource = table;
                    gvDocuments.DataBind();
                }
            }
        }
        private string SortDirection
        {
            get
            {
                if (ViewState["SortDirection"] == null)
                    ViewState["SortDirection"] = "ASC";

                return ViewState["SortDirection"].ToString();
            }
            set
            {
                ViewState["SortDirection"] = value;
            }
        }

        private string SortExpression
        {
            get
            {
                return ViewState["SortExpression"] == null
                    ? ""
                    : ViewState["SortExpression"].ToString();
            }
            set
            {
                ViewState["SortExpression"] = value;
            }
        }
    }

}