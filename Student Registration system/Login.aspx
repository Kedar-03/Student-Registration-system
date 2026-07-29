<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Student_Registration_system.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="student-login-page">

        <div class="login-card">

            <div class="login-header">
                <div class="login-icon">🎓</div>

                <h2>Student Login</h2>

                <p>
                    Sign in using your registered email address
                    and mobile number.
                </p>
            </div>


            <!-- Email -->
            <div class="login-form-group">

                <label>Email Address</label>

                <asp:TextBox
                    ID="txtLoginEmail"
                    runat="server"
                    TextMode="Email"
                    CssClass="login-control"
                    placeholder="Enter registered email address">
                </asp:TextBox>

            </div>


            <!-- Password -->
            <div class="login-form-group">

                <label>Password</label>

                <asp:TextBox
                    ID="txtLoginPassword"
                    runat="server"
                    TextMode="Password"
                    MaxLength="10"
                    CssClass="login-control"
                    placeholder="Enter registered 10-digit mobile number">
                </asp:TextBox>

                <span class="login-note">
                    Use your registered 10-digit mobile number.
                </span>

            </div>


            <!-- CAPTCHA -->
            <div class="login-form-group">

                <label>CAPTCHA Verification</label>

                <div class="captcha-container">

                    <asp:Label
                        ID="lblCaptcha"
                        runat="server"
                        CssClass="captcha-code">
                    </asp:Label>

                    <asp:Button
                        ID="btnRefreshCaptcha"
                        runat="server"
                        Text="↻"
                        CssClass="captcha-refresh"
                        CausesValidation="false"
                        ToolTip="Generate new CAPTCHA"
                        OnClick="btnRefreshCaptcha_Click" />

                </div>


                <asp:TextBox
                    ID="txtCaptcha"
                    runat="server"
                    CssClass="login-control captcha-input"
                    MaxLength="6"
                    autocomplete="off"
                    placeholder="Enter the CAPTCHA shown above">
                </asp:TextBox>

            </div>


            <!-- Login -->
            <asp:Button
                ID="btnLogin"
                runat="server"
                Text="Login"
                CssClass="student-login-btn"
                OnClick="btnLogin_Click" />


            <!-- Message -->
            <asp:Label
                ID="lblLoginMessage"
                runat="server"
                CssClass="login-message">
            </asp:Label>

        </div>

    </div>

</asp:Content>