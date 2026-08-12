<%@ Page
    Title="Advertisement Management"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AdvertisementManagement.aspx.cs"
    Inherits="Student_Registration_system.AdvertisementManagement"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <div class="d-flex justify-content-between align-items-center mb-4">

            <h2>Advertisement Management</h2>

            <asp:Button
                ID="btnAddAdvertisement"
                runat="server"
                Text="+ Add Advertisement"
                CssClass="btn btn-primary"
                PostBackUrl="~/AdvertisementAddEdit.aspx" />

        </div>


        <asp:GridView
            ID="gvAdvertisements"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-bordered table-hover"
            OnRowCommand="gvAdvertisements_RowCommand">

            <Columns>



                <asp:BoundField
                    DataField="AdvertisementID"
                    HeaderText="ID" />



                <asp:ImageField
                    DataImageUrlField="ImagePath"
                    HeaderText="Image"
                    ControlStyle-Width="100px"
                    ControlStyle-Height="60px" />



                <asp:BoundField
                    DataField="Title"
                    HeaderText="Title" />



                <asp:BoundField
                    DataField="DisplayOrder"
                    HeaderText="Order" />



                <asp:CheckBoxField
                    DataField="IsActive"
                    HeaderText="Active" />



                <asp:TemplateField HeaderText="Actions">

                    <ItemTemplate>


                        <asp:LinkButton
                            ID="btnEdit"
                            runat="server"
                            CssClass="btn btn-warning btn-sm"
                            Text="Edit"
                            CommandName="EditAdvertisement"
                            CommandArgument='<%# Eval("AdvertisementID") %>' />

                        &nbsp;



                        <asp:LinkButton
                            ID="btnToggle"
                            runat="server"
                            CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-secondary btn-sm" : "btn btn-success btn-sm" %>'
                            Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Deactivate" : "Activate" %>'
                            CommandName="ToggleAdvertisement"
                            CommandArgument='<%# Eval("AdvertisementID") %>'
                            OnClientClick='<%# Convert.ToBoolean(Eval("IsActive")) ? "return confirm(\"Are you sure you want to deactivate this advertisement?\");" : "return confirm(\"Do you want to activate this advertisement?\");" %>' />

                        &nbsp;



                        <asp:LinkButton
                            ID="btnDelete"
                            runat="server"
                            CssClass="btn btn-danger btn-sm"
                            Text="Delete"
                            CommandName="DeleteAdvertisement"
                            CommandArgument='<%# Eval("AdvertisementID") %>'
                            OnClientClick="return confirm('Are you sure you want to delete this advertisement?');" />

                    </ItemTemplate>

                </asp:TemplateField>

            </Columns>

        </asp:GridView>

    </div>

</asp:Content>