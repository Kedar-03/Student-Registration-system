<%@ Page Title="Change Password"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ChangePassword.aspx.cs"
    Inherits="Student_Registration_system.ChangePassword" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="change-password-container">

        <div class="change-password-card">

            <div class="change-password-header">
                <h2>Change Password</h2>
                <p>Update the password used to access your student account.</p>
            </div>

            <asp:Label
                ID="lblPasswordMessage"
                runat="server"
                CssClass="password-message">
            </asp:Label>


            <div class="password-form">

                <div class="form-group">
                    <label>Current Password</label>

                    <asp:TextBox
                        ID="txtCurrentPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        placeholder="Enter current password">
                    </asp:TextBox>
                </div>


                <div class="form-group">
                    <label>New Password</label>

                    <asp:TextBox
                        ID="txtNewPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        placeholder="Enter new password">
                    </asp:TextBox>

                    <span class="password-note">
                        Password must contain at least 8 characters.
                    </span>
                </div>


                <div class="form-group">
                    <label>Confirm New Password</label>

                    <asp:TextBox
                        ID="txtConfirmPassword"
                        runat="server"
                        TextMode="Password"
                        CssClass="form-control"
                        placeholder="Re-enter new password">
                    </asp:TextBox>
                </div>


                <div class="change-password-actions">

                    <asp:Button
                        ID="btnChangePassword"
                        runat="server"
                        Text="Change Password"
                        CssClass="change-password-btn"
                        OnClick="btnChangePassword_Click" />

                    <asp:Button
                        ID="btnBackDashboard"
                        runat="server"
                        Text="Back to Dashboard"
                        CssClass="password-back-btn"
                        CausesValidation="false"
                        OnClick="btnBackDashboard_Click" />

                </div>

            </div>

        </div>

    </div>

</asp:Content>