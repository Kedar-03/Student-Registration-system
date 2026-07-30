<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="Student_Registration_system.Students" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="students-container">

        <!-- Header -->
        <div class="students-header">

            <div>
                <h2>Registered Students</h2>
                <p>View and manage all registered student records.</p>
            </div>

            <div class="student-count-box">
                Total Students:
                <asp:Label ID="lblStudentCount"
                    runat="server"
                    Text="0">
                </asp:Label>
            </div>

        </div>


        <!-- Toolbar -->
       <!-- Advanced Search & Filter -->
<div class="students-toolbar advanced-toolbar">

    <div class="advanced-search-section">

        <!-- Student Name -->
        <asp:TextBox
            ID="txtNameSearch"
            runat="server"
            CssClass="student-search"
            placeholder="Student name">
        </asp:TextBox>

        <!-- Email -->
        <asp:TextBox
            ID="txtEmailSearch"
            runat="server"
            CssClass="student-search"
            placeholder="Email address">
        </asp:TextBox>

        <!-- Mobile -->
        <asp:TextBox
            ID="txtMobileSearch"
            runat="server"
            CssClass="student-search"
            placeholder="Mobile number">
        </asp:TextBox>

        <!-- Gender -->
        <asp:DropDownList
            ID="ddlGenderFilter"
            runat="server"
            CssClass="student-search">

            <asp:ListItem Text="All Genders" Value="" />
            <asp:ListItem Text="Male" Value="Male" />
            <asp:ListItem Text="Female" Value="Female" />
            <asp:ListItem Text="Other" Value="Other" />

        </asp:DropDownList>

        <asp:Button
            ID="btnSearch"
            runat="server"
            Text="Apply Filters"
            CssClass="search-btn"
            OnClick="btnSearch_Click" />

        <asp:Button
            ID="btnResetSearch"
            runat="server"
            Text="Reset Filters"
            CssClass="reset-btn"
            OnClick="btnResetSearch_Click" />

    </div>

    <div class="record-actions">

        <asp:Button
            ID="btnPrint"
            runat="server"
            Text="Print"
            CssClass="print-btn"
            CausesValidation="false"
            OnClientClick="window.print(); return false;" />

        <asp:Button
            ID="btnExport"
            runat="server"
            Text="Export to Excel"
            CssClass="export-btn"
            CausesValidation="false"
            OnClick="btnExport_Click" />

    </div>

</div>


        <!-- Message -->
        <asp:Label
            ID="lblGridMessage"
            runat="server"
            CssClass="grid-message">
        </asp:Label>


        <!-- Grid -->
        <div class="student-table-wrapper">

            <asp:GridView
    ID="gvStudents"
    runat="server"
    AutoGenerateColumns="False"
    CssClass="student-grid"
    GridLines="None"
    AllowSorting="true"
    OnSorting="gvStudents_Sorting"
    EmptyDataText="No student records found.">

                <Columns>

    <asp:BoundField
        DataField="StudentID"
        HeaderText="Student ID" />

    <asp:TemplateField HeaderText="Photo">
        <ItemTemplate>

            <asp:Image
                ID="imgStudent"
                runat="server"
                CssClass="student-photo"
                ImageUrl='<%# Eval("ProfilePhoto") %>'
                AlternateText="Student Photo" />

        </ItemTemplate>
    </asp:TemplateField>

    <asp:BoundField
    DataField="FullName"
    HeaderText="Student Name"
    SortExpression="FullName" />

   <asp:BoundField
    DataField="Email"
    HeaderText="Email Address"
    SortExpression="Email" />

    <asp:BoundField
        DataField="MobileNumber"
        HeaderText="Mobile Number" />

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
    DataField="RegistrationDate"
    HeaderText="Registration Date"
    SortExpression="RegistrationDate"
    DataFormatString="{0:dd MMM yyyy hh:mm tt}" />

</Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>
