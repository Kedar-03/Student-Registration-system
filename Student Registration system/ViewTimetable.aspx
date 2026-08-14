<%@ Page
    Title="View & Edit Timetable"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ViewTimetable.aspx.cs"
    Inherits="Student_Registration_system.ViewTimetable"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<style>

    /* =========================================================
       PAGE
       ========================================================= */

    .timetable-page {
        max-width: 1400px;
        margin: 35px auto 60px;
        padding: 0 20px;
    }


    /* =========================================================
       HEADER
       ========================================================= */

    .page-header {
        background: linear-gradient(135deg, #0f172a, #0891b2);
        color: white;
        padding: 32px 38px;
        border-radius: 18px;
        margin-bottom: 25px;
        box-shadow: 0 12px 30px rgba(15,23,42,.15);
    }

    .page-header h1 {
        margin: 0 0 8px;
        color: white;
        font-size: 30px;
    }

    .page-header p {
        margin: 0;
        color: #cffafe;
        font-size: 14px;
    }


    /* =========================================================
       CARDS
       ========================================================= */

    .section-card {
        background: white;
        border: 1px solid #e2e8f0;
        border-radius: 16px;
        padding: 25px;
        margin-bottom: 25px;
        box-shadow: 0 8px 25px rgba(15,23,42,.06);
    }

    .section-title {
        margin: 0 0 20px;
        color: #0f172a;
        font-size: 20px;
    }


    /* =========================================================
       SELECTION
       ========================================================= */

    .selection-grid {
        display: grid;
        grid-template-columns: 1fr 1fr 1fr auto;
        gap: 15px;
        align-items: end;
    }

    .field {
        display: flex;
        flex-direction: column;
    }

    .field label {
        font-size: 13px;
        font-weight: 600;
        color: #334155;
        margin-bottom: 7px;
    }

    .input-control {
        height: 42px;
        padding: 8px 11px;
        border: 1px solid #cbd5e1;
        border-radius: 8px;
        background: white;
        color: #0f172a;
        box-sizing: border-box;
        width: 100%;
    }

    .input-control:focus {
        border-color: #0891b2;
        outline: none;
        box-shadow: 0 0 0 3px rgba(8,145,178,.10);
    }

    .btn-view {
        height: 42px;
        padding: 0 20px;
        border: none;
        border-radius: 8px;
        background: #0891b2;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-view:hover {
        background: #0e7490;
    }


    /* =========================================================
       TIMETABLE
       ========================================================= */

    .timetable-wrapper {
        overflow-x: auto;
        border: 1px solid #e2e8f0;
        border-radius: 12px;
    }

    .timetable {
        width: 100%;
        min-width: 1050px;
        border-collapse: collapse;
    }

    .timetable th {
        background: #0f172a;
        color: white;
        padding: 14px 10px;
        font-size: 13px;
        text-align: center;
        border-right: 1px solid #334155;
    }

    .timetable th:first-child {
        width: 150px;
    }

    .timetable td {
        border: 1px solid #e2e8f0;
        padding: 8px;
        vertical-align: top;
        min-width: 150px;
        height: 105px;
        background: white;
    }

    .period-cell {
        background: #f8fafc !important;
        text-align: center;
        vertical-align: middle !important;
        font-weight: 600;
        color: #334155;
    }

    .period-name {
        display: block;
        color: #0f172a;
        font-size: 13px;
        margin-bottom: 5px;
    }

    .period-time {
        display: block;
        color: #64748b;
        font-size: 11px;
    }


    /* =========================================================
       SUBJECT
       ========================================================= */

    .subject-box {
        background: #ecfeff;
        border: 1px solid #a5f3fc;
        border-left: 4px solid #0891b2;
        border-radius: 8px;
        padding: 10px;
        min-height: 82px;
    }

    .subject-name {
        font-weight: 700;
        color: #0f172a;
        font-size: 13px;
        margin-bottom: 7px;
    }

    .subject-detail {
        font-size: 11px;
        color: #475569;
        line-height: 1.6;
    }

    .empty-slot {
        text-align: center;
        color: #94a3b8;
        font-size: 12px;
        padding-top: 30px;
    }

    .break-slot {
        background: #fff7ed !important;
        color: #c2410c;
        text-align: center;
        vertical-align: middle !important;
        font-weight: 700;
    }


    /* =========================================================
       EDIT BUTTON
       ========================================================= */

    .edit-button {
        display: inline-block;
        margin-top: 7px;
        padding: 6px 12px;
        border-radius: 5px;
        background: #0891b2;
        color: white !important;
        text-decoration: none;
        font-size: 10px;
        border: none;
        cursor: pointer;
        font-weight: 600;
    }

    .edit-button:hover {
        background: #0e7490;
    }


    /* =========================================================
       EDIT PANEL
       ========================================================= */

    .edit-panel {
        background: #f8fafc;
        border: 1px solid #cbd5e1;
        border-radius: 12px;
        padding: 22px;
        margin-top: 25px;
    }

    .edit-panel h3 {
        margin-top: 0;
        color: #0f172a;
    }

    .edit-grid {
        display: grid;
        grid-template-columns: repeat(2, 1fr);
        gap: 16px;
    }

    .edit-actions {
        margin-top: 20px;
        display: flex;
        gap: 10px;
    }

    .btn-save {
        border: none;
        padding: 10px 20px;
        border-radius: 7px;
        background: #059669;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-save:hover {
        background: #047857;
    }

    .btn-cancel {
        border: none;
        padding: 10px 20px;
        border-radius: 7px;
        background: #64748b;
        color: white;
        font-weight: 600;
        cursor: pointer;
    }

    .btn-cancel:hover {
        background: #475569;
    }

    .info-message {
        display: block;
        margin-top: 15px;
        padding: 12px 15px;
        border-radius: 8px;
        background: #eff6ff;
        color: #1d4ed8;
        font-size: 13px;
    }

    .success-message {
        background: #ecfdf5;
        color: #047857;
        border: 1px solid #a7f3d0;
    }

    .error-message {
        background: #fef2f2;
        color: #b91c1c;
        border: 1px solid #fecaca;
    }


    /* =========================================================
       RESPONSIVE
       ========================================================= */

    @media(max-width: 1000px) {

        .selection-grid {
            grid-template-columns: 1fr 1fr;
        }

    }

    @media(max-width: 700px) {

        .selection-grid {
            grid-template-columns: 1fr;
        }

        .edit-grid {
            grid-template-columns: 1fr;
        }

        .page-header {
            padding: 25px;
        }

        .page-header h1 {
            font-size: 24px;
        }

        .section-card {
            padding: 18px;
        }

    }

</style>


<div class="timetable-page">


    <!-- =====================================================
         PAGE HEADER
         ===================================================== -->

    <div class="page-header">

        <h1>
            View &amp; Edit Timetable
        </h1>

        <p>
            View generated schedules and safely modify timetable
            slots with automatic conflict validation.
        </p>

    </div>


    <!-- =====================================================
         SELECTION
         ===================================================== -->

    <div class="section-card">

        <h2 class="section-title">
            Select Timetable
        </h2>

        <div class="selection-grid">


            <!-- Academic Year -->

            <div class="field">

                <label>
                    Academic Year
                </label>

                <asp:DropDownList
                    ID="ddlAcademicYear"
                    runat="server"
                    CssClass="input-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlAcademicYear_SelectedIndexChanged">
                </asp:DropDownList>

            </div>


            <!-- Institute -->

            <div class="field">

                <label>
                    Institute
                </label>

                <asp:DropDownList
                    ID="ddlInstitute"
                    runat="server"
                    CssClass="input-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlInstitute_SelectedIndexChanged">
                </asp:DropDownList>

            </div>


            <!-- Division -->

            <div class="field">

                <label>
                    Division / Class
                </label>

                <asp:DropDownList
                    ID="ddlDivision"
                    runat="server"
                    CssClass="input-control">
                </asp:DropDownList>

            </div>


            <!-- View -->

            <asp:Button
                ID="btnView"
                runat="server"
                Text="View Timetable"
                CssClass="btn-view"
                OnClick="btnView_Click" />

        </div>

    </div>


    <!-- =====================================================
         TIMETABLE
         ===================================================== -->

    <asp:Panel
        ID="pnlTimetable"
        runat="server"
        Visible="false"
        CssClass="section-card">

        <h2 class="section-title">
            Weekly Timetable
        </h2>


        <div class="timetable-wrapper">

            <asp:Table
                ID="tblTimetable"
                runat="server"
                CssClass="timetable">
            </asp:Table>

        </div>


        <!-- =================================================
             EDIT PANEL

             IMPORTANT:
             Do NOT set Visible="false".

             JavaScript needs this panel to exist in HTML.
             We hide it using CSS instead.
             ================================================= -->

        <asp:Panel
            ID="pnlEdit"
            runat="server"
            CssClass="edit-panel"
            Style="display:none;">

            <h3>
                Edit Timetable Slot
            </h3>


            <!-- Hidden Timetable ID -->

            <asp:HiddenField
                ID="hdnTimetableID"
                runat="server" />


            <div class="edit-grid">


                <!-- Subject -->

                <div class="field">

                    <label>
                        Subject
                    </label>

                    <asp:DropDownList
                        ID="ddlEditSubject"
                        runat="server"
                        CssClass="input-control">
                    </asp:DropDownList>

                </div>


                <!-- Faculty -->

                <div class="field">

                    <label>
                        Faculty
                    </label>

                    <asp:DropDownList
                        ID="ddlEditFaculty"
                        runat="server"
                        CssClass="input-control">
                    </asp:DropDownList>

                </div>


                <!-- Day -->

                <div class="field">

                    <label>
                        Working Day
                    </label>

                    <asp:DropDownList
                        ID="ddlEditDay"
                        runat="server"
                        CssClass="input-control">
                    </asp:DropDownList>

                </div>


                <!-- Period -->

                <div class="field">

                    <label>
                        Period
                    </label>

                    <asp:DropDownList
                        ID="ddlEditPeriod"
                        runat="server"
                        CssClass="input-control">
                    </asp:DropDownList>

                </div>


                <!-- Room -->

                <div class="field">

                    <label>
                        Room
                    </label>

                    <asp:DropDownList
                        ID="ddlEditRoom"
                        runat="server"
                        CssClass="input-control">
                    </asp:DropDownList>

                </div>

            </div>


            <div class="edit-actions">

                <asp:Button
                    ID="btnSaveEdit"
                    runat="server"
                    Text="Validate &amp; Save"
                    CssClass="btn-save"
                    OnClick="btnSaveEdit_Click" />

                <asp:Button
                    ID="btnCancelEdit"
                    runat="server"
                    Text="Cancel"
                    CssClass="btn-cancel"
                    CausesValidation="false"
                    OnClick="btnCancelEdit_Click" />

            </div>


            <asp:Label
                ID="lblEditMessage"
                runat="server"
                CssClass="info-message" />

        </asp:Panel>

    </asp:Panel>

</div>


<!-- =========================================================
     JAVASCRIPT
     ========================================================= -->

<script type="text/javascript">

    function openEdit(timetableID) {

        console.log("Opening timetable ID: " + timetableID);


        /*
         * Store TimetableID
         * in ASP.NET HiddenField.
         */

        var hiddenField =
            document.getElementById(
                '<%= hdnTimetableID.ClientID %>'
            );


        if (hiddenField) {

            hiddenField.value = timetableID;

            console.log(
                "HiddenField value set to: "
                + hiddenField.value
            );

        }
        else {

            console.error(
                "HiddenField not found."
            );

            return;

        }


        /*
         * Find edit panel.
         */

        var panel =
            document.getElementById(
                '<%= pnlEdit.ClientID %>'
            );


        if (panel) {

            panel.style.display = 'block';

            panel.scrollIntoView({
                behavior: 'smooth',
                block: 'center'
            });

        }
        else {

            console.error(
                "Edit panel not found."
            );

        }

    }


    /*
     * Close edit panel.
     */

    function closeEditPanel() {

        var panel =
            document.getElementById(
                '<%= pnlEdit.ClientID %>'
            );


        if (panel) {

            panel.style.display = 'none';

        }

    }

</script>

</asp:Content>