<%@ Page Title="Admin Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminDashboard.aspx.cs"
    Inherits="Student_Registration_system.AdminDashboard" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="admin-dashboard">

    <div class="admin-header">

        <div>
            <h1>Administrator Dashboard</h1>
            <p>
                Welcome,
                <asp:Label ID="lblAdminName"
                    runat="server" />!
            </p>
        </div>

        <asp:Button
            ID="btnLogout"
            runat="server"
            Text="Logout"
            CssClass="logout-btn"
            OnClick="btnLogout_Click" />

    </div>

    <div class="dashboard-cards">

        <div class="stat-card">

            <div class="icon blue">👥</div>

            <h4>Total Registered</h4>

            <asp:Label
                ID="lblTotalStudents"
                runat="server"
                CssClass="stat-number" />

        </div>

        <div class="stat-card">

            <div class="icon green">✅</div>

            <h4>Active Students</h4>

            <asp:Label
                ID="lblActiveStudents"
                runat="server"
                CssClass="stat-number green-text" />

        </div>

        <div class="stat-card">

            <div class="icon orange">⛔</div>

            <h4>Inactive Students</h4>

            <asp:Label
                ID="lblInactiveStudents"
                runat="server"
                CssClass="stat-number orange-text" />

        </div>

        <div class="stat-card">

            <div class="icon purple">📋</div>

            <h4>Pending Approval</h4>

            <asp:Label
                ID="lblPending"
                runat="server"
                CssClass="stat-number purple-text" />

        </div>

        <div class="stat-card">

            <div class="icon green">✔</div>

            <h4>Approved</h4>

            <asp:Label
                ID="lblApproved"
                runat="server"
                CssClass="stat-number green-text" />

        </div>

        <div class="stat-card">

            <div class="icon red">✖</div>

            <h4>Rejected</h4>

            <asp:Label
                ID="lblRejected"
                runat="server"
                CssClass="stat-number red-text" />

        </div>

    </div>

</div>
</asp:Content>