<%@ Page Title="Student Registration"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Registration.aspx.cs"
    Inherits="Student_Registration_system.Registration" %>



<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <!-- intl-tel-input CSS -->
    <link rel="stylesheet"
          href="https://cdn.jsdelivr.net/npm/intl-tel-input@25.12.2/build/css/intlTelInput.css" />


    <div class="registration-container">

        <div class="registration-header">
            <h2>Student Registration</h2>
            <p>Enter the student's information below to complete registration.</p>
        </div>


        <div class="registration-form">

            <!-- ========================= -->
            <!-- Full Name -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Full Name</label>

                <asp:TextBox
                    ID="txtFullName"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Enter full name">
                </asp:TextBox>

            </div>


<!-- ========================= -->
<!-- Email + OTP Verification -->
<!-- ========================= -->

<div class="form-group">

    <label>Email Address</label>

    <div class="email-row">

        <asp:TextBox
            ID="txtEmail"
            runat="server"
            TextMode="Email"
            CssClass="form-control"
            placeholder="Enter email address">
        </asp:TextBox>

        <asp:Button
            ID="btnSendOTP"
            runat="server"
            Text="Send OTP"
            CssClass="otp-btn"
            CausesValidation="false"
            OnClientClick="if (window.mobileInputInstance) { document.getElementById('hfMobileNumber').value = window.mobileInputInstance.getNumber(); }"
            OnClick="btnSendOTP_Click" />

    </div>

    <asp:RequiredFieldValidator
    ID="rfvEmail"
    runat="server"
    ControlToValidate="txtEmail"
    ErrorMessage="Email Address is required."
    ForeColor="Red"
    Display="Dynamic"
    ValidationGroup="Registration">
</asp:RequiredFieldValidator>

<asp:RegularExpressionValidator
    ID="revEmail"
    runat="server"
    ControlToValidate="txtEmail"
    ErrorMessage="Please enter a valid Email Address."
    ForeColor="Red"
    Display="Dynamic"
    ValidationGroup="Registration"
    ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$">
</asp:RegularExpressionValidator>

    <!-- OTP area -->

    <asp:Panel
        ID="pnlOTP"
        runat="server"
        Visible="false"
        CssClass="otp-panel">

        <label class="otp-label">
            Verification Code
        </label>

        <div class="otp-row">

            <asp:TextBox
                ID="txtOTP"
                runat="server"
                CssClass="form-control otp-input"
                MaxLength="6"
                placeholder="Enter 6-digit OTP">
            </asp:TextBox>

            <asp:Button
                ID="btnVerifyOTP"
                runat="server"
                Text="Verify OTP"
                CssClass="verify-btn"
                CausesValidation="false"
                OnClick="btnVerifyOTP_Click" />

        </div>


        <div class="otp-options">

            <asp:Label
                ID="lblOTPStatus"
                runat="server">
            </asp:Label>

            <asp:LinkButton
                ID="btnResendOTP"
                runat="server"
                Text="Resend OTP"
                CssClass="resend-link"
                CausesValidation="false"
                OnClick="btnResendOTP_Click">
            </asp:LinkButton>

        </div>

    </asp:Panel>

