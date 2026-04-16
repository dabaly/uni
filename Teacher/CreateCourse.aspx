<%@ Page Title="Create Course" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="CreateCourse.aspx.cs" Inherits="LMS.Teacher.CreateCourse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="form-container" style="max-width:560px;">
    <h3>📚 Create New Course</h3>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <div class="mb-3">
        <label class="form-label">Course Name</label>
        <asp:TextBox ID="txtCourseName" runat="server" CssClass="form-control" placeholder="e.g. Web Development" />
        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtCourseName"
            ErrorMessage="Course name is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Course Code</label>
        <asp:TextBox ID="txtCourseCode" runat="server" CssClass="form-control" placeholder="e.g. CMT307" />
        <asp:RequiredFieldValidator ID="rfvCode" runat="server" ControlToValidate="txtCourseCode"
            ErrorMessage="Course code is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Semester</label>
        <asp:DropDownList ID="ddlSemester" runat="server" CssClass="form-select">
            <asp:ListItem Value="Jan-Apr">Jan-Apr</asp:ListItem>
            <asp:ListItem Value="May-Aug">May-Aug</asp:ListItem>
            <asp:ListItem Value="Sep-Dec">Sep-Dec</asp:ListItem>
        </asp:DropDownList>
    </div>

    <div class="mb-3">
        <label class="form-label">Year</label>
        <asp:TextBox ID="txtYear" runat="server" CssClass="form-control" placeholder="e.g. 2025" TextMode="Number" />
        <asp:RequiredFieldValidator ID="rfvYear" runat="server" ControlToValidate="txtYear"
            ErrorMessage="Year is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Max Enrollment</label>
        <asp:TextBox ID="txtMaxEnrollment" runat="server" CssClass="form-control" Text="30" TextMode="Number" />
        <asp:RequiredFieldValidator ID="rfvMax" runat="server" ControlToValidate="txtMaxEnrollment"
            ErrorMessage="Max enrollment is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <asp:Button ID="btnCreate" runat="server" Text="Create Course" CssClass="btn btn-success w-100"
        OnClick="btnCreate_Click" />
    <a href="Courses.aspx" class="btn btn-outline-secondary w-100 mt-2">Cancel</a>
</div>
</asp:Content>