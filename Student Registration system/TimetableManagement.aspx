<%@ Page
    Title="Timetable Management"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="TimetableManagement.aspx.cs"
    Inherits="Student_Registration_system.TimetableManagement"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    /* =====================================================
       TIMETABLE MANAGEMENT
    ===================================================== */

    .timetable-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }


    /* =====================================================
       HEADER
    ===================================================== */

    .timetable-header {
        position: relative;
        padding: 35px 40px;
        margin-bottom: 30px;
        border-radius: 18px;

        background:
            linear-gradient(
                135deg,
                #0f172a 0%,
                #164e63 100%
            );

        color: white;

        box-shadow:
            0 12px 30px
            rgba(15, 23, 42, 0.18);

        overflow: hidden;
    }


    .timetable-header::after {
        content: "";

        position: absolute;

        width: 220px;
        height: 220px;

        right: -80px;
        top: -100px;

        border-radius: 50%;

        background:
            rgba(255,255,255,0.06);
    }


    .timetable-header-content {
        position: relative;
        z-index: 2;
    }


    .timetable-header-badge {
        display: inline-flex;
        align-items: center;
        gap: 8px;

        padding: 7px 14px;
        margin-bottom: 12px;

        border-radius: 50px;

        background:
            rgba(255,255,255,0.10);

        color: #bae6fd;

        font-size: 12px;
        font-weight: 600;

        text-transform: uppercase;
        letter-spacing: 1px;
    }


    .timetable-header h1 {
        margin: 0 0 10px;

        font-size: 32px;
        font-weight: 700;

        color: white;
    }


    .timetable-header p {
        max-width: 720px;

        margin: 0;

        color: #cbd5e1;

        font-size: 15px;
        line-height: 1.6;
    }


    /* =====================================================
       SECTION TITLE
    ===================================================== */

    .section-title {
        margin-bottom: 18px;
    }


    .section-title h2 {
        margin: 0 0 5px;

        font-size: 22px;
        font-weight: 700;

        color: #0f172a;
    }


    .section-title p {
        margin: 0;

        color: #64748b;

        font-size: 14px;
    }


    /* =====================================================
       MANAGEMENT GRID
    ===================================================== */

    .management-grid {
        display: grid;

        grid-template-columns:
            repeat(3, 1fr);

        gap: 18px;

        margin-bottom: 35px;
    }


    /* =====================================================
       MANAGEMENT CARD
    ===================================================== */

    .management-card {
        position: relative;

        min-height: 205px;

        padding: 27px;

        background: white;

        border: 1px solid #e2e8f0;

        border-radius: 16px;

        box-shadow:
            0 7px 22px
            rgba(15, 23, 42, 0.06);

        overflow: hidden;

        transition:
            transform 0.25s ease,
            box-shadow 0.25s ease,
            border-color 0.25s ease;
    }


    .management-card::before {
        content: "";

        position: absolute;

        left: 0;
        top: 0;

        width: 100%;
        height: 4px;

        background: #0891b2;
    }


    .management-card:hover {
        transform:
            translateY(-5px);

        border-color:
            #bae6fd;

        box-shadow:
            0 15px 32px
            rgba(15, 23, 42, 0.11);
    }


    /* =====================================================
       ICON
    ===================================================== */

    .management-icon {
        width: 52px;
        height: 52px;

        display: flex;

        align-items: center;
        justify-content: center;

        margin-bottom: 18px;

        border-radius: 13px;

        background: #ecfeff;

        color: #0891b2;

        font-size: 24px;
    }


    .management-card h3 {
        margin: 0 0 8px;

        font-size: 18px;
        font-weight: 700;

        color: #0f172a;
    }


    .management-card p {
        min-height: 43px;

        margin: 0 0 20px;

        color: #64748b;

        font-size: 13px;

        line-height: 1.6;
    }


    /* =====================================================
       CARD BUTTON
    ===================================================== */

    .management-btn {
        display: inline-flex;

        align-items: center;

        gap: 7px;

        padding: 9px 15px;

        border: none;

        border-radius: 8px;

        background: #0891b2;

        color: white;

        font-size: 13px;

        font-weight: 600;

        text-decoration: none;

        transition:
            background 0.2s ease,
            transform 0.2s ease;
    }


    .management-btn:hover {
        background: #0e7490;

        color: white;

        transform:
            translateY(-1px);
    }


    /* =====================================================
       ROOMS CARD BUTTON GROUP
    ===================================================== */

    .room-actions {
        display: flex;

        flex-wrap: wrap;

        gap: 8px;

        margin-top: 2px;
    }


    .room-management-btn {
        background: #ea580c;
    }


    .room-management-btn:hover {
        background: #c2410c;
    }


    .room-availability-btn {
        background: #059669;
    }


    .room-availability-btn:hover {
        background: #047857;
    }


    /* =====================================================
       DIFFERENT CARD COLORS
    ===================================================== */

    .card-academic::before {
        background: #2563eb;
    }

    .card-academic .management-icon {
        background: #eff6ff;
        color: #2563eb;
    }

    .card-academic .management-btn {
        background: #2563eb;
    }


    .card-schedule::before {
        background: #7c3aed;
    }

    .card-schedule .management-icon {
        background: #f5f3ff;
        color: #7c3aed;
    }

    .card-schedule .management-btn {
        background: #7c3aed;
    }


    .card-faculty::before {
        background: #059669;
    }

    .card-faculty .management-icon {
        background: #ecfdf5;
        color: #059669;
    }

    .card-faculty .management-btn {
        background: #059669;
    }


    .card-room::before {
        background: #ea580c;
    }

    .card-room .management-icon {
        background: #fff7ed;
        color: #ea580c;
    }


    .card-generate::before {
        background: #dc2626;
    }

    .card-generate .management-icon {
        background: #fef2f2;
        color: #dc2626;
    }

    .card-generate .management-btn {
        background: #dc2626;
    }


    .card-view::before {
        background: #0891b2;
    }

    .card-view .management-icon {
        background: #ecfeff;
        color: #0891b2;
    }

    .card-view .management-btn {
        background: #0891b2;
    }


    /* =====================================================
       WORKFLOW SECTION
    ===================================================== */

    .workflow-panel {
        padding: 28px 30px;

        background: white;

        border: 1px solid #e2e8f0;

        border-radius: 18px;

        box-shadow:
            0 8px 25px
            rgba(15, 23, 42, 0.06);
    }


    .workflow-header {
        display: flex;

        align-items: center;

        gap: 13px;

        margin-bottom: 25px;
    }


    .workflow-icon {
        width: 44px;
        height: 44px;

        display: flex;

        align-items: center;
        justify-content: center;

        border-radius: 11px;

        background: #f0fdf4;

        color: #059669;

        font-size: 20px;
    }


    .workflow-header h2 {
        margin: 0;

        font-size: 21px;
        font-weight: 700;

        color: #0f172a;
    }


    .workflow-header p {
        margin: 3px 0 0;

        color: #64748b;

        font-size: 13px;
    }


    .workflow {
        display: flex;

        align-items: center;

        justify-content: space-between;

        gap: 10px;
    }


    .workflow-step {
        flex: 1;

        text-align: center;
    }


    .workflow-number {
        width: 42px;
        height: 42px;

        margin: 0 auto 10px;

        display: flex;

        align-items: center;
        justify-content: center;

        border-radius: 50%;

        background: #ecfeff;

        color: #0891b2;

        font-size: 15px;
        font-weight: 700;
    }


    .workflow-step strong {
        display: block;

        margin-bottom: 4px;

        color: #334155;

        font-size: 13px;
    }


    .workflow-step span {
        display: block;

        color: #94a3b8;

        font-size: 11px;
    }


    .workflow-arrow {
        color: #cbd5e1;

        font-size: 20px;

        flex-shrink: 0;
    }


    /* =====================================================
       RESPONSIVE
    ===================================================== */

    @media (max-width: 1000px) {

        .management-grid {
            grid-template-columns:
                repeat(2, 1fr);
        }


        .workflow {
            flex-wrap: wrap;
        }


        .workflow-step {
            min-width: 120px;
        }
    }


    @media (max-width: 700px) {

        .timetable-page {
            margin-top: 20px;

            padding:
                0 15px;
        }


        .timetable-header {
            padding:
                28px 24px;
        }


        .timetable-header h1 {
            font-size: 27px;
        }


        .management-grid {
            grid-template-columns: 1fr;
        }


        .workflow-panel {
            padding:
                24px 20px;
        }


        .workflow {
            flex-direction: column;

            gap: 18px;
        }


        .workflow-arrow {
            transform:
                rotate(90deg);
        }


        .room-actions {
            flex-direction: column;
            align-items: flex-start;
        }


        .room-actions .management-btn {
            width: auto;
        }
    }

