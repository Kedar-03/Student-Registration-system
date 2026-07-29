using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Student_Registration_system
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UpdateNavigation();
        }


        private void UpdateNavigation()
        {
            bool isLoggedIn =
                Session["StudentID"] != null;


            // Guest navigation
            phGuestNavigation.Visible =
                !isLoggedIn;


            // Student navigation
            phStudentNavigation.Visible =
                isLoggedIn;


            if (isLoggedIn)
            {
                navBrand.InnerText =
                    "Student Portal";

                navBrand.HRef =
                    ResolveUrl("~/Dashboard.aspx");


                string studentName =
                    Convert.ToString(
                        Session["StudentName"]
                    );


                if (!string.IsNullOrWhiteSpace(studentName))
                {
                    // Show first name only
                    string[] nameParts =
                        studentName.Split(
                            new[] { ' ' },
                            StringSplitOptions.RemoveEmptyEntries
                        );


                    lblNavStudentName.Text =
                        nameParts.Length > 0
                            ? Server.HtmlEncode(nameParts[0])
                            : "Student";
                }
                else
                {
                    lblNavStudentName.Text =
                        "Student";
                }
            }
            else
            {
                navBrand.InnerText =
                    "Student Registration System";

                navBrand.HRef =
                    ResolveUrl("~/Registration.aspx");
            }
        }


        protected void btnNavLogout_Click(
            object sender,
            EventArgs e)
        {
            Session.Clear();

            Session.Abandon();

            Response.Redirect(
                "~/Login.aspx"
            );
        }
    }
}