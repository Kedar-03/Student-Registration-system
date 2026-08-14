<%@ Page Title="Admin Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="Student_Registration_system.AdminDashboard" %>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>


    /* Remove white background/panel around Admin Dashboard */
#MainContent {
    background: transparent !important;
}

.admin-dashboard {
    background: transparent !important;
}
    /* =========================================================
       ADMIN DASHBOARD
    ========================================================= */

    .admin-dashboard {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
        color: #0f172a;
    }

    
    /* =========================================================
       HEADER
    ========================================================= */

    .admin-header {
    display: flex;
    align-items: center;
    justify-content: space-between;
    gap: 25px;

    padding: 30px 35px;
    margin-bottom: 28px;

    background: linear-gradient(
        135deg,
        #172554 0%,
        #1e40af 100%
    );

    border-radius: 16px;

    box-shadow:
        0 10px 25px rgba(15, 23, 42, 0.20);

    color: white;
}

    .admin-header-content {
        flex: 1;
    }


    .admin-header h1 {
    margin: 0 0 8px;

    font-size: 32px;

    font-weight: 700;

    letter-spacing: -0.5px;

    color: #ffffff !important;
}


    .admin-header p {
    margin: 0;

    color: #dbeafe !important;

    font-size: 15px;
}


    .admin-header-actions {
        display: flex;

        align-items: center;

        gap: 10px;

        flex-shrink: 0;
    }


    .logout-btn {
        border: none;

        padding: 11px 22px;

        border-radius: 9px;

        background: #ef4444;

        color: white;

        font-size: 14px;

        font-weight: 600;

        cursor: pointer;

        transition: 0.25s;
    }


    .logout-btn:hover {
        background: #dc2626;

        transform: translateY(-1px);
    }


    .test-email-btn {
        border: 1px solid #cbd5e1;

        padding: 10px 16px;

        border-radius: 9px;

        background: white;

        color: #334155;

        font-size: 13px;

        font-weight: 600;

        cursor: pointer;

        transition: 0.25s;
    }


    .test-email-btn:hover {
        background: #f8fafc;

        transform: translateY(-1px);
    }


    /* =========================================================
       SECTION TITLE
    ========================================================= */

    .section-heading {
        display: flex;

        align-items: center;

        justify-content: space-between;

        margin-bottom: 15px;
    }


    .section-heading h2 {
        margin: 0;

        font-size: 21px;

        font-weight: 700;

        color: #0f172a;
    }


    .section-heading span {
        color: #64748b;

        font-size: 13px;
    }


    /* =========================================================
       STATISTICS GRID
    ========================================================= */

    .stats-grid {
        display: grid;

        grid-template-columns:
            repeat(4, 1fr);

        gap: 18px;

        margin-bottom: 30px;
    }


    .stat-card {
        position: relative;

        min-height: 175px;

        padding: 24px;

        background: white;

        border: 1px solid #e2e8f0;

        border-radius: 16px;

        box-shadow:
            0 7px 20px
            rgba(15, 23, 42, 0.07);

        overflow: hidden;

        transition:
            transform 0.25s ease,
            box-shadow 0.25s ease;
    }


    .stat-card::before {
        content: "";

        position: absolute;

        top: 0;
        left: 0;

        width: 100%;

        height: 4px;

        background: #2563eb;
    }


    .stat-card:hover {
        transform: translateY(-5px);

        box-shadow:
            0 14px 30px
            rgba(15, 23, 42, 0.12);
    }


    .stat-card:nth-child(2)::before {
        background: #10b981;
    }


    .stat-card:nth-child(3)::before {
        background: #f59e0b;
    }


    .stat-card:nth-child(4)::before {
        background: #8b5cf6;
    }


    .stat-card:nth-child(5)::before {
        background: #10b981;
    }


    .stat-card:nth-child(6)::before {
        background: #ef4444;
    }


    .stat-top {
        display: flex;

        align-items: center;

        justify-content: space-between;

        margin-bottom: 18px;
    }


    .stat-icon {
        width: 48px;

        height: 48px;

        display: flex;

        align-items: center;

        justify-content: center;

        border-radius: 13px;

        font-size: 22px;
    }


    .stat-icon.blue {
        background: #eff6ff;
        color: #2563eb;
    }


    .stat-icon.green {
        background: #ecfdf5;
        color: #059669;
    }


    .stat-icon.orange {
        background: #fff7ed;
        color: #ea580c;
    }


    .stat-icon.purple {
        background: #f5f3ff;
        color: #7c3aed;
    }


    .stat-icon.red {
        background: #fef2f2;
        color: #dc2626;
    }


    .stat-label {
        margin: 0;

        color: #64748b;

        font-size: 14px;

        font-weight: 600;
    }


    .stat-number {
        display: block;

        margin-top: 8px;

        font-size: 34px;

        line-height: 1;

        font-weight: 750;

        color: #2563eb;
    }


    .green-text {
        color: #059669 !important;
    }


    .orange-text {
        color: #ea580c !important;
    }


    .purple-text {
        color: #7c3aed !important;
    }


    .red-text {
        color: #dc2626 !important;
    }


    /* =========================================================
       QUICK ACTIONS
    ========================================================= */

    .quick-actions-panel {
        background: white;

        border: 1px solid #e2e8f0;

        border-radius: 18px;

        padding: 28px 30px;

        box-shadow:
            0 8px 25px
            rgba(15, 23, 42, 0.07);
    }


    .quick-actions-header {
        display: flex;

        align-items: center;

        justify-content: space-between;

        margin-bottom: 22px;

        padding-bottom: 18px;

        border-bottom:
            1px solid #e2e8f0;
    }


    .quick-actions-title {
        display: flex;

        align-items: center;

        gap: 12px;
    }


    .quick-actions-icon {
        width: 42px;

        height: 42px;

        display: flex;

        align-items: center;

        justify-content: center;

        border-radius: 11px;

        background: #eff6ff;

        color: #2563eb;

        font-size: 20px;
    }


    .quick-actions-header h2 {
        margin: 0;

        font-size: 21px;

        font-weight: 700;

        color: #0f172a;
    }


    .quick-actions-header p {
        margin: 3px 0 0;

        color: #64748b;

        font-size: 13px;
    }


    .action-buttons {
        display: grid;

        grid-template-columns:
            repeat(4, 1fr);

        gap: 14px;
    }


    .action-btn {
        width: 100%;

        min-height: 50px;

        border: none;

        border-radius: 10px;

        background: #2563eb;

        color: white;

        font-size: 14px;

        font-weight: 600;

        cursor: pointer;

        transition:
            background 0.25s ease,
            transform 0.25s ease,
            box-shadow 0.25s ease;
    }


    .action-btn:hover {
        background: #1d4ed8;

        transform: translateY(-2px);

        box-shadow:
            0 7px 15px
            rgba(37, 99, 235, 0.25);
    }


    /* Different action colors */

    #MainContent_btnStudents {
        background: #2563eb;
    }


    #MainContent_btnCandidateApproval {
        background: #7c3aed;
    }


    #MainContent_btnCreateAdmin {
        background: #0f766e;
    }


    #MainContent_btnAdvertisement {
        background: #ea580c;
    }


    #MainContent_btnStudents:hover {
        background: #1d4ed8;
    }


    #MainContent_btnCandidateApproval:hover {
        background: #6d28d9;
    }


    #MainContent_btnCreateAdmin:hover {
        background: #115e59;
    }


    #MainContent_btnAdvertisement:hover {
        background: #c2410c;
    }


    /* =========================================================
       RESPONSIVE
    ========================================================= */

    @media (max-width: 1050px) {

        .stats-grid {
            grid-template-columns:
                repeat(3, 1fr);
        }


        .action-buttons {
            grid-template-columns:
                repeat(2, 1fr);
        }
    }


    @media (max-width: 768px) {

        .admin-dashboard {
            margin-top: 20px;

            padding:
                0 15px;
        }


        .admin-header {
            flex-direction: column;

            align-items: flex-start;

            padding: 25px;
        }


        .admin-header-actions {
            width: 100%;
        }


        .logout-btn,
        .test-email-btn {
            flex: 1;
        }


        .stats-grid {
            grid-template-columns:
                repeat(2, 1fr);
        }


        .quick-actions-panel {
            padding: 22px;
        }
    }


    @media (max-width: 500px) {

        .stats-grid {
            grid-template-columns: 1fr;
        }


        .action-buttons {
            grid-template-columns: 1fr;
        }


        .admin-header h1 {
            font-size: 26px;
        }


        .admin-header-actions {
            flex-direction: column;
        }


        .logout-btn,
        .test-email-btn {
            width: 100%;
        }
    }

    .timetable-btn {
    background: #0891b2 !important;
}

