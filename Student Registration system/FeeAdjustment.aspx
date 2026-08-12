<%@ Page
    Title="Fee Adjustment"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="FeeAdjustment.aspx.cs"
    Inherits="Student_Registration_system.FeeAdjustment"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">Scholarship, Discount & Late Fee</h2>

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3">
        </asp:Label>




        <div class="card p-4 mb-4">

            <h4 class="mb-3">
                Select Student Fee Demand
            </h4>

            <div class="row">

                <div class="col-md-8 mb-3">

                    <label>Fee Demand</label>

                    <asp:DropDownList
                        ID="ddlFeeDemand"
                        runat="server"
                        CssClass="form-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlFeeDemand_SelectedIndexChanged">
                    </asp:DropDownList>

                </div>

            </div>

        </div>



        <div class="card p-4 mb-4">

            <h4 class="mb-3">
                Student & Fee Details
            </h4>

            <div class="row">

                <div class="col-md-4 mb-3">

                    <label>Student ID</label>

                    <asp:TextBox
                        ID="txtStudentID"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Student Name</label>

                    <asp:TextBox
                        ID="txtStudentName"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Course / Semester</label>

                    <asp:TextBox
                        ID="txtCourseSemester"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Total Payable</label>

                    <asp:TextBox
                        ID="txtTotalPayable"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Amount Paid</label>

                    <asp:TextBox
                        ID="txtAmountPaid"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Current Outstanding</label>

                    <asp:TextBox
                        ID="txtCurrentOutstanding"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>

            </div>

        </div>




        <div class="card p-4 mb-4">

            <h4 class="mb-3">
                Apply Adjustments
            </h4>

            <div class="row">

                <div class="col-md-4 mb-3">

                    <label>Scholarship Amount</label>

                    <asp:TextBox
                        ID="txtScholarship"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        step="0.01"
                        Text="0">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Discount Amount</label>

                    <asp:TextBox
                        ID="txtDiscount"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        step="0.01"
                        Text="0">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Late Fee Amount</label>

                    <asp:TextBox
                        ID="txtLateFee"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        step="0.01"
                        Text="0">
                    </asp:TextBox>

                </div>


                <div class="col-md-12 mb-3">

                    <label>Adjustment Remarks</label>

                    <asp:TextBox
                        ID="txtRemarks"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="3"
                        placeholder="Enter reason for scholarship, discount or late fee">
                    </asp:TextBox>

                </div>

            </div>


            <asp:Button
                ID="btnApplyAdjustment"
                runat="server"
                Text="Apply Adjustment"
                CssClass="btn btn-success"
                OnClick="btnApplyAdjustment_Click" />

            <asp:Button
                ID="btnReset"
                runat="server"
                Text="Reset"
                CssClass="btn btn-secondary ms-2"
                CausesValidation="false"
                OnClick="btnReset_Click" />

        </div>



        <div class="card p-4">

            <h4 class="mb-3">
                Updated Fee Summary
            </h4>

            <div class="row">

                <div class="col-md-3 mb-3">

                    <label>Total Payable</label>

                    <asp:TextBox
                        ID="txtResultTotal"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-3 mb-3">

                    <label>Scholarship</label>

                    <asp:TextBox
                        ID="txtResultScholarship"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-3 mb-3">

                    <label>Discount</label>

                    <asp:TextBox
                        ID="txtResultDiscount"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-3 mb-3">

                    <label>Late Fee</label>

                    <asp:TextBox
                        ID="txtResultLateFee"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Net Payable</label>

                    <asp:TextBox
                        ID="txtResultNetPayable"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Amount Paid</label>

                    <asp:TextBox
                        ID="txtResultPaid"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Outstanding</label>

                    <asp:TextBox
                        ID="txtResultOutstanding"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>


                <div class="col-md-4 mb-3">

                    <label>Payment Status</label>

                    <asp:TextBox
                        ID="txtResultStatus"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>

            </div>

        </div>

    </div>

</asp:Content>