<%@ Page
    Title="Working Schedule"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="WorkingSchedule.aspx.cs"
    Inherits="Student_Registration_system.WorkingSchedule"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .schedule-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }

    .schedule-header {
        background: linear-gradient(135deg, #0f172a, #1e40af);
        color: white;
        padding: 32px 38px;
        border-radius: 18px;
        margin-bottom: 28px;
        box-shadow: 0 12px 30px rgba(15,23,42,.16);
    }

    .schedule-header h1 {
        margin: 0 0 8px;
        font-size: 30px;
        color: white;
    }

    .schedule-header p {
        margin: 0;
        color: #cbd5e1;
        font-size: 14px;
    }

    .schedule-section {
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
        width: 42px;
        height: 42px;
        display: flex;
        align-items: center;
        justify-content: center;
        border-radius: 10px;
        background: #eff6ff;
        font-size: 20px;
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

    .day-grid {
        display: grid;
        grid-template-columns: repeat(4, 1fr);
        gap: 14px;
    }

    .day-card {
        border: 1px solid #e2e8f0;
        border-radius: 10px;
        padding: 15px;
        background: #f8fafc;
        display: flex;
        align-items: center;
        justify-content: space-between;
    }

    .day-name {
        font-weight: 600;
        color: #334155;
        font-size: 14px;
    }

    .day-checkbox {
        width: 20px;
        height: 20px;
        cursor: pointer;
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
        box-sizing: border-box;
        height: 43px;
        padding: 8px 12px;
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        background: white;
        color: #0f172a;
        font-size: 13px;
        outline: none;
    }

    .form-control-custom:focus {
        border-color: #2563eb;
        box-shadow: 0 0 0 3px rgba(37,99,235,.10);
    }

    .form-actions {
        margin-top: 22px;
        display: flex;
        gap: 10px;
    }

    .btn-primary-custom {
        border: none;
        border-radius: 8px;
        padding: 10px 20px;
        background: #2563eb;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-primary-custom:hover {
        background: #1d4ed8;
    }

    .btn-secondary-custom {
        border: none;
        border-radius: 8px;
        padding: 10px 20px;
        background: #64748b;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .period-table {
        width: 100%;
        border-collapse: collapse;
        min-width: 750px;
    }

    .period-table th {
        background: #1d4ed8;
        color: white;
        padding: 12px;
        text-align: left;
        font-size: 12px;
    }

    .period-table td {
        padding: 11px 12px;
        border-bottom: 1px solid #e2e8f0;
        font-size: 13px;
        color: #334155;
    }

    .period-table tr:hover td {
        background: #f8fafc;
    }

    .table-wrapper {
        overflow-x: auto;
        margin-top: 25px;
    }

    .break-badge {
        display: inline-block;
        padding: 4px 9px;
        border-radius: 20px;
        background: #fef3c7;
        color: #92400e;
        font-size: 11px;
        font-weight: 600;
    }

    .period-badge {
        display: inline-block;
        padding: 4px 9px;
        border-radius: 20px;
        background: #dbeafe;
        color: #1d4ed8;
        font-size: 11px;
        font-weight: 600;
    }

    @media (max-width: 900px) {
        .day-grid {
            grid-template-columns: repeat(2, 1fr);
        }

        .form-grid {
            grid-template-columns: repeat(2, 1fr);
        }
    }

    @media (max-width: 600px) {
        .schedule-page {
            padding: 0 15px;
        }

        .schedule-header {
            padding: 25px;
        }

        .schedule-header h1 {
            font-size: 25px;
        }

        .schedule-section {
            padding: 20px;
        }

        .day-grid,
        .form-grid {
            grid-template-columns: 1fr;
        }
    }

</style>


<div class="schedule-page">

    <!-- HEADER -->

    <div class="schedule-header">

        <h1>Working Schedule</h1>

        <p>
            Configure working days, periods, breaks and daily class limits
            for automatic timetable generation.
        </p>

    </div>


    <!-- =====================================================
         WORKING DAYS
    ====================================================== -->

    <div class="schedule-section">

        <div class="section-heading">

            <div class="section-icon">
                📅
            </div>

            <div>

                <h2>Working Days</h2>

                <p>
                    Select the days on which classes will be conducted.
                </p>

            </div>

        </div>


        <div class="day-grid">

            <div class="day-card">

                <span class="day-name">Monday</span>

                <asp:CheckBox
                    ID="chkMonday"
                    runat="server"
                    Checked="true"
                    CssClass="day-checkbox" />

            </div>


            <div class="day-card">

                <span class="day-name">Tuesday</span>

                <asp:CheckBox
                    ID="chkTuesday"
                    runat="server"
                    Checked="true"
                    CssClass="day-checkbox" />

            </div>


            <div class="day-card">

                <span class="day-name">Wednesday</span>

                <asp:CheckBox
                    ID="chkWednesday"
                    runat="server"
                    Checked="true"
                    CssClass="day-checkbox" />

            </div>


            <div class="day-card">

                <span class="day-name">Thursday</span>

                <asp:CheckBox
                    ID="chkThursday"
                    runat="server"
                    Checked="true"
                    CssClass="day-checkbox" />

            </div>


            <div class="day-card">

                <span class="day-name">Friday</span>

                <asp:CheckBox
                    ID="chkFriday"
                    runat="server"
                    Checked="true"
                    CssClass="day-checkbox" />

            </div>


            <div class="day-card">

                <span class="day-name">Saturday</span>

                <asp:CheckBox
                    ID="chkSaturday"
                    runat="server"
                    Checked="true"
                    CssClass="day-checkbox" />

            </div>


            <div class="day-card">

                <span class="day-name">Sunday</span>

                <asp:CheckBox
                    ID="chkSunday"
                    runat="server"
                    CssClass="day-checkbox" />

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveDays"
                runat="server"
                Text="Save Working Days"
                CssClass="btn-primary-custom"
                OnClick="btnSaveDays_Click" />

        </div>

    </div>


    <!-- =====================================================
         PERIOD CONFIGURATION
    ====================================================== -->

    <div class="schedule-section">

        <div class="section-heading">

            <div class="section-icon">
                🕐
            </div>

            <div>

                <h2>Period Configuration</h2>

                <p>
                    Define period number, timing and break periods.
                </p>

            </div>

        </div>


        <div class="form-grid">

            <div class="form-group">

                <label>
                    Period Number
                </label>

                <asp:TextBox
                    ID="txtPeriodNumber"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Number"
                    placeholder="Example: 1">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Period Name
                </label>

                <asp:TextBox
                    ID="txtPeriodName"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: Period 1">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Period Type
                </label>

                <asp:DropDownList
                    ID="ddlPeriodType"
                    runat="server"
                    CssClass="form-control-custom"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlPeriodType_SelectedIndexChanged">

                    <asp:ListItem
                        Text="Regular Period"
                        Value="Period">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Break / Lunch"
                        Value="Break">
                    </asp:ListItem>

                </asp:DropDownList>

            </div>


            <div class="form-group">

                <label>
                    Start Time
                </label>

                <asp:TextBox
                    ID="txtStartTime"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Time">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    End Time
                </label>

                <asp:TextBox
                    ID="txtEndTime"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Time">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Break Name
                </label>

                <asp:TextBox
                    ID="txtBreakName"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: Lunch Break">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSavePeriod"
                runat="server"
                Text="Add Period"
                CssClass="btn-primary-custom"
                OnClick="btnSavePeriod_Click" />

            <asp:Button
                ID="btnResetPeriod"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnResetPeriod_Click" />

        </div>


        <!-- PERIOD TABLE -->

        <div class="table-wrapper">

            <asp:GridView
                ID="gvPeriods"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="period-table"
                GridLines="None"
                OnRowCommand="gvPeriods_RowCommand">

                <Columns>

                    <asp:BoundField
                        DataField="PeriodID"
                        HeaderText="ID" />

                    <asp:BoundField
                        DataField="PeriodNumber"
                        HeaderText="No." />

                    <asp:BoundField
                        DataField="PeriodName"
                        HeaderText="Name" />

                    <asp:BoundField
                        DataField="StartTime"
                        HeaderText="Start Time" />

                    <asp:BoundField
                        DataField="EndTime"
                        HeaderText="End Time" />

                    <asp:TemplateField
                        HeaderText="Type">

                        <ItemTemplate>

                            <asp:Label
                                ID="lblType"
                                runat="server"
                                Text='<%# Convert.ToBoolean(Eval("IsBreak")) ? "Break" : "Period" %>'
                                CssClass='<%# Convert.ToBoolean(Eval("IsBreak")) ? "break-badge" : "period-badge" %>' />

                        </ItemTemplate>

                    </asp:TemplateField>


                    <asp:BoundField
                        DataField="BreakName"
                        HeaderText="Break Name" />


                    <asp:TemplateField
                        HeaderText="Action">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnDeletePeriod"
                                runat="server"
                                Text="Delete"
                                CssClass="btn-secondary-custom"
                                CommandName="DeletePeriod"
                                CommandArgument='<%# Eval("PeriodID") %>'
                                OnClientClick="return confirm('Delete this period?');" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>


    <!-- =====================================================
         DAILY LIMIT
    ====================================================== -->

    <div class="schedule-section">

        <div class="section-heading">

            <div class="section-icon">
                ⚙️
            </div>

            <div>

                <h2>Schedule Settings</h2>

                <p>
                    Configure the maximum number of classes allowed per day.
                </p>

            </div>

        </div>


        <div class="form-grid">

            <div class="form-group">

                <label>
                    Maximum Classes Per Day
                </label>

                <asp:TextBox
                    ID="txtMaxClassesPerDay"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Number"
                    Text="6">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveSettings"
                runat="server"
                Text="Save Schedule Settings"
                CssClass="btn-primary-custom"
                OnClick="btnSaveSettings_Click" />

        </div>

    </div>

</div>

</asp:Content>