<%@ Page
    Title="Offline Fee Payment"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="OfflinePayment.aspx.cs"
    Inherits="Student_Registration_system.OfflinePayment"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">Offline Fee Payment</h2>

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3">
        </asp:Label>



        <div class="card p-4 mb-4">

            <h4 class="mb-4">Record Payment</h4>

            <div class="row">


                <div class="col-md-8 mb-3">

                    <label>Student Fee Demand</label>

                    <asp:DropDownList
                        ID="ddlFeeDemand"
                        runat="server"
                        CssClass="form-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlFeeDemand_SelectedIndexChanged">
                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Payment Mode</label>

                    <asp:DropDownList
                        ID="ddlPaymentMode"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="-- Select Payment Mode --"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Cash"
                            Value="Cash">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Cheque"
                            Value="Cheque">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Demand Draft"
                            Value="Demand Draft">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Bank Transfer"
                            Value="Bank Transfer">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="UPI"
                            Value="UPI">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>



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



                <div class="col-md-3 mb-3">

                    <label>Total Payable</label>

                    <asp:TextBox
                        ID="txtTotalPayable"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>




                <div class="col-md-3 mb-3">

                    <label>Amount Paid</label>

                    <asp:TextBox
                        ID="txtAmountPaid"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>



                <div class="col-md-3 mb-3">

                    <label>Outstanding</label>

                    <asp:TextBox
                        ID="txtOutstanding"
                        runat="server"
                        CssClass="form-control"
                        ReadOnly="true">
                    </asp:TextBox>

                </div>




                <div class="col-md-3 mb-3">

                    <label>Payment Amount</label>

                    <asp:TextBox
                        ID="txtPaymentAmount"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        step="0.01">
                    </asp:TextBox>

                </div>


                <div class="col-md-6 mb-3">

                    <label>
                        Receipt / Transaction Reference
                    </label>

                    <asp:TextBox
                        ID="txtTransactionReference"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter receipt or transaction number">
                    </asp:TextBox>

                </div>




                <div class="col-md-3 mb-3">

                    <label>Payment Date</label>

                    <asp:TextBox
                        ID="txtPaymentDate"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Date">
                    </asp:TextBox>

                </div>



                <div class="col-md-12 mb-3">

                    <label>Remarks</label>

                    <asp:TextBox
                        ID="txtRemarks"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="3"
                        placeholder="Enter remarks if required">
                    </asp:TextBox>

                </div>

            </div>


            <div class="mt-3">

                <asp:Button
                    ID="btnRecordPayment"
                    runat="server"
                    Text="Record Payment"
                    CssClass="btn btn-success me-2"
                    OnClick="btnRecordPayment_Click" />

                <asp:Button
                    ID="btnReset"
                    runat="server"
                    Text="Reset"
                    CssClass="btn btn-secondary"
                    CausesValidation="false"
                    OnClick="btnReset_Click" />

            </div>

        </div>




        <div class="card p-4">

            <h4 class="mb-3">
                Payment History
            </h4>

            <asp:GridView
                ID="gvPayments"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-bordered table-hover">

                <Columns>

                    <asp:BoundField
                        DataField="PaymentID"
                        HeaderText="Payment ID" />

                    <asp:BoundField
                        DataField="StudentID"
                        HeaderText="Student ID" />

                    <asp:BoundField
                        DataField="FullName"
                        HeaderText="Student Name" />

                    <asp:BoundField
                        DataField="PaymentAmount"
                        HeaderText="Amount"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="PaymentMode"
                        HeaderText="Payment Mode" />

                    <asp:BoundField
                        DataField="TransactionReference"
                        HeaderText="Reference" />

                    <asp:BoundField
                        DataField="PaymentDate"
                        HeaderText="Payment Date"
                        DataFormatString="{0:dd-MM-yyyy HH:mm}" />

                    <asp:BoundField
                        DataField="PaymentStatus"
                        HeaderText="Status" />

                    <asp:BoundField
                        DataField="Remarks"
                        HeaderText="Remarks" />

                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>