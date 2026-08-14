<%@ Page
    Title="Faculty Availability"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="FacultyAvailability.aspx.cs"
    Inherits="Student_Registration_system.FacultyAvailability"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .faculty-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }

    /* HEADER */

    .faculty-header {
        background:
            linear-gradient(
                135deg,
                #0f172a,
                #047857
            );

        color: white;

        padding: 34px 40px;

        border-radius: 18px;

        margin-bottom: 28px;

        box-shadow:
            0 12px 30px
            rgba(15,23,42,.16);
    }

    .faculty-header h1 {
        margin: 0 0 8px;

        color: white;

        font-size: 30px;
    }

    .faculty-header p {
        margin: 0;

        color: #a7f3d0;

        font-size: 14px;
    }

    /* SECTION */

    .faculty-section {
        background: white;

        border: 1px solid #e2e8f0;

        border-radius: 16px;

        padding: 28px;

        margin-bottom: 25px;

        box-shadow:
            0 8px 25px
            rgba(15,23,42,.06);
    }

    .section-heading {
        display: flex;

        align-items: center;

        gap: 12px;

        margin-bottom: 24px;

        padding-bottom: 15px;

        border-bottom:
            1px solid #e2e8f0;
    }

    .section-icon {
        width: 44px;
        height: 44px;

        display: flex;

        align-items: center;
        justify-content: center;

        border-radius: 11px;

        background: #ecfdf5;

        color: #047857;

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

    /* FORM */

    .form-grid {
        display: grid;

        grid-template-columns:
            repeat(3, 1fr);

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

        border:
            1px solid #cbd5e1;

        border-radius: 8px;

        background: white;

        color: #0f172a;

        font-size: 13px;

        outline: none;
    }

    .form-control-custom:focus {
        border-color: #047857;

        box-shadow:
            0 0 0 3px
            rgba(4,120,87,.10);
    }

    /* BUTTONS */

    .form-actions {
        display: flex;

        gap: 10px;

        margin-top: 22px;
    }

    .btn-save {
        border: none;

        border-radius: 8px;

        padding: 10px 20px;

        background: #047857;

        color: white;

        font-weight: 600;

        cursor: pointer;
    }

    .btn-save:hover {
        background: #065f46;
    }

    .btn-reset {
        border: none;

        border-radius: 8px;

        padding: 10px 20px;

        background: #64748b;

        color: white;

        font-weight: 600;

        cursor: pointer;
    }

    /* INFO */

    .info-box {
        margin-top: 20px;

        padding: 15px 18px;

        border-radius: 10px;

        background: #ecfdf5;

        border:
            1px solid #a7f3d0;

        color: #065f46;

        font-size: 13px;

        line-height: 1.6;
    }

    /* TABLE */

    .table-wrapper {
        overflow-x: auto;

        margin-top: 25px;
    }

    .availability-table {
        width: 100%;

        min-width: 900px;

        border-collapse: collapse;
    }

    .availability-table th {
        background: #047857;

        color: white;

        padding: 12px;

        text-align: left;

        font-size: 12px;
    }

    .availability-table td {
        padding: 11px 12px;

        border-bottom:
            1px solid #e2e8f0;

        font-size: 13px;

        color: #334155;
    }

    .availability-table tr:hover td {
        background: #f0fdf4;
    }

    /* STATUS */

    .available-badge {
        display: inline-block;

        padding: 5px 10px;

        border-radius: 20px;

        background: #dcfce7;

        color: #15803d;

        font-size: 11px;

        font-weight: 600;
    }

    .unavailable-badge {
        display: inline-block;

        padding: 5px 10px;

        border-radius: 20px;

        background: #fee2e2;

        color: #b91c1c;

        font-size: 11px;

        font-weight: 600;
    }

    .delete-btn {
        border: none;

        border-radius: 6px;

        padding: 6px 10px;

        background: #dc2626;

        color: white;

        font-size: 11px;

        font-weight: 600;

        cursor: pointer;
    }

    /* RESPONSIVE */

    @media (max-width: 900px) {

        .form-grid {
            grid-template-columns:
                repeat(2, 1fr);
        }

    }

    @media (max-width: 600px) {

        .faculty-page {
            padding: 0 15px;
        }

        .faculty-header {
            padding: 25px;
        }

        .faculty-header h1 {
            font-size: 25px;
        }

        .faculty-section {
            padding: 20px;
        }

        .form-grid {
            grid-template-columns: 1fr;
        }

    }

</style>


<div class="faculty-page">


    <!-- HEADER -->

    <div class="faculty-header">

        <h1>
            Faculty Availability
        </h1>

        <p>
            Configure faculty subject assignments,
            classes and available scheduling periods.
        </p>

    </div>


    <!-- CONFIGURATION -->

    <div class="faculty-section">

        <div class="section-heading">

            <div class="section-icon">
                👨‍🏫
            </div>

            <div>

                <h2>
                    Configure Faculty Availability
                </h2>

                <p>
                    Assign a faculty member to a subject and
                    class, then define when they are available.
                </p>

            </div>

        </div>


        <div class="form-grid">


            <!-- FACULTY -->

            <div class="form-group">

                <label>
                    Faculty
                </label>

                <asp:DropDownList
                    ID="ddlFaculty"
                    runat="server"
                    CssClass="form-control-custom">

                </asp:DropDownList>

            </div>


            <!-- SUBJECT -->

            <div class="form-group">

                <label>
                    Subject
                </label>

                <asp:DropDownList
                    ID="ddlSubject"
                    runat="server"
                    CssClass="form-control-custom">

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


            <!-- DAY -->

            <div class="form-group">

                <label>
                    Working Day
                </label>

                <asp:DropDownList
                    ID="ddlWorkingDay"
                    runat="server"
                    CssClass="form-control-custom">

                </asp:DropDownList>

            </div>


            <!-- PERIOD -->

            <div class="form-group">

                <label>
                    Period
                </label>

                <asp:DropDownList
                    ID="ddlPeriod"
                    runat="server"
                    CssClass="form-control-custom">

                </asp:DropDownList>

            </div>


            <!-- AVAILABILITY -->

            <div class="form-group">

                <label>
                    Availability
                </label>

                <asp:DropDownList
                    ID="ddlAvailability"
                    runat="server"
                    CssClass="form-control-custom">

                    <asp:ListItem
                        Text="Available"
                        Value="1">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Unavailable"
                        Value="0">
                    </asp:ListItem>

                </asp:DropDownList>

            </div>

        </div>


        <!-- BUTTONS -->

        <div class="form-actions">

            <asp:Button
                ID="btnSaveAvailability"
                runat="server"
                Text="Save Availability"
                CssClass="btn-save"
                OnClick="btnSaveAvailability_Click" />

            <asp:Button
                ID="btnReset"
                runat="server"
                Text="Reset"
                CssClass="btn-reset"
                CausesValidation="false"
                OnClick="btnReset_Click" />

        </div>


        <div class="info-box">

            <strong>Scheduling rule:</strong>

            The timetable generator will only assign a faculty
            member to a class when the faculty member is available
            for the selected day and period.

        </div>

    </div>


    <!-- SAVED AVAILABILITY -->

    <div class="faculty-section">

        <div class="section-heading">

            <div class="section-icon">
                📋
            </div>

            <div>

                <h2>
                    Faculty Availability Records
                </h2>

                <p>
                    View and manage configured faculty
                    availability.
                </p>

            </div>

        </div>


        <div class="table-wrapper">

            <asp:GridView
                ID="gvFacultyAvailability"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="availability-table"
                GridLines="None"
                OnRowCommand="gvFacultyAvailability_RowCommand">

                <Columns>


                    <asp:BoundField
                        DataField="FacultyAvailabilityID"
                        HeaderText="ID" />


                    <asp:BoundField
                        DataField="FacultyName"
                        HeaderText="Faculty" />


                    <asp:BoundField
                        DataField="SubjectName"
                        HeaderText="Subject" />


                    <asp:BoundField
                        DataField="DivisionName"
                        HeaderText="Division" />


                    <asp:BoundField
                        DataField="DayName"
                        HeaderText="Day" />


                    <asp:BoundField
                        DataField="PeriodName"
                        HeaderText="Period" />


                    <asp:BoundField
                        DataField="StartTime"
                        HeaderText="Start" />


                    <asp:BoundField
                        DataField="EndTime"
                        HeaderText="End" />


                    <asp:TemplateField
                        HeaderText="Status">

                        <ItemTemplate>

                            <asp:Label
                                ID="lblStatus"
                                runat="server"
                                Text='<%# Convert.ToBoolean(Eval("IsAvailable")) ? "Available" : "Unavailable" %>'
                                CssClass='<%# Convert.ToBoolean(Eval("IsAvailable")) ? "available-badge" : "unavailable-badge" %>' />

                        </ItemTemplate>

                    </asp:TemplateField>


                    <asp:TemplateField
                        HeaderText="Action">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                Text="Delete"
                                CssClass="delete-btn"
                                CommandName="DeleteAvailability"
                                CommandArgument='<%# Eval("FacultyAvailabilityID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this faculty availability record?');" />

                        </ItemTemplate>

                    </asp:TemplateField>


                </Columns>

            </asp:GridView>

        </div>

    </div>


</div>

</asp:Content>