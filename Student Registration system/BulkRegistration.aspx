<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BulkRegistration.aspx.cs" Inherits="Student_Registration_system.BulkRegistration" %>
<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="bulk-registration-container">
        <!-- HEADER -->

<div class="bulk-header">
    <div>
        <h2>Bulk Student Registration</h2>
        <p>Add multiple students temporarily and save them together.</p>
    </div>
</div>


        <!-- MESSAGE -->

        <asp:Label
            ID="lblBulkMessage"
            runat="server"
            CssClass="bulk-message">
        </asp:Label>


        <!-- ========================================
             STUDENT ENTRY FORM
        ========================================= -->

        <div class="bulk-form-card">

            <h3>Add Student Record</h3>

            <div class="bulk-form-grid">


                <!-- FULL NAME -->

                <div class="bulk-form-group">

                    <label>Full Name</label>

                    <asp:TextBox
                        ID="txtBulkFullName"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter full name">
                    </asp:TextBox>

                </div>


                <!-- EMAIL -->

                <div class="bulk-form-group">

                    <label>Email Address</label>

                    <asp:TextBox
                        ID="txtBulkEmail"
                        runat="server"
                        TextMode="Email"
                        CssClass="form-control"
                        placeholder="Enter email address">
                    </asp:TextBox>

                </div>


                <!-- MOBILE -->

                <div class="bulk-form-group">

                    <label>Mobile Number</label>

                    <asp:TextBox
                        ID="txtBulkMobile"
                        runat="server"
                        CssClass="form-control"
                        MaxLength="15"
                        placeholder="Enter mobile number">
                    </asp:TextBox>

                </div>


                <!-- DOB -->

                <div class="bulk-form-group">

                    <label>Date of Birth</label>

                    <asp:TextBox
                        ID="txtBulkDOB"
                        runat="server"
                        TextMode="Date"
                        CssClass="form-control">
                    </asp:TextBox>

                </div>


                <!-- GENDER -->

                <div class="bulk-form-group">

                    <label>Gender</label>

                    <asp:DropDownList
                        ID="ddlBulkGender"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="Select Gender"
                            Value="" />

                        <asp:ListItem
                            Text="Male"
                            Value="Male" />

                        <asp:ListItem
                            Text="Female"
                            Value="Female" />

                        <asp:ListItem
                            Text="Other"
                            Value="Other" />

                    </asp:DropDownList>

                </div>


                <!-- COUNTRY -->

                <div class="bulk-form-group">

                    <label>Country</label>

                    <asp:DropDownList
                        ID="ddlBulkCountry"
                        runat="server"
                        CssClass="form-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlBulkCountry_SelectedIndexChanged">
                    </asp:DropDownList>

                </div>


                <!-- STATE -->

                <div class="bulk-form-group">

                    <label>State</label>

                    <asp:DropDownList
                        ID="ddlBulkState"
                        runat="server"
                        CssClass="form-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlBulkState_SelectedIndexChanged">
                    </asp:DropDownList>

                </div>


                <!-- DISTRICT -->

                <div class="bulk-form-group">

                    <label>District</label>

                    <asp:DropDownList
                        ID="ddlBulkDistrict"
                        runat="server"
                        CssClass="form-control">
                    </asp:DropDownList>

                </div>


                <!-- COURSE -->

                <div class="bulk-form-group">

                    <label>Course</label>

                    <asp:DropDownList
                        ID="ddlBulkCourse"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="Select Course"
                            Value="" />

                        <asp:ListItem
                            Text="B.Tech"
                            Value="B.Tech" />

                        <asp:ListItem
                            Text="BCA"
                            Value="BCA" />

                        <asp:ListItem
                            Text="B.Sc"
                            Value="B.Sc" />

                        <asp:ListItem
                            Text="MCA"
                            Value="MCA" />

                        <asp:ListItem
                            Text="M.Tech"
                            Value="M.Tech" />

                    </asp:DropDownList>

                </div>


                <!-- SEMESTER -->

                <div class="bulk-form-group">

                    <label>Semester</label>

                    <asp:DropDownList
                        ID="ddlBulkSemester"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem Text="Select Semester" Value="" />
                        <asp:ListItem Text="Semester 1" Value="1" />
                        <asp:ListItem Text="Semester 2" Value="2" />
                        <asp:ListItem Text="Semester 3" Value="3" />
                        <asp:ListItem Text="Semester 4" Value="4" />
                        <asp:ListItem Text="Semester 5" Value="5" />
                        <asp:ListItem Text="Semester 6" Value="6" />
                        <asp:ListItem Text="Semester 7" Value="7" />
                        <asp:ListItem Text="Semester 8" Value="8" />

                    </asp:DropDownList>

                </div>


                <!-- ADDRESS -->

                <div class="bulk-form-group bulk-full-width">

                    <label>Address</label>

                    <asp:TextBox
                        ID="txtBulkAddress"
                        runat="server"
                        TextMode="MultiLine"
                        Rows="3"
                        CssClass="form-control"
                        placeholder="Enter complete address">
                    </asp:TextBox>

                </div>

            </div>


            <!-- ADD BUTTON -->

            <div class="bulk-add-actions">

                <asp:Button
                    ID="btnAddRecord"
                    runat="server"
                    Text="Add Record"
                    CssClass="bulk-add-btn"
                    OnClick="btnAddRecord_Click" />

            </div>

        </div>



        <!-- ========================================
             TEMPORARY RECORDS
        ========================================= -->

       <div class="bulk-records-card">

    <div class="bulk-records-header">
        <div>
            <h3>🎓 Temporary Student Records</h3>
            <p>Review the students before saving them to the database.</p>
        </div>

        <asp:Label
            ID="lblTemporaryCount"
            runat="server"
            CssClass="bulk-count"
            Text="0 Records">
        </asp:Label>
    </div>


    <div class="bulk-grid-wrapper">

        <asp:GridView
            ID="gvBulkStudents"
            runat="server"
            AutoGenerateColumns="false"
            CssClass="bulk-grid"
            GridLines="None"
            EmptyDataText="No student records have been added yet.">

            <Columns>

                <asp:TemplateField HeaderText="">
                    <ItemTemplate>
                        <asp:CheckBox
                            ID="chkSelect"
                            runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:BoundField
                    DataField="FullName"
                    HeaderText="Student Name" />

                <asp:BoundField
                    DataField="Email"
                    HeaderText="Email Address" />

                <asp:BoundField
                    DataField="MobileNumber"
                    HeaderText="Mobile Number" />

                <asp:BoundField
                    DataField="Gender"
                    HeaderText="Gender" />

                <asp:BoundField
                    DataField="DateOfBirth"
                    HeaderText="Date of Birth"
                    DataFormatString="{0:dd-MM-yyyy}" />

                <asp:BoundField
                    DataField="Country"
                    HeaderText="Country" />

                <asp:BoundField
                    DataField="State"
                    HeaderText="State" />

                <asp:BoundField
                    DataField="District"
                    HeaderText="District" />

                <asp:BoundField
                    DataField="Course"
                    HeaderText="Course" />

                <asp:BoundField
                    DataField="Semester"
                    HeaderText="Semester" />

                <asp:BoundField
                    DataField="Address"
                    HeaderText="Address" />

            </Columns>

        </asp:GridView>

    </div>


    <div class="bulk-actions">

        <div class="bulk-left-actions">

            <asp:Button
                ID="Button1"
                runat="server"
                Text="Remove Selected"
                CssClass="bulk-remove-btn"
                CausesValidation="false"
                OnClick="btnRemoveSelected_Click" />

            <asp:Button
                ID="Button2"
                runat="server"
                Text="Clear All Records"
                CssClass="bulk-clear-btn"
                CausesValidation="false"
                OnClick="btnClearAll_Click" />

        </div>


        <asp:Button
            ID="Button3"
            runat="server"
            Text="Save All"
            CssClass="bulk-save-btn"
            CausesValidation="false"
            OnClick="btnSaveAll_Click" />

    </div>

</div>

            <!-- BULK ACTIONS -->

            <div class="bulk-actions">

                <div>

                    <asp:Button
                        ID="btnRemoveSelected"
                        runat="server"
                        Text="Remove Selected"
                        CssClass="bulk-remove-btn"
                        CausesValidation="false"
                        OnClick="btnRemoveSelected_Click" />


                    <asp:Button
                        ID="btnClearAll"
                        runat="server"
                        Text="Clear All Records"
                        CssClass="bulk-clear-btn"
                        CausesValidation="false"
                        OnClick="btnClearAll_Click" />

                </div>


                <asp:Button
                    ID="btnSaveAll"
                    runat="server"
                    Text="Save All"
                    CssClass="bulk-save-btn"
                    CausesValidation="false"
                    OnClick="btnSaveAll_Click" />

            </div>

        </div>

    </div>

</asp:Content>