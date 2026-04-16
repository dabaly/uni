<%@ Page Title="Submit Assignment" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="SubmitAssignment.aspx.cs" Inherits="LMS.Student.SubmitAssignment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="form-container" style="max-width:600px;">
    <h3>Submit Assignment</h3>

    <asp:Label ID="lblAssignmentInfo" runat="server" CssClass="alert alert-info d-block mb-3" />
    <asp:Label ID="lblMessage"        runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <!-- Already submitted -->
    <asp:Panel ID="pnlAlreadySubmitted" runat="server" Visible="false">
        <div class="alert alert-success">
            You have already submitted this assignment.
            <br /><strong>File:</strong> <asp:Label ID="lblSubmittedFile" runat="server" />
            <br /><strong>Submitted on:</strong> <asp:Label ID="lblSubmittedDate" runat="server" />
            <br /><strong>Status:</strong> <asp:Label ID="lblSubmissionStatus" runat="server" />
        </div>
        <asp:Panel ID="pnlGradeInfo" runat="server" Visible="false" CssClass="alert alert-primary">
            <strong>Marks:</strong> <asp:Label ID="lblMarks" runat="server" /><br />
            <strong>Feedback:</strong> <asp:Label ID="lblFeedback" runat="server" />
        </asp:Panel>
        <a href="Assignments.aspx" class="btn btn-outline-secondary mt-2">← Back to Assignments</a>
    </asp:Panel>

    <!-- Submit form -->
    <asp:Panel ID="pnlSubmitForm" runat="server">
        <div class="upload-area mb-3">
            <p>Select your file to upload</p>
            <asp:FileUpload ID="fuFile" runat="server" CssClass="form-control" />
        </div>
        <asp:RequiredFieldValidator ID="rfvFile" runat="server"
            ControlToValidate="fuFile" ErrorMessage="Please select a file to upload."
            CssClass="field-validator" Display="Dynamic" />

        <div class="mb-3">
            <label class="form-label">Comments (Optional)</label>
            <asp:TextBox ID="txtComments" runat="server" CssClass="form-control"
                TextMode="MultiLine" Rows="3" placeholder="Any notes for your teacher..." />
        </div>

        <asp:Label ID="lblDueWarning" runat="server" CssClass="alert alert-warning d-block mb-3" Visible="false" />

        <asp:Button ID="btnSubmit" runat="server" Text="Submit Assignment"
            CssClass="btn btn-primary w-100" OnClick="btnSubmit_Click" />
        <a href="Assignments.aspx" class="btn btn-outline-secondary w-100 mt-2">Cancel</a>
    </asp:Panel>
</div>
</asp:Content>
