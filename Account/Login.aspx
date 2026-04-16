<%@ Page Title="Login" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LMS.Account.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" >

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="form-container">
    <h3>Login</h3>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <div class="mb-3">
        <label class="form-label">Email Address</label>
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email" TextMode="Email" />
        <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
            ControlToValidate="txtEmail" ErrorMessage="Email is required."
            CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Password</label>
        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control"
            TextMode="Password" placeholder="Enter password" />
        <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
            ControlToValidate="txtPassword" ErrorMessage="Password is required."
            CssClass="field-validator" Display="Dynamic" />
    </div>

    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary w-100"
        OnClick="btnLogin_Click" />

    <div class="text-center mt-3">
        <small>Don't have an account? <a href="Register.aspx">Register here</a></small>
    </div>
</div>
</asp:Content>