</div>

            <!-- ========================= -->
            <!-- Mobile Number -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Mobile Number</label>

                <asp:TextBox
                    ID="txtMobile"
                    runat="server"
                    ClientIDMode="Static"
                    CssClass="form-control"
                    placeholder="Enter mobile number">
                </asp:TextBox>

                <!-- Stores complete number such as +919876543210 -->
                <asp:HiddenField
                    ID="hfMobileNumber"
                    runat="server"
                    ClientIDMode="Static" />

                <span
                    id="mobileError"
                    class="mobile-error">
                </span>

            </div>


            <!-- ========================= -->
            <!-- Date of Birth -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Date of Birth</label>

                <asp:TextBox
                    ID="txtDOB"
                    runat="server"
                    TextMode="Date"
                    CssClass="form-control">
                </asp:TextBox>

            </div>


            <!-- ========================= -->
            <!-- Gender -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Gender</label>

                <asp:DropDownList
                    ID="ddlGender"
                    runat="server"
                    CssClass="form-control">

                    <asp:ListItem Text="Select Gender" Value="" />
                    <asp:ListItem Text="Male" Value="Male" />
                    <asp:ListItem Text="Female" Value="Female" />
                    <asp:ListItem Text="Other" Value="Other" />

                </asp:DropDownList>

            </div>


            <!-- ========================= -->
            <!-- Country -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Country</label>

                <asp:DropDownList
                    ID="ddlCountry"
                    runat="server"
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">

                </asp:DropDownList>

            </div>


            <!-- ========================= -->
            <!-- State -->
            <!-- ========================= -->

            <div class="form-group">

                <label>State</label>

                <asp:DropDownList
                    ID="ddlState"
                    runat="server"
                    CssClass="form-control"
                    AutoPostBack="true"
                    OnSelectedIndexChanged="ddlState_SelectedIndexChanged">

                </asp:DropDownList>

            </div>


            <!-- ========================= -->
            <!-- District -->
            <!-- ========================= -->

            <div class="form-group">

                <label>District</label>

                <asp:DropDownList
                    ID="ddlDistrict"
                    runat="server"
                    CssClass="form-control">

                </asp:DropDownList>

            </div>


            <!-- ========================= -->
            <!-- Course -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Course</label>

                <asp:DropDownList
                    ID="ddlCourse"
                    runat="server"
                    CssClass="form-control">

                    <asp:ListItem Text="Select Course" Value="" />
                    <asp:ListItem Text="B.Tech" Value="B.Tech" />
                    <asp:ListItem Text="BCA" Value="BCA" />
                    <asp:ListItem Text="B.Sc" Value="B.Sc" />
                    <asp:ListItem Text="MCA" Value="MCA" />
                    <asp:ListItem Text="M.Tech" Value="M.Tech" />

                </asp:DropDownList>

            </div>


            <!-- ========================= -->
            <!-- Semester -->
            <!-- ========================= -->

            <div class="form-group">

                <label>Semester</label>

                <asp:DropDownList
                    ID="ddlSemester"
                    runat="server"
                    CssClass="form-control">

                    <asp:ListItem Text="Select Semester" Value="" />
                    <asp:ListItem Text="Semester 1" Value="1" />
                    <asp:ListItem Text="Semester 2" Value="2" />
                    <asp:ListItem Text="Semester 3" Value="3" />
                    <asp:ListItem Text="Semester 4" Value="4" />
                    <asp:ListItem Text="Semester 5" Value="5" />
                    <asp:ListItem Text="Semester 6" Value="6" />
                    <asp:ListItem Text="Semester 7" Value="7" />
                    <asp:ListItem Text="Semester 8" Value="8" />

                </asp:DropDownList>

            </div>


            <!-- ========================= -->
            <!-- Address -->
            <!-- ========================= -->

            <div class="form-group full-width">

                <label>Address</label>

                <asp:TextBox
                    ID="txtAddress"
                    runat="server"
                    TextMode="MultiLine"
                    Rows="4"
                    CssClass="form-control"
                    placeholder="Enter complete address">
                </asp:TextBox>

            </div>


            <!-- ========================= -->
            <!-- Profile Photo -->
            <!-- ========================= -->

            <div class="form-group full-width">

                <label>Profile Photo</label>

                <asp:FileUpload
                    ID="fuProfilePhoto"
                    runat="server"
                    CssClass="form-control" />

                <span class="field-note">
                    JPG, JPEG and PNG files only.
                </span>

            </div>

        </div>


        <!-- ========================= -->
        <!-- Buttons -->
        <!-- ========================= -->

        <div class="form-actions">

            <asp:Button
    ID="btnRegister"
    runat="server"
    Text="Register Student"
    CssClass="register-btn"
    OnClientClick="return validateMobile();"
    OnClick="btnRegister_Click" />


            <asp:Button
    ID="btnClear"
    runat="server"
    Text="Clear"
    CssClass="clear-btn"
    CausesValidation="false"
    OnClick="btnClear_Click" />

        </div>


        <!-- Message -->

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="message">
        </asp:Label>


    </div>


    <!-- ================================================= -->
    <!-- intl-tel-input JavaScript -->
    <!-- ================================================= -->

    <script src="https://cdn.jsdelivr.net/npm/intl-tel-input@25.12.2/build/js/intlTelInput.min.js"></script>


    <script>

        document.addEventListener("DOMContentLoaded", function () {

            const input = document.querySelector("#txtMobile");
            const hiddenMobile = document.querySelector("#hfMobileNumber");
            const error = document.querySelector("#mobileError");


            // Make sure mobile input exists
            if (!input) {
                return;
            }


            // Initialize intl-tel-input
            const iti = window.intlTelInput(input, {

                // Default country
                initialCountry: "in",

                // Display dial code separately
                separateDialCode: true,

                // Prevent invalid characters
                strictMode: true,

                // Load validation utilities
                loadUtils: () =>
                    import("https://cdn.jsdelivr.net/npm/intl-tel-input@25.12.2/build/js/utils.js")

            });


            // =============================================
            // Validate Mobile Number
            // =============================================

            function validateMobile() {

                const value = input.value.trim();


                // Empty mobile number
                if (value === "") {

                    error.textContent = "Mobile number is required.";

                    error.className =
                        "mobile-error error-text";

                    hiddenMobile.value = "";

                    return false;
                }


                // Valid mobile number
                if (iti.isValidNumber()) {

                    error.textContent =
                        "Valid mobile number";

                    error.className =
                        "mobile-error success-text";


                    // Store full international number
                    // Example: +919876543210

                    hiddenMobile.value =
                        iti.getNumber();


                    return true;
                }


                // Invalid mobile number
                error.textContent =
                    "Enter a valid mobile number.";

                error.className =
                    "mobile-error error-text";

                hiddenMobile.value = "";

                return false;
            }


            // =============================================
            // Validate when user leaves mobile field
            // =============================================

            input.addEventListener(
                "blur",
                validateMobile
            );


            // =============================================
            // Clear message when number changes
            // =============================================

            input.addEventListener(
                "input",
                function () {

                    error.textContent = "";

                    hiddenMobile.value = "";

                }
            );


            // =============================================
            // Country flag changed
            // =============================================

            input.addEventListener(
                "countrychange",
                function () {

                    error.textContent = "";

                    hiddenMobile.value = "";

                }
            );


            // Make function available to ASP.NET button

            window.validateMobile =
                validateMobile;


            window.mobileInputInstance =
                iti;

        });

    </script>

    <div class="modal fade"
     id="advertisementModal"
     tabindex="-1"
     role="dialog">

    <div class="modal-dialog modal-lg">

        <div class="modal-content">

            <div class="modal-header">

                <button type="button"
                        class="close"
                        data-dismiss="modal">
                    &times;
                </button>

                <h4 class="modal-title">
                    <asp:Label
                        ID="lblAdvertisementTitle"
                        runat="server" />
                </h4>

            </div>

            <div class="modal-body text-center">

                <asp:Image
                    ID="imgAdvertisement"
                    runat="server"
                    CssClass="img-responsive center-block"
                    Width="100%" />

                <br />

                <asp:Label
                    ID="lblAdvertisementDescription"
                    runat="server" />

            </div>

            <div class="modal-footer">

                <button type="button"
                        class="btn btn-default"
                        data-dismiss="modal">
                    Close
                </button>

            </div>

        </div>

    </div>

</div>
</asp:Content>