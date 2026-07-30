<%@ Page Title="Student Dashboard"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Dashboard.aspx.cs"
    Inherits="Student_Registration_system.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="dashboard-container">

        <!-- Dashboard Header -->
        <div class="dashboard-header">

            <div>
                <h2>Student Dashboard</h2>

                <p>
                    Welcome,
                    <asp:Label
                        ID="lblWelcomeName"
                        runat="server" />.
                </p>
            </div>


            <!-- Quick Actions -->
            <div class="dashboard-actions">

                <asp:Button
                    ID="btnEditProfile"
                    runat="server"
                    Text="Edit Profile"
                    CssClass="dashboard-edit-btn"
                    OnClick="btnEditProfile_Click" />

                <asp:Button
                    ID="btnChangePassword"
                    runat="server"
                    Text="Change Password"
                    CssClass="dashboard-password-btn"
                    OnClick="btnChangePassword_Click" />

                <asp:Button
                    ID="btnLogout"
                    runat="server"
                    Text="Logout"
                    CssClass="dashboard-logout-btn"
                    OnClick="btnLogout_Click" />

            </div>

        </div>


        <!-- Dashboard Message -->
        <asp:Label
            ID="lblDashboardMessage"
            runat="server"
            CssClass="dashboard-message">
        </asp:Label>


        <!-- Profile Card -->
        <div class="profile-card">


            <!-- Profile Photo -->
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


            <!-- Profile Information -->
            <div class="profile-information">

                <h3>Profile Information</h3>

                <div class="profile-grid">


                    <!-- Student ID -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Student ID
                        </span>

                        <asp:Label
                            ID="lblStudentID"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Full Name -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Full Name
                        </span>

                        <asp:Label
                            ID="lblFullName"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Email -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Email Address
                        </span>

                        <asp:Label
                            ID="lblEmail"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Mobile -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Mobile Number
                        </span>

                        <asp:Label
                            ID="lblMobile"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Gender -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Gender
                        </span>

                        <asp:Label
                            ID="lblGender"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Date of Birth -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Date of Birth
                        </span>

                        <asp:Label
                            ID="lblDOB"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Registration Date -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Registration Date
                        </span>

                        <asp:Label
                            ID="lblRegistrationDate"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Last Login -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Last Login Date &amp; Time
                        </span>

                        <asp:Label
                            ID="lblLastLogin"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Country -->
                    <div class="profile-item">

                        <span class="profile-label">
                            Country
                        </span>

                        <asp:Label
                            ID="lblCountry"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- State -->
                    <div class="profile-item">

                        <span class="profile-label">
                            State
                        </span>

                        <asp:Label
                            ID="lblState"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- District -->
                    <div class="profile-item">

                        <span class="profile-label">
                            District
                        </span>

                        <asp:Label
                            ID="lblDistrict"
                            runat="server"
                            CssClass="profile-value" />

                    </div>


                    <!-- Address -->
                    <div class="profile-item profile-address">

                        <span class="profile-label">
                            Address
                        </span>

                        <asp:Label
                            ID="lblAddress"
                            runat="server"
                            CssClass="profile-value" />

                    </div>

                </div>

            </div>

        </div>

    </div>

</asp:Content>