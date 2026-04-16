<%@ Page Title="Create Assignment" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="CreateAssignment.aspx.cs" Inherits="LMS.Teacher.CreateAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="form-container" style="max-width:600px;">
    <h3>Create New Assignment</h3>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <div class="mb-3">
        <label class="form-label">Course</label>
        <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select" />
        <asp:RequiredFieldValidator ID="rfvCourse" runat="server" ControlToValidate="ddlCourse"
            InitialValue="" ErrorMessage="Please select a course." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Assignment Title</label>
        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="e.g. Build Personal Website" />
        <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle"
            ErrorMessage="Title is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Description / Instructions</label>
        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine"
            Rows="4" placeholder="Enter full assignment instructions..." />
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
            <asp:TextBox ID="txtDueTime" runat="server" CssClass="form-control" TextMode="Time" Text="23:59" />
        </div>
    </div>

    <div class="mb-3">
        <label class="form-label">Maximum Marks</label>
        <asp:TextBox ID="txtMaxMarks" runat="server" CssClass="form-control" Text="100" TextMode="Number" />
        <asp:RequiredFieldValidator ID="rfvMarks" runat="server" ControlToValidate="txtMaxMarks"
            ErrorMessage="Max marks is required." CssClass="field-validator" Display="Dynamic" />
    </div>

    <div class="mb-3">
        <label class="form-label">Allowed File Types</label>
        <div>
            <asp:CheckBox ID="chkPDF"  runat="server" Text=" PDF"  Checked="true" /> &nbsp;
            <asp:CheckBox ID="chkDOCX" runat="server" Text=" DOCX" Checked="true" /> &nbsp;
            <asp:CheckBox ID="chkZIP"  runat="server" Text=" ZIP"  Checked="true" /> &nbsp;
            <asp:CheckBox ID="chkPPT"  runat="server" Text=" PPTX" /> &nbsp;
            <asp:CheckBox ID="chkXLSX" runat="server" Text=" XLSX" />
        </div>
    </div>

    <div class="mb-3">
        <label class="form-label">Max File Size (MB)</label>
        <asp:DropDownList ID="ddlMaxSize" runat="server" CssClass="form-select">
            <asp:ListItem Value="5">5 MB</asp:ListItem>
            <asp:ListItem Value="10">10 MB</asp:ListItem>
            <asp:ListItem Value="20" Selected="True">20 MB</asp:ListItem>
            <asp:ListItem Value="50">50 MB</asp:ListItem>
        </asp:DropDownList>
    </div>

    <asp:Button ID="btnCreate" runat="server" Text="Create Assignment" CssClass="btn btn-primary w-100"
        OnClick="btnCreate_Click" />
    <a href="Assignments.aspx" class="btn btn-outline-secondary w-100 mt-2">Cancel</a>
</div>
</asp:Content>
