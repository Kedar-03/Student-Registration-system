<%@ Page
    Title="Room Availability"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RoomAvailability.aspx.cs"
    Inherits="Student_Registration_system.RoomAvailability"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .availability-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }

    .availability-header {
        background: linear-gradient(135deg, #0f172a, #047857);
        color: white;
        padding: 32px 38px;
        border-radius: 18px;
        margin-bottom: 28px;
        box-shadow: 0 12px 30px rgba(15,23,42,.16);
    }

    .availability-header h1 {
        margin: 0 0 8px;
        font-size: 30px;
        color: white;
    }

    .availability-header p {
        margin: 0;
        color: #a7f3d0;
        font-size: 14px;
    }

    .availability-section {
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
        background: #ecfdf5;
        color: #047857;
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
        border-color: #047857;
        box-shadow: 0 0 0 3px rgba(4,120,87,.10);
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
        background: #047857;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-primary-custom:hover {
        background: #065f46;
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

    .table-wrapper {
        overflow-x: auto;
        margin-top: 25px;
    }

    .availability-table {
        width: 100%;
        border-collapse: collapse;
        min-width: 800px;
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
        border-bottom: 1px solid #e2e8f0;
        font-size: 13px;
        color: #334155;
    }

    .availability-table tr:hover td {
        background: #f0fdf4;
    }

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

    .info-box {
        margin-top: 20px;
        padding: 15px 18px;
        border-radius: 10px;
        background: #ecfdf5;
        border: 1px solid #a7f3d0;
        color: #065f46;
        font-size: 13px;
        line-height: 1.6;
    }

    @media (max-width: 900px) {
        .form-grid {
            grid-template-columns: repeat(2, 1fr);
        }
    }

    @media (max-width: 600px) {
        .availability-page {
            padding: 0 15px;
        }

        .availability-header {
            padding: 25px;
        }

        .availability-header h1 {
            font-size: 25px;
        }

        .availability-section {
            padding: 20px;
        }

        .form-grid {
            grid-template-columns: 1fr;
        }
    }

</style>


<div class="availability-page">

    <!-- HEADER -->

    <div class="availability-header">

        <h1>
            Room Availability
        </h1>

        <p>
            Configure when classrooms and laboratories are available
            for timetable scheduling.
        </p>

    </div>


    <!-- CONFIGURATION -->

    <div class="availability-section">

        <div class="section-heading">

            <div class="section-icon">
                🏫
            </div>

            <div>

                <h2>
                    Configure Availability
                </h2>

                <p>
                    Assign a room to a specific working day and period.
                </p>

            </div>

        </div>


        <div class="form-grid">


            <!-- ROOM -->

            <div class="form-group">

                <label>
                    Room / Laboratory
                </label>

                <asp:DropDownList
                    ID="ddlRoom"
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


            <!-- STATUS -->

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


        <div class="form-actions">

            <asp:Button
                ID="btnSaveAvailability"
                runat="server"
                Text="Save Availability"
                CssClass="btn-primary-custom"
                OnClick="btnSaveAvailability_Click" />

            <asp:Button
                ID="btnReset"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnReset_Click" />

        </div>


        <div class="info-box">

            <strong>Scheduling rule:</strong>

            The timetable generator will only assign a room when
            that room is marked as available for the selected
            day and period.

        </div>


        <!-- TABLE -->

        <div class="table-wrapper">

            <asp:GridView
                ID="gvAvailability"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="availability-table"
                GridLines="None"
                OnRowCommand="gvAvailability_RowCommand">

                <Columns>

                    <asp:BoundField
                        DataField="RoomAvailabilityID"
                        HeaderText="ID" />

                    <asp:BoundField
                        DataField="RoomNumber"
                        HeaderText="Room" />

                    <asp:BoundField
                        DataField="RoomType"
                        HeaderText="Room Type" />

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
                                CommandArgument='<%# Eval("RoomAvailabilityID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this availability record?');" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>

</div>

</asp:Content>