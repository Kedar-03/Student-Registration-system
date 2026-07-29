<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UpdateProfile.aspx.cs" Inherits="Student_Registration_system.UpdateProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="update-profile-container">

        <div class="update-profile-header">
            <div>
                <h2>Update Profile</h2>
                <p>Update your personal information below.</p>
            </div>

            <asp:Button
                ID="btnBackDashboard"
                runat="server"
                Text="Back to Dashboard"
                CssClass="back-dashboard-btn"
                CausesValidation="false"
                OnClick="btnBackDashboard_Click" />
        </div>


        <asp:Label
            ID="lblUpdateMessage"
            runat="server"
            CssClass="update-message">
        </asp:Label>


        <div class="update-profile-card">

            <!-- PROFILE PHOTO -->

            <div class="update-photo-section">

                <asp:Image
                    ID="imgCurrentPhoto"
                    runat="server"
                    ClientIDMode="Static"
                    CssClass="update-profile-photo"
                    AlternateText="Profile Photo" />

                <h4>Profile Photo</h4>

                <asp:FileUpload
                    ID="fuNewPhoto"
                    runat="server"
                    ClientIDMode="Static"
                    CssClass="profile-file-input"
                    accept=".jpg,.jpeg,.png"
                    onchange="previewProfilePhoto(this);" />

                <span class="photo-note">
                    JPG, JPEG and PNG files only.
                </span>

            </div>


            <!-- PROFILE FORM -->

            <div class="update-profile-form">

                <div class="update-form-grid">


                    <!-- Student ID -->

                    <div class="update-form-group">

                        <label>Student ID</label>

                        <asp:TextBox
                            ID="txtStudentID"
                            runat="server"
                            CssClass="update-control readonly-control"
                            ReadOnly="true">
                        </asp:TextBox>

                    </div>


                    <!-- Email -->

                    <div class="update-form-group">

                        <label>Email Address</label>

                        <asp:TextBox
                            ID="txtEmail"
                            runat="server"
                            CssClass="update-control readonly-control"
                            ReadOnly="true">
                        </asp:TextBox>

                    </div>


                    <!-- Full Name -->

                    <div class="update-form-group">

                        <label>Full Name</label>

                        <asp:TextBox
                            ID="txtFullName"
                            runat="server"
                            CssClass="update-control"
                            placeholder="Enter full name">
                        </asp:TextBox>

                    </div>


                    <!-- Mobile -->

                    <div class="update-form-group">

                        <label>Mobile Number</label>

                        <asp:TextBox
                            ID="txtMobile"
                            runat="server"
                            CssClass="update-control"
                            MaxLength="15"
                            placeholder="Enter mobile number">
                        </asp:TextBox>

                    </div>


                    <!-- Country -->

                    <div class="update-form-group">

                        <label>Country</label>

                        <asp:DropDownList
                            ID="ddlCountry"
                            runat="server"
                            CssClass="update-control"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                        </asp:DropDownList>

                    </div>


                    <!-- State -->

                    <div class="update-form-group">

                        <label>State</label>

                        <asp:DropDownList
                            ID="ddlState"
                            runat="server"
                            CssClass="update-control"
                            AutoPostBack="true"
                            OnSelectedIndexChanged="ddlState_SelectedIndexChanged">
                        </asp:DropDownList>

                    </div>


                    <!-- District -->

                    <div class="update-form-group">

                        <label>District</label>

                        <asp:DropDownList
                            ID="ddlDistrict"
                            runat="server"
                            CssClass="update-control">
                        </asp:DropDownList>

                    </div>


                    <!-- Address -->

                    <div class="update-form-group full-update-width">

                        <label>Address</label>

                        <asp:TextBox
                            ID="txtAddress"
                            runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            CssClass="update-control"
                            placeholder="Enter complete address">
                        </asp:TextBox>

                    </div>

                </div>


                <div class="update-actions">

                    <asp:Button
                        ID="btnUpdateProfile"
                        runat="server"
                        Text="Save Changes"
                        CssClass="save-profile-btn"
                        OnClick="btnUpdateProfile_Click" />

                    <asp:Button
                        ID="btnCancelUpdate"
                        runat="server"
                        Text="Cancel"
                        CssClass="cancel-profile-btn"
                        CausesValidation="false"
                        OnClick="btnBackDashboard_Click" />

                </div>

            </div>

        </div>

    </div>


    <script type="text/javascript">

function previewProfilePhoto(input) {

    if (input.files && input.files[0]) {

        const file = input.files[0];

        const allowedTypes = [
            "image/jpeg",
            "image/png"
        ];

        if (!allowedTypes.includes(file.type)) {
            alert("Please select a JPG, JPEG or PNG image.");
            input.value = "";
            return;
        }

        const reader = new FileReader();

        reader.onload = function(e) {

            document.getElementById(
                "imgCurrentPhoto"
            ).src = e.target.result;

        };

        reader.readAsDataURL(file);
    }
}

</script>

</asp:Content>