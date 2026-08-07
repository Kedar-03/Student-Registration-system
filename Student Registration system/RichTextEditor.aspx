<%@ Page
    Title="Rich Text Editor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RichTextEditor.aspx.cs"
    Inherits="Student_Registration_system.RichTextEditor"
    ValidateRequest="false"
%>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

<script src="https://cdn.ckeditor.com/ckeditor5/41.4.2/classic/ckeditor.js"></script>

<div class="editor-container">

    <h2>Rich Text Editor</h2>


    <div class="form-group">

        <label class="editor-label">Document Title</label>

        <asp:TextBox
            ID="txtTitle"
            runat="server"
            CssClass="form-control">
        </asp:TextBox>

    </div>


<div class="form-group">

    <label class="editor-label">Document Content</label>

    <asp:TextBox
        ID="txtContent"
        runat="server"
        TextMode="MultiLine"
        CssClass="form-control">
    </asp:TextBox>

</div>

<br />

<div class="form-group">

    <label class="editor-label">Upload Image</label>

    <asp:FileUpload
        ID="fuImage"
        runat="server"
        CssClass="form-control" />

    <br />

    <asp:Button
        ID="btnUploadImage"
        runat="server"
        Text="Upload Image"
        CssClass="btn btn-warning"
        OnClick="btnUploadImage_Click" />

</div>

<br />


    <asp:Button
        ID="btnSave"
        runat="server"
        Text="Save"
        CssClass="btn btn-success"
        OnClick="btnSave_Click" />

    <asp:Button
        ID="btnUpdate"
        runat="server"
        Text="Update"
        CssClass="btn btn-primary"
        OnClick="btnUpdate_Click" />

    <asp:Button
        ID="btnReset"
        runat="server"
        Text="Reset"
        CssClass="btn btn-secondary"
        OnClick="btnReset_Click" />

    <asp:Button
        ID="btnPreview"
        runat="server"
        Text="Preview"
        CssClass="btn btn-info"
        OnClick="btnPreview_Click" />

    <asp:HiddenField
        ID="hfDocumentID"
        runat="server" />

    <br /><br />

    <asp:Label
        ID="lblMessage"
        runat="server"
        CssClass="text-success">
    </asp:Label>

    <hr />


    <div class="search-container">

        <asp:Label
            ID="lblSearch"
            runat="server"
            CssClass="editor-label"
            Text="Search">
        </asp:Label>

        <asp:TextBox
            ID="txtSearch"
            runat="server"
            CssClass="form-control search-box"
            placeholder="Search document title...">
        </asp:TextBox>

        <asp:Button
            ID="btnSearch"
            runat="server"
            Text="Search"
            CssClass="btn btn-primary"
            OnClick="btnSearch_Click" />

        <asp:Button
            ID="btnShowAll"
            runat="server"
            Text="Show All"
            CssClass="btn btn-secondary"
            OnClick="btnShowAll_Click" />

    </div>

    <br />


    <asp:Panel
        ID="pnlPreview"
        runat="server"
        Visible="false"
        CssClass="preview-panel">

        <div class="preview-header">

            <h3>Document Preview</h3>

            <asp:Button
                ID="btnClosePreview"
                runat="server"
                Text="Close"
                CssClass="btn btn-danger"
                OnClick="btnClosePreview_Click" />

        </div>

        <hr />

        <asp:Literal
            ID="litPreview"
            runat="server">
        </asp:Literal>

    </asp:Panel>

    <h3 class="mt-4">Saved Documents</h3>

    <asp:GridView
        ID="gvDocuments"
        runat="server"
        CssClass="table table-bordered table-hover document-grid"
        AutoGenerateColumns="False"
        DataKeyNames="DocumentID"
        OnRowCommand="gvDocuments_RowCommand"
        AllowPaging="true"
PageSize="5"
OnPageIndexChanging="gvDocuments_PageIndexChanging">

        <Columns>

            <asp:TemplateField HeaderText="Sr. No.">
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:BoundField
                DataField="DocumentTitle"
                HeaderText="Document Title" />

            <asp:BoundField
                DataField="CreatedDate"
                HeaderText="Created Date"
                DataFormatString="{0:dd-MM-yyyy HH:mm}" />

            <asp:BoundField
                DataField="ModifiedDate"
                HeaderText="Modified Date"
                DataFormatString="{0:dd-MM-yyyy HH:mm}" />


            <asp:TemplateField HeaderText="View">

                <ItemTemplate>

                    <asp:LinkButton
                        ID="btnView"
                        runat="server"
                        Text="View"
                        CssClass="btn btn-success btn-sm"
                        CommandName="ViewDocument"
                        CommandArgument='<%# Eval("DocumentID") %>' />

                </ItemTemplate>

            </asp:TemplateField>


            <asp:TemplateField HeaderText="Edit">

                <ItemTemplate>

                    <asp:LinkButton
                        ID="btnEdit"
                        runat="server"
                        Text="Edit"
                        CssClass="btn btn-primary btn-sm"
                        CommandName="EditDocument"
                        CommandArgument='<%# Eval("DocumentID") %>' />

                </ItemTemplate>

            </asp:TemplateField>


            <asp:TemplateField HeaderText="Delete">

                <ItemTemplate>

                    <asp:LinkButton
                        ID="btnDelete"
                        runat="server"
                        Text="Delete"
                        CssClass="btn btn-danger btn-sm"
                        CommandName="DeleteDocument"
                        CommandArgument='<%# Eval("DocumentID") %>'
                        OnClientClick="return confirm('Are you sure you want to delete this document?');" />

                </ItemTemplate>

            </asp:TemplateField>

        </Columns>

    </asp:GridView>

</div>

<script>

let editor;

ClassicEditor
.create(document.querySelector('#<%= txtContent.ClientID %>'))
        .then(newEditor => {

            editor = newEditor;

        })
        .catch(error => {

            console.error(error);

        });

    function ClearEditor() {
        if (editor) {
            editor.setData('');
        }
    }

</script>

</asp:Content>