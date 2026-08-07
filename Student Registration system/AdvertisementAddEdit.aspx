<%@ Page Title="Add Advertisement"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdvertisementAddEdit.aspx.cs"
    Inherits="Student_Registration_system.AdvertisementAddEdit" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<div class="container mt-4">

    <div class="card shadow p-4">

        <h2>Add Advertisement</h2>

        <hr />

        <div class="mb-3">
            <label>Advertisement Title</label>

            <asp:TextBox
                ID="txtTitle"
                runat="server"
                CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Description</label>

            <asp:TextBox
                ID="txtDescription"
                runat="server"
                TextMode="MultiLine"
                Rows="5"
                CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Advertisement Image</label>

            <asp:FileUpload
                ID="fuImage"
                runat="server"
                CssClass="form-control" />
        </div>

        <div class="mb-3">
            <label>Display Order</label>

            <asp:TextBox
                ID="txtDisplayOrder"
                runat="server"
                Text="1"
                CssClass="form-control" />
        </div>

        <div class="form-check mb-3">

            <asp:CheckBox
                ID="chkActive"
                runat="server"
                Checked="true"
                Text=" Active Advertisement" />

        </div>

        <asp:Button
            ID="btnSave"
            runat="server"
            Text="Save Advertisement"
            CssClass="btn btn-success"
            OnClick="btnSave_Click"/>

        <asp:Button
            ID="btnCancel"
            runat="server"
            Text="Cancel"
            CssClass="btn btn-secondary"
            PostBackUrl="~/AdvertisementManagement.aspx" />

    </div>

</div>

</asp:Content>