<%@ Page Title="Home" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LMS.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="text-center mt-5">
        <h1 class="display-4 text-primary">Welcome to LMS</h1>
        <p class="lead text-muted">A platform for teachers and students to manage assignments efficiently.</p>
        <hr class="my-4" />
        <a href="Account/Login.aspx"    class="btn btn-primary btn-lg me-3">Login</a>
        <a href="Account/Register.aspx" class="btn btn-outline-primary btn-lg">Register</a>
    </div>
</asp:Content>
