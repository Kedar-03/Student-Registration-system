<%@ Page
    Title="Fee Structure"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="FeeStructure.aspx.cs"
    Inherits="Student_Registration_system.FeeStructure"
%>

<asp:Content
    ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container mt-4">

        <h2 class="mb-4">Registration Fee Structure</h2>

        <asp:HiddenField
            ID="hfFeeStructureID"
            runat="server" />

        <asp:Label
            ID="lblMessage"
            runat="server"
            CssClass="d-block mb-3">
        </asp:Label>



        <div class="card p-4 mb-4">

            <h4 class="mb-3">Configure Fee Structure</h4>

            <div class="row">


                <div class="col-md-4 mb-3">

                    <label>Academic Year</label>

                    <asp:TextBox
                        ID="txtAcademicYear"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Example: 2026-27">
                    </asp:TextBox>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Institute</label>

                    <asp:TextBox
                        ID="txtInstitute"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Enter institute">
                    </asp:TextBox>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Course / Program</label>

                    <asp:DropDownList
                        ID="ddlCourse"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="-- Select Course --"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="B.Tech"
                            Value="B.Tech">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="B.Sc"
                            Value="B.Sc">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="BCA"
                            Value="BCA">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Year / Semester</label>

                    <asp:DropDownList
                        ID="ddlSemester"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="-- Select Semester --"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem Value="1">Semester 1</asp:ListItem>
                        <asp:ListItem Value="2">Semester 2</asp:ListItem>
                        <asp:ListItem Value="3">Semester 3</asp:ListItem>
                        <asp:ListItem Value="4">Semester 4</asp:ListItem>
                        <asp:ListItem Value="5">Semester 5</asp:ListItem>
                        <asp:ListItem Value="6">Semester 6</asp:ListItem>
                        <asp:ListItem Value="7">Semester 7</asp:ListItem>
                        <asp:ListItem Value="8">Semester 8</asp:ListItem>

                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Student Category</label>

                    <asp:DropDownList
                        ID="ddlStudentCategory"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="-- Select Category --"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Open"
                            Value="Open">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="OBC"
                            Value="OBC">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="SC"
                            Value="SC">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="ST"
                            Value="ST">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="EWS"
                            Value="EWS">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Fee Type</label>

                    <asp:DropDownList
                        ID="ddlFeeType"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="-- Select Fee Type --"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Registration Fee"
                            Value="Registration Fee">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Tuition Fee"
                            Value="Tuition Fee">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Examination Fee"
                            Value="Examination Fee">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Library Fee"
                            Value="Library Fee">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Other Fee"
                            Value="Other Fee">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Fee Amount</label>

                    <asp:TextBox
                        ID="txtFeeAmount"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number">
                    </asp:TextBox>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Due Date</label>

                    <asp:TextBox
                        ID="txtDueDate"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Date">
                    </asp:TextBox>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Installment</label>

                    <asp:DropDownList
                        ID="ddlInstallment"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="No Installment"
                            Value="0">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="2 Installments"
                            Value="2">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="3 Installments"
                            Value="3">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="4 Installments"
                            Value="4">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Late Fee Type</label>

                    <asp:DropDownList
                        ID="ddlLateFeeType"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="No Late Fee"
                            Value="">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Fixed Amount"
                            Value="Fixed">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Late Fee Amount</label>

                    <asp:TextBox
                        ID="txtLateFeeAmount"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Number"
                        Text="0">
                    </asp:TextBox>

                </div>



                <div class="col-md-4 mb-3">

                    <label>Status</label>

                    <asp:DropDownList
                        ID="ddlStatus"
                        runat="server"
                        CssClass="form-control">

                        <asp:ListItem
                            Text="Active"
                            Value="1">
                        </asp:ListItem>

                        <asp:ListItem
                            Text="Inactive"
                            Value="0">
                        </asp:ListItem>

                    </asp:DropDownList>

                </div>

            </div>



            <div class="mt-3">

                <asp:Button
                    ID="btnSave"
                    runat="server"
                    Text="Save Fee Structure"
                    CssClass="btn btn-success me-2"
                    OnClick="btnSave_Click" />

                <asp:Button
                    ID="btnUpdate"
                    runat="server"
                    Text="Update"
                    CssClass="btn btn-primary me-2"
                    OnClick="btnUpdate_Click"
                    Visible="false" />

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
                Configured Fee Structures
            </h4>

            <asp:GridView
                ID="gvFeeStructures"
                runat="server"
                AutoGenerateColumns="False"
                DataKeyNames="FeeStructureID"
                CssClass="table table-bordered table-hover"
                OnRowCommand="gvFeeStructures_RowCommand">

                <Columns>

                    <asp:BoundField
                        DataField="FeeStructureID"
                        HeaderText="ID" />

                    <asp:BoundField
                        DataField="AcademicYear"
                        HeaderText="Academic Year" />

                    <asp:BoundField
                        DataField="Institute"
                        HeaderText="Institute" />

                    <asp:BoundField
                        DataField="Course"
                        HeaderText="Course" />

                    <asp:BoundField
                        DataField="Semester"
                        HeaderText="Semester" />

                    <asp:BoundField
                        DataField="StudentCategory"
                        HeaderText="Category" />

                    <asp:BoundField
                        DataField="FeeType"
                        HeaderText="Fee Type" />

                    <asp:BoundField
                        DataField="FeeAmount"
                        HeaderText="Fee Amount"
                        DataFormatString="{0:N2}" />

                    <asp:BoundField
                        DataField="DueDate"
                        HeaderText="Due Date"
                        DataFormatString="{0:dd-MM-yyyy}" />

                    <asp:BoundField
                        DataField="LateFeeAmount"
                        HeaderText="Late Fee"
                        DataFormatString="{0:N2}" />

                    <asp:TemplateField HeaderText="Status">

                        <ItemTemplate>

                            <asp:Label
                                ID="lblStatus"
                                runat="server"
                                Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Inactive" %>'>
                            </asp:Label>

                        </ItemTemplate>

                    </asp:TemplateField>



                    <asp:TemplateField HeaderText="Edit">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnEdit"
                                runat="server"
                                Text="Edit"
                                CssClass="btn btn-primary btn-sm"
                                CommandName="EditFee"
                                CommandArgument='<%# Eval("FeeStructureID") %>'>
                            </asp:LinkButton>

                        </ItemTemplate>

                    </asp:TemplateField>



                    <asp:TemplateField HeaderText="Delete">

                        <ItemTemplate>

                            <asp:LinkButton
                                ID="btnDelete"
                                runat="server"
                                Text="Delete"
                                CssClass="btn btn-danger btn-sm"
                                CommandName="DeleteFee"
                                CommandArgument='<%# Eval("FeeStructureID") %>'
                                OnClientClick="return confirm('Are you sure you want to delete this fee structure?');">
                            </asp:LinkButton>

                        </ItemTemplate>

                    </asp:TemplateField>

                </Columns>

            </asp:GridView>

        </div>

    </div>

</asp:Content>