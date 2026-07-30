using ClosedXML.Excel;
using ClosedXML.Excel.Drawings;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Student_Registration_system
{
    public partial class Students : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SortExpression"] = "StudentID";
                ViewState["SortDirection"] = "DESC";
                LoadStudents();
            }
        }
        private void LoadStudents(
    string name = "",
    string email = "",
    string mobile = "",
    string gender = "",
    string sortExpression = "StudentID",
    string sortDirection = "DESC")
        {
            try
            {
                string connectionString =
                    ConfigurationManager
                        .ConnectionStrings["StudentDBConnection"]
                        .ConnectionString;

                string query = @"
            SELECT
                StudentID,
                FullName,
                Email,
                MobileNumber,
                Country,
                State,
                District,
                Course,
                Semester,
                ProfilePhoto,
                RegistrationDate
            FROM Students
            WHERE 1 = 1
        ";

                if (!string.IsNullOrWhiteSpace(name))
                    query += " AND FullName LIKE @Name";

                if (!string.IsNullOrWhiteSpace(email))
                    query += " AND Email LIKE @Email";

                if (!string.IsNullOrWhiteSpace(mobile))
                    query += " AND MobileNumber LIKE @Mobile";

                if (!string.IsNullOrWhiteSpace(gender))
                    query += " AND Gender = @Gender";


                // Only allow approved sort columns
                string[] allowedSortColumns =
                {
            "StudentID",
            "FullName",
            "Email",
            "RegistrationDate"
        };

                if (!allowedSortColumns.Contains(sortExpression))
                    sortExpression = "StudentID";

                sortDirection =
                    sortDirection == "ASC" ? "ASC" : "DESC";

                query +=
                    " ORDER BY " +
                    sortExpression +
                    " " +
                    sortDirection;


                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(name))
                        {
                            command.Parameters.Add(
                                "@Name",
                                SqlDbType.NVarChar,
                                200
                            ).Value = "%" + name.Trim() + "%";
                        }

                        if (!string.IsNullOrWhiteSpace(email))
                        {
                            command.Parameters.Add(
                                "@Email",
                                SqlDbType.NVarChar,
                                200
                            ).Value = "%" + email.Trim() + "%";
                        }

                        if (!string.IsNullOrWhiteSpace(mobile))
                        {
                            command.Parameters.Add(
                                "@Mobile",
                                SqlDbType.NVarChar,
                                50
                            ).Value = "%" + mobile.Trim() + "%";
                        }

                        if (!string.IsNullOrWhiteSpace(gender))
                        {
                            command.Parameters.Add(
                                "@Gender",
                                SqlDbType.NVarChar,
                                20
                            ).Value = gender;
                        }


                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            DataTable table =
                                new DataTable();

                            adapter.Fill(table);

                            gvStudents.DataSource = table;
                            gvStudents.DataBind();

                            lblStudentCount.Text =
                                table.Rows.Count.ToString();
                        }
                    }
                }

                lblGridMessage.Text = "";
            }
            catch (Exception)
            {
                lblGridMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblGridMessage.Text =
                    "Unable to load student records.";
            }
        }
        protected void btnSearch_Click(
    object sender,
    EventArgs e)
        {
            ViewState["SortExpression"] = "StudentID";
            ViewState["SortDirection"] = "DESC";

            LoadStudents(
                txtNameSearch.Text.Trim(),
                txtEmailSearch.Text.Trim(),
                txtMobileSearch.Text.Trim(),
                ddlGenderFilter.SelectedValue,
                "StudentID",
                "DESC"
            );
        }
        protected void btnResetSearch_Click(
    object sender,
    EventArgs e)
        {
            txtNameSearch.Text = "";
            txtEmailSearch.Text = "";
            txtMobileSearch.Text = "";

            ddlGenderFilter.SelectedIndex = 0;

            ViewState["SortExpression"] = "StudentID";
            ViewState["SortDirection"] = "DESC";

            LoadStudents();
        }
        protected void gvStudents_Sorting(
    object sender,
    GridViewSortEventArgs e)
        {
            string previousExpression =
                ViewState["SortExpression"] as string;

            string previousDirection =
                ViewState["SortDirection"] as string ?? "ASC";

            string newDirection;

            if (previousExpression == e.SortExpression)
            {
                newDirection =
                    previousDirection == "ASC"
                    ? "DESC"
                    : "ASC";
            }
            else
            {
                newDirection = "ASC";
            }

            ViewState["SortExpression"] =
                e.SortExpression;

            ViewState["SortDirection"] =
                newDirection;


            LoadStudents(
                txtNameSearch.Text.Trim(),
                txtEmailSearch.Text.Trim(),
                txtMobileSearch.Text.Trim(),
                ddlGenderFilter.SelectedValue,
                e.SortExpression,
                newDirection
            );
        }
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString =
                    ConfigurationManager
                        .ConnectionStrings["StudentDBConnection"]
                        .ConnectionString;

                string query = @"
            SELECT
                StudentID,
                ProfilePhoto,
                FullName,
                Email,
                MobileNumber,
                Country,
                State,
                District,
                Course,
                Semester,
                RegistrationDate
            FROM Students
            ORDER BY StudentID DESC";

                DataTable table = new DataTable();

                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }
                    }
                }

                if (table.Rows.Count == 0)
                {
                    lblGridMessage.ForeColor =
                        System.Drawing.Color.Red;

                    lblGridMessage.Text =
                        "No student records are available to export.";

                    return;
                }


                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var worksheet =
                        workbook.Worksheets.Add("Students");


                    // =====================================
                    // TITLE
                    // =====================================

                    worksheet.Range("A1:K1").Merge();

                    worksheet.Cell("A1").Value =
                        "Registered Student Records";

                    worksheet.Cell("A1").Style.Font.Bold = true;
                    worksheet.Cell("A1").Style.Font.FontSize = 16;

                    worksheet.Cell("A1").Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    worksheet.Row(1).Height = 28;


                    // Export information
                    worksheet.Range("A2:K2").Merge();

                    worksheet.Cell("A2").Value =
                        "Exported on: " +
                        DateTime.Now.ToString("dd-MMM-yyyy HH:mm");

                    worksheet.Cell("A2").Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;


                    // =====================================
                    // HEADERS
                    // =====================================

                    string[] headers =
                    {
                "Student ID",
                "Profile Photo",
                "Student Name",
                "Email Address",
                "Mobile Number",
                "Country",
                "State",
                "District",
                "Course",
                "Semester",
                "Registration Date"
            };


                    for (int column = 0;
                         column < headers.Length;
                         column++)
                    {
                        var cell =
                            worksheet.Cell(4, column + 1);

                        cell.Value = headers[column];

                        cell.Style.Font.Bold = true;

                        cell.Style.Alignment.Horizontal =
                            XLAlignmentHorizontalValues.Center;

                        cell.Style.Alignment.Vertical =
                            XLAlignmentVerticalValues.Center;

                        cell.Style.Fill.BackgroundColor =
                            XLColor.LightGray;
                    }


                    // =====================================
                    // STUDENT DATA
                    // =====================================

                    int excelRow = 5;


                    foreach (DataRow row in table.Rows)
                    {
                        worksheet.Cell(excelRow, 1).Value =
                            Convert.ToInt32(row["StudentID"]);


                        // Student Name
                        worksheet.Cell(excelRow, 3).Value =
                            Convert.ToString(row["FullName"]);


                        // Email
                        worksheet.Cell(excelRow, 4).Value =
                            Convert.ToString(row["Email"]);


                        // Mobile
                        worksheet.Cell(excelRow, 5).Value =
                            Convert.ToString(row["MobileNumber"]);


                        // Country
                        worksheet.Cell(excelRow, 6).Value =
                            Convert.ToString(row["Country"]);


                        // State
                        worksheet.Cell(excelRow, 7).Value =
                            Convert.ToString(row["State"]);


                        // District
                        worksheet.Cell(excelRow, 8).Value =
                            Convert.ToString(row["District"]);


                        // Course
                        worksheet.Cell(excelRow, 9).Value =
                            Convert.ToString(row["Course"]);


                        // Semester
                        worksheet.Cell(excelRow, 10).Value =
                            Convert.ToString(row["Semester"]);


                        // Registration Date
                        if (row["RegistrationDate"] != DBNull.Value)
                        {
                            worksheet.Cell(excelRow, 11).Value =
                                Convert.ToDateTime(
                                    row["RegistrationDate"]
                                );

                            worksheet.Cell(excelRow, 11)
                                .Style.DateFormat.Format =
                                "dd-mmm-yyyy hh:mm";
                        }


                        // =====================================
                        // PROFILE PHOTO
                        // =====================================

                        string photoPath =
                            Convert.ToString(
                                row["ProfilePhoto"]
                            );


                        if (!string.IsNullOrWhiteSpace(photoPath))
                        {
                            string relativePath =
                                photoPath
                                    .Replace("~", "")
                                    .TrimStart('/');


                            string physicalPath =
                                Server.MapPath(
                                    "~/" + relativePath
                                );


                            if (File.Exists(physicalPath))
                            {
                                try
                                {
                                    string extension =
                                        Path.GetExtension(physicalPath).ToLowerInvariant();

                                    XLPictureFormat pictureFormat;

                                    switch (extension)
                                    {
                                        case ".jpg":
                                        case ".jpeg":
                                            pictureFormat = XLPictureFormat.Jpeg;
                                            break;

                                        case ".png":
                                            pictureFormat = XLPictureFormat.Png;
                                            break;

                                        default:
                                            throw new Exception(
                                                "Unsupported profile photo format: " + extension
                                            );
                                    }

                                    using (FileStream imageStream =
                                        new FileStream(
                                            physicalPath,
                                            FileMode.Open,
                                            FileAccess.Read))
                                    {
                                        var picture =
                                            worksheet.AddPicture(
                                                imageStream,
                                                pictureFormat
                                            );

                                        picture.MoveTo(
                                            worksheet.Cell(excelRow, 2)
                                        );

                                        picture.WithSize(45, 45);
                                    }
                                }
                                catch (Exception imageEx)
                                {
                                    // Do not cancel the entire Excel export
                                    // just because one photo has a problem.
                                    worksheet.Cell(excelRow, 2).Value =
                                        "Photo unavailable";

                                    System.Diagnostics.Debug.WriteLine(
                                        "Photo export error: " +
                                        physicalPath +
                                        " - " +
                                        imageEx.Message
                                    );
                                }
                            }
                            else
                            {
                                worksheet.Cell(excelRow, 2).Value =
                                    "No Photo";
                            }
                        }


                        // Give photo enough vertical space
                        worksheet.Row(excelRow).Height = 42;


                        // Vertically center cells
                        worksheet
                            .Row(excelRow)
                            .Style
                            .Alignment
                            .Vertical =
                            XLAlignmentVerticalValues.Center;


                        excelRow++;
                    }


                    // =====================================
                    // COLUMN WIDTHS
                    // =====================================

                    worksheet.Column(1).Width = 12;

                    worksheet.Column(2).Width = 12;

                    worksheet.Column(3).Width = 22;

                    worksheet.Column(4).Width = 30;

                    worksheet.Column(5).Width = 18;

                    worksheet.Column(6).Width = 15;

                    worksheet.Column(7).Width = 18;

                    worksheet.Column(8).Width = 18;

                    worksheet.Column(9).Width = 14;

                    worksheet.Column(10).Width = 12;

                    worksheet.Column(11).Width = 22;


                    // =====================================
                    // TABLE BORDERS
                    // =====================================

                    var dataRange =
                        worksheet.Range(
                            4,
                            1,
                            excelRow - 1,
                            11
                        );


                    dataRange.Style.Border.TopBorder =
                        XLBorderStyleValues.Thin;

                    dataRange.Style.Border.BottomBorder =
                        XLBorderStyleValues.Thin;

                    dataRange.Style.Border.LeftBorder =
                        XLBorderStyleValues.Thin;

                    dataRange.Style.Border.RightBorder =
                        XLBorderStyleValues.Thin;


                    // Center selected columns
                    worksheet.Column(1)
                        .Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    worksheet.Column(2)
                        .Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;

                    worksheet.Column(10)
                        .Style.Alignment.Horizontal =
                        XLAlignmentHorizontalValues.Center;


                    // =====================================
                    // CREATE REAL XLSX
                    // =====================================

                    using (MemoryStream stream =
                        new MemoryStream())
                    {
                        workbook.SaveAs(stream);

                        byte[] fileBytes =
                            stream.ToArray();


                        Response.Clear();

                        Response.Buffer = true;

                        Response.ContentType =
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";


                        string fileName =
                            "StudentRecords_" +
                            DateTime.Now.ToString(
                                "yyyyMMdd_HHmmss"
                            ) +
                            ".xlsx";


                        Response.AddHeader(
                            "Content-Disposition",
                            "attachment; filename=" +
                            fileName
                        );


                        Response.BinaryWrite(fileBytes);

                        Response.Flush();


                        HttpContext.Current
                            .ApplicationInstance
                            .CompleteRequest();
                    }
                }
            }
            catch (Exception ex)
            {
                lblGridMessage.ForeColor =
                    System.Drawing.Color.Red;

                lblGridMessage.Text =
                    "Excel export failed: " +
                    ex.Message;
            }
        }
    }
}