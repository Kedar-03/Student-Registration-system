<%@ Page
    Title="Academic Setup"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AcademicSetup.aspx.cs"
    Inherits="Student_Registration_system.AcademicSetup"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    .academic-page {
        max-width: 1250px;
        margin: 35px auto 60px;
        padding: 0 25px;
    }

    .academic-header {
        background: linear-gradient(135deg, #0f172a, #1e40af);
        color: white;
        padding: 32px 38px;
        border-radius: 18px;
        margin-bottom: 28px;
        box-shadow: 0 12px 30px rgba(15,23,42,.16);
    }

    .academic-header h1 {
        margin: 0 0 8px;
        font-size: 30px;
        color: white;
    }

    .academic-header p {
        margin: 0;
        color: #cbd5e1;
        font-size: 14px;
    }

    .setup-section {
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
        color: #2563eb;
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

    .data-section {
        margin-top: 25px;
    }

    .table-wrapper {
        overflow-x: auto;
    }

    .data-table {
        width: 100%;
        border-collapse: collapse;
        min-width: 750px;
    }

    .data-table th {
        background: #1d4ed8;
        color: white;
        padding: 12px;
        text-align: left;
        font-size: 12px;
    }

    .data-table td {
        padding: 11px 12px;
        border-bottom: 1px solid #e2e8f0;
        font-size: 13px;
        color: #334155;
    }

    .data-table tr:hover td {
        background: #f8fafc;
    }

    .empty-message {
        padding: 20px;
        text-align: center;
        color: #64748b;
        background: #f8fafc;
        border-radius: 8px;
    }

    .status-active {
        display: inline-block;
        padding: 4px 9px;
        border-radius: 20px;
        background: #dcfce7;
        color: #15803d;
        font-size: 11px;
        font-weight: 600;
    }

    .status-inactive {
        display: inline-block;
        padding: 4px 9px;
        border-radius: 20px;
        background: #fee2e2;
        color: #b91c1c;
        font-size: 11px;
        font-weight: 600;
    }

    @media (max-width: 900px) {
        .form-grid {
            grid-template-columns: repeat(2, 1fr);
        }
    }

    @media (max-width: 600px) {
        .academic-page {
            padding: 0 15px;
        }

        .academic-header {
            padding: 25px;
        }

        .academic-header h1 {
            font-size: 25px;
        }

        .setup-section {
            padding: 20px;
        }

        .form-grid {
            grid-template-columns: 1fr;
        }
    }

</style>


<div class="academic-page">

    <!-- HEADER -->

    <div class="academic-header">

        <h1>
            Academic Setup
        </h1>

        <p>
            Configure academic years, institutes, divisions,
            subjects and faculty required for timetable generation.
        </p>

    </div>


    <!-- =====================================================
         ACADEMIC YEAR
    ====================================================== -->

    <div class="setup-section">

        <div class="section-heading">

            <div class="section-icon">
                📅
            </div>

            <div>
                <h2>Academic Year & Institute</h2>

                <p>
                    Configure the academic period and institution.
                </p>
            </div>

        </div>


        <div class="form-grid">

            <div class="form-group">

                <label>
                    Academic Year
                </label>

                <asp:TextBox
                    ID="txtAcademicYear"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: 2026-27">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Institute Name
                </label>

                <asp:TextBox
                    ID="txtInstituteName"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Enter institute name">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Institute Code
                </label>

                <asp:TextBox
                    ID="txtInstituteCode"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: INST001">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveAcademic"
                runat="server"
                Text="Save Academic Setup"
                CssClass="btn-primary-custom"
                OnClick="btnSaveAcademic_Click" />

            <asp:Button
                ID="btnResetAcademic"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnResetAcademic_Click" />

        </div>

    </div>


    <!-- =====================================================
         DIVISION / CLASS
    ====================================================== -->

    <div class="setup-section">

        <div class="section-heading">

            <div class="section-icon">
                🏫
            </div>

            <div>
                <h2>Division / Class</h2>

                <p>
                    Define the class/division and its student strength.
                </p>
            </div>

        </div>


        <div class="form-grid">

            <div class="form-group">

                <label>
                    Academic Year
                </label>

                <asp:DropDownList
                    ID="ddlDivisionAcademicYear"
                    runat="server"
                    CssClass="form-control-custom">
                </asp:DropDownList>

            </div>


            <div class="form-group">

                <label>
                    Institute
                </label>

                <asp:DropDownList
                    ID="ddlDivisionInstitute"
                    runat="server"
                    CssClass="form-control-custom">
                </asp:DropDownList>

            </div>


            <div class="form-group">

                <label>
                    Course / Program
                </label>

                <asp:DropDownList
                    ID="ddlDivisionCourse"
                    runat="server"
                    CssClass="form-control-custom">

                    <asp:ListItem
                        Text="-- Select Course --"
                        Value="">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="B.Tech"
                        Value="B.Tech">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="B.Sc"
                        Value="B.Sc">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="BCA"
                        Value="BCA">
                    </asp:ListItem>

                </asp:DropDownList>

            </div>


            <div class="form-group">

                <label>
                    Semester
                </label>

                <asp:TextBox
                    ID="txtDivisionSemester"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: 7">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Division / Class
                </label>

                <asp:TextBox
                    ID="txtDivisionName"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: A">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Class Strength
                </label>

                <asp:TextBox
                    ID="txtClassStrength"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Number"
                    placeholder="Example: 55">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveDivision"
                runat="server"
                Text="Save Division"
                CssClass="btn-primary-custom"
                OnClick="btnSaveDivision_Click" />

            <asp:Button
                ID="btnResetDivision"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnResetDivision_Click" />

        </div>


        <div class="data-section">

            <div class="table-wrapper">

                <asp:GridView
                    ID="gvDivisions"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="data-table"
                    GridLines="None">

                    <Columns>

                        <asp:BoundField
                            DataField="DivisionID"
                            HeaderText="ID" />

                        <asp:BoundField
                            DataField="AcademicYear"
                            HeaderText="Academic Year" />

                        <asp:BoundField
                            DataField="InstituteName"
                            HeaderText="Institute" />

                        <asp:BoundField
                            DataField="Course"
                            HeaderText="Course" />

                        <asp:BoundField
                            DataField="Semester"
                            HeaderText="Semester" />

                        <asp:BoundField
                            DataField="DivisionName"
                            HeaderText="Division" />

                        <asp:BoundField
                            DataField="ClassStrength"
                            HeaderText="Strength" />

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>


    <!-- =====================================================
         SUBJECTS
    ====================================================== -->

    <div class="setup-section">

        <div class="section-heading">

            <div class="section-icon">
                📚
            </div>

            <div>
                <h2>Subjects</h2>

                <p>
                    Configure subjects and their timetable requirements.
                </p>
            </div>

        </div>


        <div class="form-grid">

            <div class="form-group">

                <label>
                    Subject Code
                </label>

                <asp:TextBox
                    ID="txtSubjectCode"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: CS701">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Subject Name
                </label>

                <asp:TextBox
                    ID="txtSubjectName"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Enter subject name">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Course
                </label>

                <asp:DropDownList
                    ID="ddlSubjectCourse"
                    runat="server"
                    CssClass="form-control-custom">

                    <asp:ListItem
                        Text="-- Select Course --"
                        Value="">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="B.Tech"
                        Value="B.Tech">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="B.Sc"
                        Value="B.Sc">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="BCA"
                        Value="BCA">
                    </asp:ListItem>

                </asp:DropDownList>

            </div>


            <div class="form-group">

                <label>
                    Semester
                </label>

                <asp:TextBox
                    ID="txtSubjectSemester"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: 7">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Subject Type
                </label>

                <asp:DropDownList
                    ID="ddlSubjectType"
                    runat="server"
                    CssClass="form-control-custom">

                    <asp:ListItem
                        Text="-- Select Type --"
                        Value="">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Theory"
                        Value="Theory">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Practical"
                        Value="Practical">
                    </asp:ListItem>

                    <asp:ListItem
                        Text="Tutorial"
                        Value="Tutorial">
                    </asp:ListItem>

                </asp:DropDownList>

            </div>


            <div class="form-group">

                <label>
                    Weekly Hours
                </label>

                <asp:TextBox
                    ID="txtWeeklyHours"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Number"
                    Text="1">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveSubject"
                runat="server"
                Text="Save Subject"
                CssClass="btn-primary-custom"
                OnClick="btnSaveSubject_Click" />

            <asp:Button
                ID="btnResetSubject"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnResetSubject_Click" />

        </div>


        <div class="data-section">

            <div class="table-wrapper">

                <asp:GridView
                    ID="gvSubjects"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="data-table"
                    GridLines="None">

                    <Columns>

                        <asp:BoundField
                            DataField="SubjectID"
                            HeaderText="ID" />

                        <asp:BoundField
                            DataField="SubjectCode"
                            HeaderText="Code" />

                        <asp:BoundField
                            DataField="SubjectName"
                            HeaderText="Subject" />

                        <asp:BoundField
                            DataField="Course"
                            HeaderText="Course" />

                        <asp:BoundField
                            DataField="Semester"
                            HeaderText="Semester" />

                        <asp:BoundField
                            DataField="SubjectType"
                            HeaderText="Type" />

                        <asp:BoundField
                            DataField="WeeklyHours"
                            HeaderText="Weekly Hours" />

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>


    <!-- =====================================================
         FACULTY
    ====================================================== -->

    <div class="setup-section">

        <div class="section-heading">

            <div class="section-icon">
                👨‍🏫
            </div>

            <div>
                <h2>Faculty</h2>

                <p>
                    Add faculty members who can be assigned to subjects.
                </p>
            </div>

        </div>


        <div class="form-grid">

            <div class="form-group">

                <label>
                    Faculty Name
                </label>

                <asp:TextBox
                    ID="txtFacultyName"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Enter faculty name">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Employee Code
                </label>

                <asp:TextBox
                    ID="txtEmployeeCode"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: FAC001">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Email
                </label>

                <asp:TextBox
                    ID="txtFacultyEmail"
                    runat="server"
                    CssClass="form-control-custom"
                    TextMode="Email"
                    placeholder="faculty@example.com">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Mobile Number
                </label>

                <asp:TextBox
                    ID="txtFacultyMobile"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Enter mobile number">
                </asp:TextBox>

            </div>


            <div class="form-group">

                <label>
                    Department
                </label>

                <asp:TextBox
                    ID="txtFacultyDepartment"
                    runat="server"
                    CssClass="form-control-custom"
                    placeholder="Example: Computer Science">
                </asp:TextBox>

            </div>

        </div>


        <div class="form-actions">

            <asp:Button
                ID="btnSaveFaculty"
                runat="server"
                Text="Save Faculty"
                CssClass="btn-primary-custom"
                OnClick="btnSaveFaculty_Click" />

            <asp:Button
                ID="btnResetFaculty"
                runat="server"
                Text="Reset"
                CssClass="btn-secondary-custom"
                CausesValidation="false"
                OnClick="btnResetFaculty_Click" />

        </div>


        <div class="data-section">

            <div class="table-wrapper">

                <asp:GridView
                    ID="gvFaculty"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="data-table"
                    GridLines="None">

                    <Columns>

                        <asp:BoundField
                            DataField="FacultyID"
                            HeaderText="ID" />

                        <asp:BoundField
                            DataField="FacultyName"
                            HeaderText="Faculty Name" />

                        <asp:BoundField
                            DataField="EmployeeCode"
                            HeaderText="Employee Code" />

                        <asp:BoundField
                            DataField="Email"
                            HeaderText="Email" />

                        <asp:BoundField
                            DataField="Department"
                            HeaderText="Department" />

                    </Columns>

                </asp:GridView>

            </div>

        </div>

    </div>

</div>

</asp:Content>