.timetable-btn:hover {
    background: #0e7490 !important;
}

</style>


<div class="admin-dashboard">


    <!-- =====================================================
         HEADER
    ====================================================== -->

    <div class="admin-header">

        <div class="admin-header-content">

            <h1>
                Administrator Dashboard
            </h1>

            <p>
                Welcome,
                <asp:Label
                    ID="lblAdminName"
                    runat="server" />
                !
            </p>

        </div>


        <div class="admin-header-actions">

            <asp:Button
                ID="btnTestEmail"
                runat="server"
                Text="Test Email"
                CssClass="test-email-btn"
                OnClick="btnTestEmail_Click" />

            <asp:Button
                ID="btnLogout"
                runat="server"
                Text="Logout"
                CssClass="logout-btn"
                OnClick="btnLogout_Click" />

        </div>

    </div>


    <!-- =====================================================
         STATISTICS
    ====================================================== -->

    <div class="section-heading">

        <h2>
            System Overview
        </h2>

        <span>
            Current registration statistics
        </span>

    </div>


    <div class="stats-grid">



        <div class="stat-card">

            <div class="stat-top">

                <div class="stat-icon blue">
                    👥
                </div>

            </div>

            <p class="stat-label">
                Total Registered
            </p>

            <asp:Label
                ID="lblTotalStudents"
                runat="server"
                CssClass="stat-number" />

        </div>



        <div class="stat-card">

            <div class="stat-top">

                <div class="stat-icon green">
                    ✓
                </div>

            </div>

            <p class="stat-label">
                Active Students
            </p>

            <asp:Label
                ID="lblActiveStudents"
                runat="server"
                CssClass="stat-number green-text" />

        </div>



        <div class="stat-card">

            <div class="stat-top">

                <div class="stat-icon orange">
                    −
                </div>

            </div>

            <p class="stat-label">
                Inactive Students
            </p>

            <asp:Label
                ID="lblInactiveStudents"
                runat="server"
                CssClass="stat-number orange-text" />

        </div>



        <div class="stat-card">

            <div class="stat-top">

                <div class="stat-icon purple">
                    📋
                </div>

            </div>

            <p class="stat-label">
                Pending Approval
            </p>

            <asp:Label
                ID="lblPending"
                runat="server"
                CssClass="stat-number purple-text" />

        </div>



        <div class="stat-card">

            <div class="stat-top">

                <div class="stat-icon green">
                    ✓
                </div>

            </div>

            <p class="stat-label">
                Approved
            </p>

            <asp:Label
                ID="lblApproved"
                runat="server"
                CssClass="stat-number green-text" />

        </div>



        <div class="stat-card">

            <div class="stat-top">

                <div class="stat-icon red">
                    ×
                </div>

            </div>

            <p class="stat-label">
                Rejected
            </p>

            <asp:Label
                ID="lblRejected"
                runat="server"
                CssClass="stat-number red-text" />

        </div>


    </div>


    <!-- =====================================================
         QUICK ACTIONS
    ====================================================== -->

    <div class="quick-actions-panel">

        <div class="quick-actions-header">

            <div class="quick-actions-title">

                <div class="quick-actions-icon">
                    ⚡
                </div>

                <div>

                    <h2>
                        Quick Actions
                    </h2>

                    <p>
                        Frequently used administration tools
                    </p>

                </div>

            </div>

        </div>


        <div class="action-buttons">

    <asp:Button
        ID="btnStudents"
        runat="server"
        Text="Manage Students"
        CssClass="action-btn"
        PostBackUrl="~/Students.aspx" />


    <asp:Button
        ID="btnCandidateApproval"
        runat="server"
        Text="Candidate Approval"
        CssClass="action-btn"
        PostBackUrl="~/CandidateApproval.aspx" />


    <asp:Button
        ID="btnCreateAdmin"
        runat="server"
        Text="Create Admin"
        CssClass="action-btn"
        PostBackUrl="~/CreateAdmin.aspx" />


    <asp:Button
        ID="btnAdvertisement"
        runat="server"
        Text="Advertisement Management"
        CssClass="action-btn"
        PostBackUrl="~/AdvertisementManagement.aspx" />


    <asp:Button
        ID="btnTimetable"
        runat="server"
        Text="Timetable Management"
        CssClass="action-btn timetable-btn"
        PostBackUrl="~/TimetableManagement.aspx" />

</div>


    </div>


</div>

</asp:Content>