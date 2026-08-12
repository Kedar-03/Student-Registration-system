<%@ Page
    Title="Student Fee Demand"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="StudentFeeDemand.aspx.cs"
    Inherits="Student_Registration_system.StudentFeeDemand"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">
            Student Fee Demand
        </h2>

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3">
        </asp:Label>




        <div class="card p-4 mb-4">

            <h4 class="mb-3">
                Generate Student Fee Demand
            </h4>

            <div class="row">

                <div class="col-md-8 mb-3">

                    <label>
                        Select Fee Structure
                    </label>

                    <asp:DropDownList
                        ID="ddlFeeStructure"
                        runat="server"
                        CssClass="form-control">

                    </asp:DropDownList>

                </div>

                <div class="col-md-4 mb-3">

                    <label>
                        &nbsp;
                    </label>

                    <asp:Button
                        ID="btnLoadStudents"
                        runat="server"
                        Text="Load Eligible Students"
                        CssClass="btn btn-primary w-100"
                        OnClick="btnLoadStudents_Click" />

                </div>

            </div>

        </div>



        <div class="card p-4 mb-4">

            <h4 class="mb-3">
                Eligible Students
            </h4>

            <asp:GridView
                ID="gvStudents"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover">

                <Columns>

                    <asp:BoundField
                        DataField="StudentID"
                        HeaderText="Student ID" />

                    <asp:BoundField
                        DataField="FullName"
                        HeaderText="Student Name" />

                    <asp:BoundField
                        DataField="Course"
                        HeaderText="Course" />

                    <asp:BoundField
                        DataField="Semester"
                        HeaderText="Semester" />

                    <asp:BoundField
                        DataField="ApprovalStatus"
                        HeaderText="Approval Status" />

                    <asp:BoundField
                        DataField="AccountStatus"
                        HeaderText="Account Status" />

                </Columns>

            </asp:GridView>


            <asp:Button
                ID="btnGenerateDemand"
                runat="server"
                Text="Generate Fee Demand"
                CssClass="btn btn-success mt-3"
                OnClick="btnGenerateDemand_Click"
                Visible="false" />

        </div>




        <div class="card p-4">

            <h4 class="mb-3">
                Generated Fee Demands
            </h4>

            <asp:GridView
                ID="gvFeeDemands"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover">

                <Columns>

                    <asp:BoundField
                        DataField="FeeDemandID"
                        HeaderText="Demand ID" />

                    <asp:BoundField
                        DataField="StudentID"
                        HeaderText="Student ID" />

                    <asp:BoundField
                        DataField="FullName"
                        HeaderText="Student Name" />

                    <asp:BoundField
                        DataField="Course"
                        HeaderText="Course" />

                    <asp:BoundField
                        DataField="Semester"
                        HeaderText="Semester" />

                    <asp:BoundField
                        DataField="TotalPayableAmount"
                        HeaderText="Total Payable"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="ScholarshipAmount"
                        HeaderText="Scholarship"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="DiscountAmount"
                        HeaderText="Discount"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="LateFeeAmount"
                        HeaderText="Late Fee"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="NetPayableAmount"
                        HeaderText="Net Payable"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="AmountPaid"
                        HeaderText="Amount Paid"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="OutstandingAmount"
                        HeaderText="Outstanding"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="PaymentStatus"
                        HeaderText="Payment Status" />

                    <asp:BoundField
                        DataField="DueDate"
                        HeaderText="Due Date"
                        DataFormatString="{0:dd-MM-yyyy}" />

                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>