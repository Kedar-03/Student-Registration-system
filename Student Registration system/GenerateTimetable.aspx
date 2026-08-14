<%@ Page
    Title="Generate Timetable"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="GenerateTimetable.aspx.cs"
    Inherits="Student_Registration_system.GenerateTimetable"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .generator-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }

    .generator-header {
        background: linear-gradient(135deg, #0f172a, #7c3aed);
        color: white;
        padding: 34px 40px;
        border-radius: 18px;
        margin-bottom: 28px;
        box-shadow: 0 12px 30px rgba(15,23,42,.16);
    }

    .generator-header h1 {
        margin: 0 0 8px;
        color: white;
        font-size: 30px;
    }

    .generator-header p {
        margin: 0;
        color: #ddd6fe;
        font-size: 14px;
        line-height: 1.6;
    }

    .generator-section {
        background: white;
        border: 1px solid #e2e8f0;
        border-radius: 16px;
        padding: 28px;
        margin-bottom: 25px;
        box-shadow: 0 8px 25px rgba(15,23,42,.06);
    }

    .section-heading {
        display: flex;
        align-items: center;
        gap: 12px;
        margin-bottom: 24px;
        padding-bottom: 15px;
        border-bottom: 1px solid #e2e8f0;
    }

    .section-icon {
        width: 44px;
        height: 44px;
        display: flex;
        align-items: center;
        justify-content: center;
        border-radius: 11px;
        background: #f5f3ff;
        color: #7c3aed;
        font-size: 21px;
    }

    .section-heading h2 {
        margin: 0;
        font-size: 20px;
        color: #0f172a;
    }

    .section-heading p {
        margin: 3px 0 0;
        font-size: 12px;
        color: #64748b;
    }

    .form-grid {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 18px;
    }

    .form-group {
        display: flex;
        flex-direction: column;
    }

    .form-group label {
        margin-bottom: 7px;
        font-size: 13px;
        font-weight: 600;
        color: #334155;
    }

    .form-control-custom {
        width: 100%;
        height: 43px;
        box-sizing: border-box;
        padding: 8px 12px;
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        background: white;
        color: #0f172a;
        font-size: 13px;
        outline: none;
    }

    .form-control-custom:focus {
        border-color: #7c3aed;
        box-shadow: 0 0 0 3px rgba(124,58,237,.10);
    }

    .selection-info {
        display: grid;
        grid-template-columns: repeat(3, 1fr);
        gap: 15px;
        margin-top: 22px;
    }

    .info-card {
        padding: 16px;
        border-radius: 10px;
        background: #f8fafc;
        border: 1px solid #e2e8f0;
    }

    .info-card span {
        display: block;
        color: #64748b;
        font-size: 11px;
        margin-bottom: 5px;
    }

    .info-card strong {
        color: #0f172a;
        font-size: 15px;
    }

    .form-actions {
        display: flex;
        gap: 10px;
        margin-top: 24px;
    }

    .btn-generate {
        border: none;
        border-radius: 8px;
        padding: 11px 22px;
        background: #7c3aed;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-generate:hover {
        background: #6d28d9;
    }

    .btn-reset {
        border: none;
        border-radius: 8px;
        padding: 11px 22px;
        background: #64748b;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .constraint-box {
        margin-top: 22px;
        padding: 17px 20px;
        border-radius: 10px;
        background: #f5f3ff;
        border: 1px solid #ddd6fe;
        color: #5b21b6;
        font-size: 13px;
        line-height: 1.7;
    }

    .constraint-box strong {
        color: #4c1d95;
    }

    .empty-message {
        padding: 25px;
        text-align: center;
        color: #64748b;
        background: #f8fafc;
        border-radius: 10px;
    }

    @media (max-width: 900px) {

        .form-grid,
        .selection-info {
            grid-template-columns: repeat(2, 1fr);
        }

    }

    @media (max-width: 600px) {

        .generator-page {
            padding: 0 15px;
        }

        .generator-header {
            padding: 25px;
        }

        .generator-header h1 {
            font-size: 25px;
        }

        .generator-section {
            padding: 20px;
        }

        .form-grid,
        .selection-info {
            grid-template-columns: 1fr;
        }

    }

</style>


<div class="generator-page">

    <!-- HEADER -->

    <div class="generator-header">

        <h1>
            Automatic Timetable Generation
        </h1>

        <p>
            Generate an academic timetable using configured
            subjects, faculty availability, room availability,
            working schedules and scheduling constraints.
        </p>

    </div>


    <!-- SELECTION -->

    <div class="generator-section">

        <div class="section-heading">

            <div class="section-icon">
                ⚙
            </div>

            <div>

                <h2>
                    Select Timetable Configuration
                </h2>

                <p>
                    Select the academic structure for which
                    the timetable should be generated.
                </p>

            </div>

        </div>


        <div class="form-grid">


            <!-- ACADEMIC YEAR -->

            <div class="form-group">

                <label>
                    Academic Year
                </label>

                <asp:DropDownList
                    ID="ddlAcademicYear"
                    runat="server"
                    CssClass="form-control-custom"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlAcademicYear_SelectedIndexChanged">

                </asp:DropDownList>

            </div>


            <!-- INSTITUTE -->

            <div class="form-group">

                <label>
                    Institute
                </label>

                <asp:DropDownList
                    ID="ddlInstitute"
                    runat="server"
                    CssClass="form-control-custom"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlInstitute_SelectedIndexChanged">

                </asp:DropDownList>

            </div>


            <!-- DIVISION -->

            <div class="form-group">

                <label>
                    Division / Class
                </label>

                <asp:DropDownList
                    ID="ddlDivision"
                    runat="server"
                    CssClass="form-control-custom">

                </asp:DropDownList>

            </div>

        </div>


        <!-- INFORMATION -->

        <div class="selection-info">

            <div class="info-card">

                <span>
                    Course
                </span>

                <strong>
                    <asp:Label
                        ID="lblCourse"
                        runat="server"
                        Text="Not selected" />
                </strong>

            </div>


            <div class="info-card">

                <span>
                    Semester
                </span>

                <strong>
                    <asp:Label
                        ID="lblSemester"
                        runat="server"
                        Text="Not selected" />
                </strong>

            </div>


            <div class="info-card">

                <span>
                    Class Strength
                </span>

                <strong>
                    <asp:Label
                        ID="lblClassStrength"
                        runat="server"
                        Text="Not selected" />
                </strong>

            </div>

        </div>


        <!-- ACTIONS -->

        <div class="form-actions">

            <asp:Button
                ID="btnGenerate"
                runat="server"
                Text="Generate Timetable"
                CssClass="btn-generate"
                OnClick="btnGenerate_Click" />

            <asp:Button
                ID="btnReset"
                runat="server"
                Text="Reset"
                CssClass="btn-reset"
                CausesValidation="false"
                OnClick="btnReset_Click" />

        </div>


        <div class="constraint-box">

            <strong>
                Generation checks:
            </strong>

            Faculty availability, room availability,
            room capacity, laboratory requirements,
            subject weekly hours, class conflicts,
            faculty conflicts, room conflicts and break periods
            will be checked before assigning timetable slots.

        </div>

    </div>


    <!-- RESULT -->

    <asp:Panel
        ID="pnlResult"
        runat="server"
        Visible="false"
        CssClass="generator-section">

        <div class="section-heading">

            <div class="section-icon">
                📅
            </div>

            <div>

                <h2>
                    Generated Timetable
                </h2>

                <p>
                    Review the generated timetable before
                    proceeding to editing and conflict management.
                </p>

            </div>

        </div>


        <asp:GridView
            ID="gvGeneratedTimetable"
            runat="server"
            AutoGenerateColumns="true"
            CssClass="table table-bordered table-hover">

        </asp:GridView>

    </asp:Panel>


</div>

</asp:Content>