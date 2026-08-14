using System;
using System.Web.UI;

namespace Student_Registration_system
{
    public partial class TimetableManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Timetable Management landing page.
                // Configuration modules will be implemented
                // in the next phases.
            }
        }
    }
}