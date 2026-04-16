<%@ Page Title="Edit Assignment" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="EditAssignment.aspx.cs" Inherits="LMS.Teacher.EditAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="form-container" style="max-width:600px;">
    <h3>Edit Assignment</h3>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <div class="mb-3">
        <label class="form-label">Assignment Title</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
        <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle"
            ErrorMessage="Title is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Description / Instructions</label>
        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
    </div>

    <div class="row">
        <div class="col-md-6 mb-3">
            <label class="form-label">Due Date</label>
            <asp:TextBox ID="txtDueDate" runat="server" CssClass="form-control" TextMode="Date" />
            <asp:RequiredFieldValidator ID="rfvDueDate" runat="server" ControlToValidate="txtDueDate"
                ErrorMessage="Due date is required." CssClass="field-validator" Display="Dynamic" />
        </div>
        <div class="col-md-6 mb-3">
            <label class="form-label">Due Time</label>
            <asp:TextBox ID="txtDueTime" runat="server" CssClass="form-control" TextMode="Time" />
        </div>
    </div>

    <div class="mb-3">
        <label class="form-label">Maximum Marks</label>
        <asp:TextBox ID="txtMaxMarks" runat="server" CssClass="form-control" TextMode="Number" />
        <asp:RequiredFieldValidator ID="rfvMarks" runat="server" ControlToValidate="txtMaxMarks"
            ErrorMessage="Max marks is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn btn-warning w-100"
        OnClick="btnSave_Click" />
    <a href="Assignments.aspx" class="btn btn-outline-secondary w-100 mt-2">Cancel</a>
</div>
</asp:Content>
