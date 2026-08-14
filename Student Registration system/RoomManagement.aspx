<%@ Page
    Title="Room & Laboratory Management"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RoomManagement.aspx.cs"
    Inherits="Student_Registration_system.RoomManagement"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .room-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }

    .room-header {
        background: linear-gradient(135deg, #0f172a, #9a3412);
        color: white;
        padding: 32px 38px;
        border-radius: 18px;
        margin-bottom: 28px;
        box-shadow: 0 12px 30px rgba(15,23,42,.16);
    }

    .room-header h1 {
        margin: 0 0 8px;
        font-size: 30px;
        color: white;
    }

    .room-header p {
        margin: 0;
        color: #fed7aa;
        font-size: 14px;
    }

    .room-section {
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
        background: #fff7ed;
        color: #ea580c;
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
        grid-template-columns: repeat(4, 1fr);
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
        border-color: #ea580c;
        box-shadow: 0 0 0 3px rgba(234,88,12,.10);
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
        background: #ea580c;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-primary-custom:hover {
        background: #c2410c;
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

    .btn-secondary-custom:hover {
        background: #475569;
    }

    .table-wrapper {
        overflow-x: auto;
        margin-top: 25px;
    }

    .room-table {
        width: 100%;
        border-collapse: collapse;
        min-width: 850px;
    }

    .room-table th {
        background: #ea580c;
        color: white;
        padding: 12px;
        text-align: left;
        font-size: 12px;
    }

    .room-table td {
        padding: 11px 12px;
        border-bottom: 1px solid #e2e8f0;
        font-size: 13px;
        color: #334155;
    }

    .room-table tr:hover td {
        background: #fff7ed;
    }

    .room-badge {
        display: inline-block;
        padding: 5px 10px;
        border-radius: 20px;
        font-size: 11px;
        font-weight: 600;
    }

    .classroom-badge {
        background: #dbeafe;
        color: #1d4ed8;
    }

    .lab-badge {
        background: #f3e8ff;
        color: #7e22ce;
    }

    .active-badge {
        background: #dcfce7;
        color: #15803d;
    }

    .inactive-badge {
        background: #fee2e2;
        color: #b91c1c;
    }

    .action-edit {
        border: none;
        border-radius: 6px;
        padding: 6px 10px;
        background: #2563eb;
        color: white;
        font-size: 11px;
        font-weight: 600;
        cursor: pointer;
        margin-right: 5px;
    }

    .action-delete {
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
        background: #fff7ed;
        border: 1px solid #fed7aa;
        color: #9a3412;
        font-size: 13px;
        line-height: 1.6;
    }

    @media (max-width: 1000px) {
        .form-grid {
            grid-template-columns: repeat(2, 1fr);
        }
    }

    @media (max-width: 600px) {
        .room-page {
            padding: 0 15px;
        }

        .room-header {
            padding: 25px;
        }

        .room-header h1 {
            font-size: 25px;
        }

        .room-section {
            padding: 20px;
        }

        .form-grid {
            grid-template-columns: 1fr;
        }
    }

</style>


<div class="room-page">


    <!-- HEADER -->

    <div class="room-header">

        <h1>
            Classroom & Laboratory Management
        </h1>

        <p>
            Manage classrooms and laboratories, capacities and
            building information for timetable generation.
        </p>

    </div>


    <!-- ROOM CONFIGURATION -->

    <div class="room-section">

        <div class="section-heading">

            <div class="section-icon">
                🏫
            </div>

            <div>

                <h2>
                    Add Room / Laboratory
                </h2>

                <p>
                    Configure the physical resources available
                    for academic scheduling.
                </p>

            </div>

        </div>


        <div class="form-grid">


            <!-- ROOM NUMBER -->

            <div class="form-group">

                <label>
                    Room Number
                </label>

                <asp:TextBox
                    ID="txtRoomNumber"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: C-101">
                </asp:TextBox>

            </div>


            <!-- ROOM TYPE -->

            <div class="form-group">

                <label>
                    Room Type
                </label>

                <asp:DropDownList
                    ID="ddlRoomType"
                    runat="server"
                    CssClass="form-control-custom">

                    <asp:ListItem
                        Text="-- Select Room Type --"
                        Value="">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Classroom"
                        Value="Classroom">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Laboratory"
                        Value="Laboratory">
                    </asp:ListItem>

                </asp:DropDownList>

            </div>


            <!-- CAPACITY -->

            <div class="form-group">

                <label>
                    Capacity
                </label>

                <asp:TextBox
                    ID="txtCapacity"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Number"
                    placeholder="Example: 60">
                </asp:TextBox>

            </div>


            <!-- BUILDING -->

            <div class="form-group">

                <label>
                    Building
                </label>

                <asp:TextBox
                    ID="txtBuilding"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: Main Building">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveRoom"
                runat="server"
                Text="Save Room"
                CssClass="btn-primary-custom"
                OnClick="btnSaveRoom_Click" />

            <asp:Button
                ID="btnResetRoom"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnResetRoom_Click" />

        </div>


        <div class="info-box">

            <strong>Scheduling Rule:</strong>

            A room can only be assigned when its capacity is
            sufficient for the class. Practical subjects requiring
            laboratory facilities will later be restricted to
            laboratory rooms.

        </div>


        <!-- ROOM TABLE -->

        <div class="table-wrapper">

            <asp:GridView
                ID="gvRooms"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="room-table"
                GridLines="None"
                OnRowCommand="gvRooms_RowCommand">

                <Columns>


                    <asp:BoundField
                        DataField="RoomID"
                        HeaderText="ID" />


                    <asp:BoundField
                        DataField="RoomNumber"
                        HeaderText="Room Number" />


                    <asp:TemplateField
                        HeaderText="Room Type">

                        <ItemTemplate>

                            <asp:Label
                                ID="lblRoomType"
                                runat="server"
                                Text='<%# Eval("RoomType") %>'
                                CssClass='<%# Eval("RoomType").ToString() == "Laboratory" ? "room-badge lab-badge" : "room-badge classroom-badge" %>' />

                        </ItemTemplate>

                    </asp:TemplateField>


                    <asp:BoundField
                        DataField="Capacity"
                        HeaderText="Capacity" />


                    <asp:BoundField
                        DataField="Building"
                        HeaderText="Building" />


                    <asp:TemplateField
                        HeaderText="Status">

                        <ItemTemplate>

                            <asp:Label
                                ID="lblStatus"
                                runat="server"
                                Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>'
                                CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "room-badge active-badge" : "room-badge inactive-badge" %>' />

                        </ItemTemplate>

                    </asp:TemplateField>


                    <asp:TemplateField
                        HeaderText="Actions">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnEdit"
                                runat="server"
                                Text="Edit"
                                CssClass="action-edit"
                                CommandName="EditRoom"
                                CommandArgument='<%# Eval("RoomID") %>' />


                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                Text="Delete"
                                CssClass="action-delete"
                                CommandName="DeleteRoom"
                                CommandArgument='<%# Eval("RoomID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this room?');" />

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>

</div>

</asp:Content>