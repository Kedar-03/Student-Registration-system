<%@ Page Title="Admin Login"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdminLogin.aspx.cs"
    Inherits="Student_Registration_system.AdminLogin" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="admin-login-container">

    <div class="admin-login-card">

        <h2>Administrator Login</h2>

        <p>
            Sign in to access the Admin Dashboard.
        </p>

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="login-message">
        </asp:Label>


        <!-- Username -->

        <div class="form-group">

            <label>Username</label>

            <asp:TextBox
                ID="txtUsername"
                runat="server"
                CssClass="form-control"
                placeholder="Enter username">
            </asp:TextBox>

        </div>


        <!-- Password -->

        <div class="form-group">

            <label>Password</label>

            <asp:TextBox
                ID="txtPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control"
                placeholder="Enter password">
            </asp:TextBox>

        </div>


        <!-- CAPTCHA -->

        <div class="form-group">

            <label>CAPTCHA</label>

            <div class="captcha-row">

                <asp:Label
                    ID="lblCaptcha"
                    runat="server"
                    CssClass="captcha-code">
                </asp:Label>

                <asp:Button
                    ID="btnRefreshCaptcha"
                    runat="server"
                    Text="↻"
                    CssClass="refresh-btn"
                    CausesValidation="false"
                    OnClick="btnRefreshCaptcha_Click" />

            </div>

            <asp:TextBox
                ID="txtCaptcha"
                runat="server"
                CssClass="form-control"
                placeholder="Enter CAPTCHA">
            </asp:TextBox>

        </div>


        <asp:Button
            ID="btnLogin"
            runat="server"
            Text="Login"
            CssClass="admin-login-btn"
            OnClick="btnLogin_Click" />

    </div>

</div>

</asp:Content>