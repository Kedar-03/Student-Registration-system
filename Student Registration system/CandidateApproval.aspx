<%@ Page Title="Candidate Approval"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CandidateApproval.aspx.cs"
    Inherits="Student_Registration_system.CandidateApproval" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="approval-container">

    <div class="approval-header">

        <h2>Candidate Approval Management</h2>

        <p>
            Review student applications and manage approval status.
        </p>

    </div>

    <asp:GridView
        ID="gvStudents"
        runat="server"
        AutoGenerateColumns="False"
        CssClass="approval-grid"
        GridLines="None"
        OnRowCommand="gvStudents_RowCommand">

        <Columns>

            <asp:BoundField
                DataField="StudentID"
                HeaderText="Student ID" />

            <asp:BoundField
                DataField="FullName"
                HeaderText="Student Name" />

            <asp:BoundField
                DataField="Email"
                HeaderText="Email" />

            <asp:BoundField
                DataField="ApprovalStatus"
                HeaderText="Approval Status" />

            <asp:BoundField
                DataField="AccountStatus"
                HeaderText="Account Status" />

<asp:TemplateField HeaderText="Actions">

    <ItemTemplate>

        <asp:Button
            ID="btnApprove"
            runat="server"
            Text="Approve"
            CommandName="Approve"
            CommandArgument='<%# Eval("StudentID") %>'
            CssClass="approve-btn" />

        <asp:Button
            ID="btnReject"
            runat="server"
            Text="Reject"
            CommandName="Reject"
            CommandArgument='<%# Eval("StudentID") %>'
            CssClass="reject-btn" />

        <asp:Button
    ID="btnReset"
    runat="server"
    Text="Reset"
    CommandName="Reset"
    CommandArgument='<%# Eval("StudentID") %>'
    CssClass="reset-btn" />
        <asp:Button
ID="btnToggleStatus"
runat="server"
Text="Activate / Deactivate"
CommandName="ToggleStatus"
CommandArgument='<%# Eval("StudentID") %>'
CssClass="toggle-btn" />
    </ItemTemplate>

    
</asp:TemplateField>

        </Columns>

    </asp:GridView>
    <asp:Panel
    ID="pnlReject"
    runat="server"
    Visible="false"
    CssClass="reject-panel">

    <h3>Reject Application</h3>

    <asp:HiddenField
        ID="hfRejectStudentID"
        runat="server" />

    <label>Rejection Remark</label>

    <asp:TextBox
        ID="txtRejectRemark"
        runat="server"
        TextMode="MultiLine"
        Rows="4"
        CssClass="form-control">
    </asp:TextBox>

    <br /><br />

    <asp:Button
        ID="btnConfirmReject"
        runat="server"
        Text="Reject Student"
        CssClass="reject-btn"
        OnClick="btnConfirmReject_Click" />

    <asp:Button
        ID="btnCancelReject"
        runat="server"
        Text="Cancel"
        CssClass="approve-btn"
        OnClick="btnCancelReject_Click" />

</asp:Panel>

</div>

</asp:Content>