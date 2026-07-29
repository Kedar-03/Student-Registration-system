<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Student_Registration_system.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="dashboard-container">

        <div class="dashboard-header">

            <div>
                <h2>Student Dashboard</h2>
                <p>Welcome, <asp:Label ID="lblWelcomeName" runat="server" />.</p>
            </div>

            <div class="dashboard-actions">

                <asp:Button
                    ID="btnEditProfile"
                    runat="server"
                    Text="Update Profile"
                    CssClass="dashboard-edit-btn"
                    OnClick="btnEditProfile_Click" />

                <asp:Button
                    ID="btnLogout"
                    runat="server"
                    Text="Logout"
                    CssClass="dashboard-logout-btn"
                    OnClick="btnLogout_Click" />

            </div>

        </div>


        <asp:Label
            ID="lblDashboardMessage"
            runat="server"
            CssClass="dashboard-message">
        </asp:Label>


        <div class="profile-card">

            <div class="profile-photo-section">

                <asp:Image
                    ID="imgProfile"
                    runat="server"
                    CssClass="dashboard-profile-photo"
                    AlternateText="Profile Photo" />

                <asp:Label
                    ID="lblProfileName"
                    runat="server"
                    CssClass="profile-name">
                </asp:Label>

                <span class="profile-status">
                    Verified Student
                </span>

            </div>


            <div class="profile-information">

                <h3>Profile Information</h3>

                <div class="profile-grid">

                    <div class="profile-item">
                        <span class="profile-label">Student ID</span>
                        <asp:Label ID="lblStudentID" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">Full Name</span>
                        <asp:Label ID="lblFullName" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">Email Address</span>
                        <asp:Label ID="lblEmail" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">Mobile Number</span>
                        <asp:Label ID="lblMobile" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">Country</span>
                        <asp:Label ID="lblCountry" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">State</span>
                        <asp:Label ID="lblState" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">District</span>
                        <asp:Label ID="lblDistrict" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">Gender</span>
                        <asp:Label ID="lblGender" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item">
                        <span class="profile-label">Date of Birth</span>
                        <asp:Label ID="lblDOB" runat="server" CssClass="profile-value" />
                    </div>

                    <div class="profile-item profile-address">
                        <span class="profile-label">Address</span>
                        <asp:Label ID="lblAddress" runat="server" CssClass="profile-value" />
                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>