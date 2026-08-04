<%@ Page Title="Create Admin"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="CreateAdmin.aspx.cs"
    Inherits="Student_Registration_system.CreateAdmin" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="admin-login-container">

    <div class="admin-login-card">

        <h2>Create Administrator</h2>

        <asp:Label
            ID="lblMessage"
            runat="server">
        </asp:Label>

        <div class="form-group">

            <label>Full Name</label>

            <asp:TextBox
                ID="txtFullName"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>Username</label>

            <asp:TextBox
                ID="txtUsername"
                runat="server"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>Password</label>

            <asp:TextBox
                ID="txtPassword"
                runat="server"
                TextMode="Password"
                CssClass="form-control">
            </asp:TextBox>

        </div>

        <div class="form-group">

            <label>Role</label>

            <asp:DropDownList
                ID="ddlRole"
                runat="server"
                CssClass="form-control">

                <asp:ListItem>Super Admin</asp:ListItem>
                <asp:ListItem>Administrator</asp:ListItem>

            </asp:DropDownList>

        </div>

        <asp:Button
            ID="btnCreate"
            runat="server"
            Text="Create Admin"
            CssClass="admin-login-btn"
            OnClick="btnCreate_Click" />

    </div>

</div>

</asp:Content>