<%@ Page Title="Register" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="LMS.Account.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" >

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="form-container" style="max-width:560px;">
    <h3>Create Account</h3>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <!-- ROLE -->
    <div class="mb-3">
        <label class="form-label fw-bold">I am a:</label><br />
        <asp:RadioButton ID="rbTeacher" runat="server" GroupName="Role" Text="Teacher" Checked="true"
            AutoPostBack="true" OnCheckedChanged="rbRole_CheckedChanged" />
        &nbsp;&nbsp;
        <asp:RadioButton ID="rbStudent" runat="server" GroupName="Role" Text="Student"
            AutoPostBack="true" OnCheckedChanged="rbRole_CheckedChanged" />
    </div>

    <!-- FULL NAME -->
    <div class="mb-3">
        <label class="form-label">Full Name</label>
        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Enter full name" />
        <asp:RequiredFieldValidator ID="rfvFullName" runat="server"
            ControlToValidate="txtFullName" ErrorMessage="Full name is required."
            CssClass="field-validator" Display="Dynamic" />
    </div>

    <!-- EMAIL -->
    <div class="mb-3">
        <label class="form-label">Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email" TextMode="Email" />
        <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
            ControlToValidate="txtEmail" ErrorMessage="Email is required."
            CssClass="field-validator" Display="Dynamic" />
        <asp:RegularExpressionValidator ID="revEmail" runat="server"
            ControlToValidate="txtEmail"
            ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
            ErrorMessage="Enter a valid email address."
            CssClass="field-validator" Display="Dynamic" />
    </div>

    <!-- PHONE -->
    <div class="mb-3">
        <label class="form-label">Phone (Optional)</label>
        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Enter phone number" />
    </div>

    <!-- STUDENT ID (students only) -->
    <asp:Panel ID="pnlStudentFields" runat="server" Visible="false">
        <div class="mb-3">
            <label class="form-label">Student ID</label>
            <asp:TextBox ID="txtStudentId" runat="server" CssClass="form-control" placeholder="e.g. 1062554" />
            <asp:RequiredFieldValidator ID="rfvStudentId" runat="server"
                ControlToValidate="txtStudentId" ErrorMessage="Student ID is required."
                CssClass="field-validator" Display="Dynamic" Enabled="false" />
        </div>
    </asp:Panel>

    <!-- DEPARTMENT (teachers only) -->
    <asp:Panel ID="pnlTeacherFields" runat="server" Visible="true">
        <div class="mb-3">
            <label class="form-label">Department</label>
            <asp:TextBox ID="txtDepartment" runat="server" CssClass="form-control" placeholder="e.g. Computer Science" />
            <asp:RequiredFieldValidator ID="rfvDepartment" runat="server"
                ControlToValidate="txtDepartment" ErrorMessage="Department is required."
                CssClass="field-validator" Display="Dynamic" Enabled="true" />
        </div>
    </asp:Panel>

    <!-- PASSWORD -->
    <div class="mb-3">
        <label class="form-label">Password</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"
            TextMode="Password" placeholder="Minimum 6 characters" />
        <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
            ControlToValidate="txtPassword" ErrorMessage="Password is required."
            CssClass="field-validator" Display="Dynamic" />
        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is too short" ValidationExpression="^.{6,}$"></asp:RegularExpressionValidator>
    </div>
    <!-- CONFIRM PASSWORD -->
    <div class="mb-3">
        <label class="form-label">Confirm Password</label> <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control"
            TextMode="Password" placeholder="Re-enter password" />
        <asp:RequiredFieldValidator ID="rfvConfirm" runat="server"
            ControlToValidate="txtConfirmPassword" ErrorMessage="Please confirm your password."
            CssClass="field-validator" Display="Dynamic" />
        <asp:CompareValidator ID="cvPassword" runat="server"
            ControlToValidate="txtConfirmPassword"
            ControlToCompare="txtPassword"
            ErrorMessage="Passwords do not match."
            CssClass="field-validator" Display="Dynamic" />
    </div>

    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btn-primary w-100"
        OnClick="btnRegister_Click" />

    <div class="text-center mt-3">
        <small>Already have an account? <a href="Login.aspx">Login here</a></small>
    </div>
</div>
</asp:Content>
