<%@ Page Title="Quill Rich Text Editor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RichTextEditorQuill.aspx.cs"
    Inherits="Student_Registration_system.RichTextEditorQuill"
    ValidateRequest="false" %>

<asp:Content ID="ContentHead"
    ContentPlaceHolderID="HeadContent"
    runat="server">

<link href="/Content/Quill/quill.snow.css"
      rel="stylesheet" />

<script src="/Scripts/Quill/quill.js"></script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

<link href="~/Content/Quill/quill.snow.css" rel="stylesheet" />
<script src="~/Scripts/Quill/quill.js"></script>

<div class="container mt-4">

    <div class="card shadow">

        <div class="card-header bg-primary text-white">
            <h3>Quill Rich Text Editor</h3>
        </div>

        <div class="card-body">

            <div class="mb-3">

                <label>Document Title</label>

                <asp:TextBox
                    ID="txtTitle"
                    runat="server"
                    CssClass="form-control">
                </asp:TextBox>

            </div>

            <div class="mb-3">

                <label>Document Content</label>

                <div id="editor"
                     style="height:400px;">
                </div>

                <asp:HiddenField
                    ID="hfContent"
                    runat="server" />

            </div>

            <asp:Button
                ID="btnSave"
                runat="server"
                Text="Save Document"
                CssClass="btn btn-success"
                OnClick="btnSave_Click" />

        </div>

    </div>

</div>

<script>
    var quill = new Quill('#editor', {
        theme: 'snow',
        placeholder: 'Start typing...',
        modules: {
            toolbar: [
                [{ header: [1, 2, 3, false] }],
                ['bold', 'italic', 'underline', 'strike'],
                [{ color: [] }, { background: [] }],
                [{ list: 'ordered' }, { list: 'bullet' }],
                [{ align: [] }],
                ['link', 'image'],
                ['clean']
            ]
        }
    });

    document.forms[0].addEventListener('submit', function () {
        document.getElementById('<%= hfContent.ClientID %>').value =
        quill.root.innerHTML;
});
</script>
</asp:Content>