</style>


<div class="timetable-page">


    <!-- =====================================================
         PAGE HEADER
    ====================================================== -->

    <div class="timetable-header">

        <div class="timetable-header-content">

            <div class="timetable-header-badge">

                <span>▦</span>

                Academic Scheduling

            </div>


            <h1>
                Timetable Management
            </h1>


            <p>
                Configure academic structures, working schedules,
                faculty availability, classrooms and laboratories,
                then generate and manage conflict-free timetables.
            </p>

        </div>

    </div>


    <!-- =====================================================
         MANAGEMENT MODULES
    ===================================================== -->

    <div class="section-title">

        <h2>
            Timetable Configuration
        </h2>

        <p>
            Configure the information required for timetable
            generation and management.
        </p>

    </div>


    <div class="management-grid">


        <!-- =================================================
             ACADEMIC SETUP
        ================================================== -->

        <div class="management-card card-academic">

            <div class="management-icon">
                🎓
            </div>

            <h3>
                Academic Setup
            </h3>

            <p>
                Configure academic years, institutes, courses,
                semesters, divisions, subjects and subject types.
            </p>

            <a
                href="AcademicSetup.aspx"
                class="management-btn">

                Configure

                <span>→</span>

            </a>

        </div>


        <!-- =================================================
             WORKING SCHEDULE
        ================================================== -->

        <div class="management-card card-schedule">

            <div class="management-icon">
                🕐
            </div>

            <h3>
                Working Schedule
            </h3>

            <p>
                Define working days, periods, timings,
                breaks and maximum classes per day.
            </p>

            <a
                href="WorkingSchedule.aspx"
                class="management-btn">

                Configure

                <span>→</span>

            </a>

        </div>


        <!-- =================================================
             FACULTY
        ================================================== -->

        <div class="management-card card-faculty">

            <div class="management-icon">
                👨‍🏫
            </div>

            <h3>
                Faculty & Availability
            </h3>

            <p>
                Manage faculty members, assigned subjects,
                classes and available days and periods.
            </p>

            <a
                href="FacultyAvailability.aspx"
                class="management-btn">

                Manage

                <span>→</span>

            </a>

        </div>


        <!-- =================================================
             ROOMS & LABORATORIES
        ================================================== -->

        <div class="management-card card-room">

            <div class="management-icon">
                🏫
            </div>

            <h3>
                Rooms & Laboratories
            </h3>

            <p>
                Manage classrooms, laboratories, capacities,
                buildings and room availability.
            </p>

            <div class="room-actions">

                <a
                    href="RoomManagement.aspx"
                    class="management-btn room-management-btn">

                    Manage Rooms

                    <span>→</span>

                </a>

                <a
                    href="RoomAvailability.aspx"
                    class="management-btn room-availability-btn">

                    Room Availability

                    <span>→</span>

                </a>

            </div>

        </div>


        <!-- =================================================
             GENERATE
        ================================================== -->

        <div class="management-card card-generate">

            <div class="management-icon">
                ⚙
            </div>

            <h3>
                Generate Timetable
            </h3>

            <p>
                Automatically generate a timetable using
                faculty, room, class and subject constraints.
            </p>

            <a
                href="GenerateTimetable.aspx"
                class="management-btn">

                Generate

                <span>→</span>

            </a>

        </div>


        <!-- =================================================
             VIEW / EDIT
        ================================================== -->

        <div class="management-card card-view">

            <div class="management-icon">
                ▦
            </div>

            <h3>
                View & Edit Timetable
            </h3>

            <p>
                View generated schedules, detect conflicts,
                manually edit slots and perform valid swaps.
            </p>

            <!-- FIXED LINK -->
            <a
                href="ViewTimetable.aspx"
                class="management-btn">

                Open Timetable

                <span>→</span>

            </a>

        </div>


    </div>


    <!-- =====================================================
         WORKFLOW
    ===================================================== -->

    <div class="workflow-panel">

        <div class="workflow-header">

            <div class="workflow-icon">
                ✓
            </div>

            <div>

                <h2>
                    Timetable Generation Workflow
                </h2>

                <p>
                    The system uses configured data and constraints
                    before generating the timetable.
                </p>

            </div>

        </div>


        <div class="workflow">


            <div class="workflow-step">

                <div class="workflow-number">
                    1
                </div>

                <strong>
                    Academic Setup
                </strong>

                <span>
                    Classes & Subjects
                </span>

            </div>


            <div class="workflow-arrow">
                →
            </div>


            <div class="workflow-step">

                <div class="workflow-number">
                    2
                </div>

                <strong>
                    Schedule
                </strong>

                <span>
                    Days & Periods
                </span>

            </div>


            <div class="workflow-arrow">
                →
            </div>


            <div class="workflow-step">

                <div class="workflow-number">
                    3
                </div>

                <strong>
                    Resources
                </strong>

                <span>
                    Faculty & Rooms
                </span>

            </div>


            <div class="workflow-arrow">
                →
            </div>


            <div class="workflow-step">

                <div class="workflow-number">
                    4
                </div>

                <strong>
                    Constraints
                </strong>

                <span>
                    Conflict Validation
                </span>

            </div>


            <div class="workflow-arrow">
                →
            </div>


            <div class="workflow-step">

                <div class="workflow-number">
                    5
                </div>

                <strong>
                    Timetable
                </strong>

                <span>
                    Generate & Manage
                </span>

            </div>


        </div>

    </div>


</div>

</asp:Content>