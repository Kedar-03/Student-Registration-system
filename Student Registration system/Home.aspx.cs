using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;

namespace Student_Registration_system
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAdvertisements();
                LoadActiveCandidates();
            }
        }


        // =========================================================
        // LOAD ADVERTISEMENTS
        // =========================================================

        private void LoadAdvertisements()
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;

            string query = @"
                SELECT
                    AdvertisementID,
                    Title,
                    Description,
                    ImagePath,
                    DisplayOrder,
                    IsActive
                FROM Advertisements
                WHERE IsActive = 1
                ORDER BY DisplayOrder ASC,
                         AdvertisementID ASC";


            DataTable dt = new DataTable();


            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }


            if (dt.Rows.Count == 0)
            {
                pnlCarousel.Visible = false;
                pnlNoBanner.Visible = true;

                litSlides.Text = "";
                litIndicators.Text = "";

                return;
            }


            pnlCarousel.Visible = true;
            pnlNoBanner.Visible = false;


            StringBuilder slides =
                new StringBuilder();

            StringBuilder indicators =
                new StringBuilder();


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];


                string title =
                    row["Title"] == DBNull.Value
                    ? ""
                    : row["Title"].ToString();

                string description =
                    row["Description"] == DBNull.Value
                    ? ""
                    : row["Description"].ToString();

                string imagePath =
                    row["ImagePath"] == DBNull.Value
                    ? ""
                    : row["ImagePath"].ToString();


                string imageUrl = "";


                if (!string.IsNullOrWhiteSpace(imagePath))
                {
                    imagePath =
                        imagePath.Trim();

                    if (imagePath.StartsWith("~/"))
                    {
                        imageUrl =
                            ResolveUrl(imagePath);
                    }
                    else if (imagePath.StartsWith("/"))
                    {
                        imageUrl =
                            ResolveUrl("~" + imagePath);
                    }
                    else
                    {
                        imageUrl =
                            ResolveUrl("~/" + imagePath);
                    }
                }


                string activeClass =
                    i == 0
                    ? "active"
                    : "";


                string safeTitle =
                    HttpUtility.HtmlEncode(title);

                string safeDescription =
                    HttpUtility.HtmlEncode(description);

                string safeImageUrl =
                    HttpUtility.HtmlAttributeEncode(imageUrl);


                slides.Append(@"
                    <div class='carousel-item " +
                    activeClass +
                    @"'>

                        <div class='hero-slide'>

                            <img
                                src='" + safeImageUrl + @"'
                                alt='" + safeTitle + @"'
                                onerror=""this.style.display='none';"" />

                            <div class='hero-overlay'>

                                <div class='hero-title'>
                                    " + safeTitle + @"
                                </div>

                                <div class='hero-description'>
                                    " + safeDescription + @"
                                </div>

                            </div>

                        </div>

                    </div>
                ");


                indicators.Append(@"
                    <button
                        type='button'
                        data-bs-target='#pnlCarousel'
                        data-bs-slide-to='" + i + @"'
                        class='" + activeClass + @"'
                        aria-current='" +
                        (i == 0 ? "true" : "false") +
                        @"'
                        aria-label='Slide " +
                        (i + 1) +
                        @"'>
                    </button>
                ");
            }


            litSlides.Text =
                slides.ToString();

            litIndicators.Text =
                indicators.ToString();
        }


        // =========================================================
        // LOAD ACTIVE CANDIDATES
        // =========================================================

        private void LoadActiveCandidates()
        {
            string connectionString =
                ConfigurationManager
                .ConnectionStrings["StudentDBConnection"]
                .ConnectionString;


            string query = @"
                SELECT
                    StudentID,
                    FullName,
                    Course,
                    Semester,
                    ProfilePhoto,
                    ApprovalStatus,
                    AccountStatus
                FROM Students
                WHERE ApprovalStatus = 'Approved'
                  AND AccountStatus = 'Active'
                ORDER BY StudentID ASC";


            DataTable dt = new DataTable();


            using (SqlConnection con =
                new SqlConnection(connectionString))
            {
                using (SqlDataAdapter da =
                    new SqlDataAdapter(query, con))
                {
                    da.Fill(dt);
                }
            }


            // =====================================================
            // NO ACTIVE CANDIDATES
            // =====================================================

            if (dt.Rows.Count == 0)
            {
                pnlCandidateCarousel.Visible = false;
                pnlNoCandidates.Visible = true;

                litCandidateSlides.Text = "";
                litCandidateIndicators.Text = "";

                return;
            }


            // =====================================================
            // CANDIDATES AVAILABLE
            // =====================================================

            pnlCandidateCarousel.Visible = true;
            pnlNoCandidates.Visible = false;


            StringBuilder slides =
                new StringBuilder();

            StringBuilder indicators =
                new StringBuilder();


            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row =
                    dt.Rows[i];


                // ================================================
                // VALUES
                // ================================================

                string studentID =
                    row["StudentID"] == DBNull.Value
                    ? ""
                    : row["StudentID"].ToString();

                string fullName =
                    row["FullName"] == DBNull.Value
                    ? ""
                    : row["FullName"].ToString();

                string course =
                    row["Course"] == DBNull.Value
                    ? ""
                    : row["Course"].ToString();

                string semester =
                    row["Semester"] == DBNull.Value
                    ? ""
                    : row["Semester"].ToString();

                string profilePhoto =
                    row["ProfilePhoto"] == DBNull.Value
                    ? ""
                    : row["ProfilePhoto"].ToString();


                // ================================================
                // IMAGE
                // ================================================

                string imageUrl;


                if (string.IsNullOrWhiteSpace(profilePhoto))
                {
                    imageUrl =
                        ResolveUrl(
                            "~/Images/default-student.png");
                }
                else
                {
                    profilePhoto =
                        profilePhoto.Trim();


                    if (profilePhoto.StartsWith("~/"))
                    {
                        imageUrl =
                            ResolveUrl(profilePhoto);
                    }
                    else if (profilePhoto.StartsWith("/"))
                    {
                        imageUrl =
                            ResolveUrl("~" + profilePhoto);
                    }
                    else
                    {
                        imageUrl =
                            ResolveUrl("~/" + profilePhoto);
                    }
                }


                // ================================================
                // HTML ENCODING
                // ================================================

                string safeStudentID =
                    HttpUtility.HtmlEncode(studentID);

                string safeFullName =
                    HttpUtility.HtmlEncode(fullName);

                string safeCourse =
                    HttpUtility.HtmlEncode(course);

                string safeSemester =
                    HttpUtility.HtmlEncode(semester);

                string safeImageUrl =
                    HttpUtility.HtmlAttributeEncode(imageUrl);


                // ================================================
                // ACTIVE SLIDE
                // ================================================

                string activeClass =
                    i == 0
                    ? "active"
                    : "";


                // ================================================
                // CANDIDATE CARD
                // ================================================

                slides.Append(@"
                    <div class='carousel-item " +
                    activeClass +
                    @"'>

                        <div class='candidate-card'>

                            <div
                                class='candidate-image-wrapper'>

                                <img
                                    src='" +
                                    safeImageUrl +
                                    @"'
                                    class='candidate-image'
                                    alt='" +
                                    safeFullName +
                                    @"'
                                    onerror=""this.src='" +
                                    ResolveUrl(
                                        "~/Images/default-student.png") +
                                    @"';"" />

                            </div>


                            <div class='candidate-name'>
                                " +
                                safeFullName +
                                @"
                            </div>


                            <div
                                class='candidate-info'>

                                <span
                                    class='candidate-tag'>

                                    <i
                                        class='bi bi-mortarboard-fill'>
                                    </i>

                                    " +
                                    safeCourse +
                                    @"

                                </span>


                                <span
                                    class='candidate-tag'>

                                    <i
                                        class='bi bi-bookmark-fill'>
                                    </i>

                                    Semester " +
                                    safeSemester +
                                    @"

                                </span>

                            </div>


                            <div
                                class='candidate-details'>


                                <div
                                    class='candidate-detail-row'>

                                    <span
                                        class='candidate-detail-label'>

                                        Student ID

                                    </span>

                                    <span
                                        class='candidate-detail-value'>

                                        " +
                                        safeStudentID +
                                        @"

                                    </span>

                                </div>


                                <div
                                    class='candidate-detail-row'>

                                    <span
                                        class='candidate-detail-label'>

                                        Course

                                    </span>

                                    <span
                                        class='candidate-detail-value'>

                                        " +
                                        safeCourse +
                                        @"

                                    </span>

                                </div>


                                <div
                                    class='candidate-detail-row'>

                                    <span
                                        class='candidate-detail-label'>

                                        Status

                                    </span>

                                    <span
                                        class='candidate-detail-value'
                                        style='color:#059669;'>

                                        <i
                                            class='bi bi-check-circle-fill'>
                                        </i>

                                        Active

                                    </span>

                                </div>


                            </div>

                        </div>

                    </div>
                ");


                // ================================================
                // INDICATOR
                // ================================================

                indicators.Append(@"
                    <button
                        type='button'
                        data-bs-target='#pnlCandidateCarousel'
                        data-bs-slide-to='" +
                        i +
                        @"'
                        class='" +
                        activeClass +
                        @"'
                        aria-current='" +
                        (i == 0
                            ? "true"
                            : "false") +
                        @"'
                        aria-label='Candidate " +
                        (i + 1) +
                        @"'>
                    </button>
                ");
            }


            // =====================================================
            // SEND TO PAGE
            // =====================================================

            litCandidateSlides.Text =
                slides.ToString();

            litCandidateIndicators.Text =
                indicators.ToString();
        }
    }
}