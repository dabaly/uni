<%@ Page Title="Submissions" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Submissions.aspx.cs" Inherits="LMS.Teacher.Submissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">Submissions</h4>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <!-- GRADE PANEL (shown when grading a specific submission) -->
    <asp:Panel ID="pnlGrade" runat="server" Visible="false" CssClass="card mb-4">
        <div class="card-header bg-warning">Grade Submission</div>
        <div class="card-body">
            <asp:HiddenField ID="hdnSubmissionId" runat="server" />
            <p><strong>Student:</strong> <asp:Label ID="lblStudentName" runat="server" /></p>
            <p><strong>File:</strong>
                <asp:HyperLink ID="hlFile" runat="server" Target="_blank">Download File</asp:HyperLink>
            </p>
            <div class="mb-3">
                <label class="form-label">Marks Obtained (out of <asp:Label ID="lblMaxMarks" runat="server" />)</label>
                <asp:TextBox ID="txtMarks" runat="server" CssClass="form-control" TextMode="Number" />
                <asp:RequiredFieldValidator ID="rfvMarks" runat="server" ControlToValidate="txtMarks"
                    ErrorMessage="Marks are required." CssClass="field-validator" Display="Dynamic" />
            </div>
            <div class="mb-3">
                <label class="form-label">Feedback</label>
                <asp:TextBox ID="txtFeedback" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>
            <asp:Button ID="btnSubmitGrade" runat="server" Text="Submit Grade" CssClass="btn btn-success"
                OnClick="btnSubmitGrade_Click" />
            <asp:Button ID="btnCancelGrade" runat="server" Text="Cancel" CssClass="btn btn-secondary ms-2"
                OnClick="btnCancelGrade_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <!-- SUBMISSIONS TABLE -->
    <div class="table-responsive">
        <table class="table table-bordered table-hover">
            <thead>
                <tr>
                    <th>Student</th><th>Assignment</th><th>Course</th>
                    <th>Submitted</th><th>Late?</th><th>Status</th><th>Marks</th><th>Action</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptSubmissions" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("StudentName") %></td>
                            <td><%# Eval("AssignmentTitle") %></td>
                            <td><%# Eval("CourseCode") %></td>
                            <td><%# Convert.ToDateTime(Eval("SubmittedAt")).ToString("MMM dd, yyyy HH:mm") %></td>
                            <td><%# Convert.ToBoolean(Eval("IsLate")) ? "<span class='badge-late'>Late</span>" : "On Time" %></td>
                            <td>
                                <%# Eval("Status").ToString() == "Graded"
                                    ? "<span class='badge-graded'>Graded</span>"
                                    : "<span class='badge-pending'>Pending</span>" %>
                            </td>
                            <td><%# Eval("MarksObtained") != DBNull.Value ? Eval("MarksObtained") + "/" + Eval("MaxMarks") : "—" %></td>
                            <td>
                                <asp:LinkButton runat="server" CssClass="btn btn-sm btn-warning"
                                    CommandName="Grade" CommandArgument='<%# Eval("SubmissionId") %>'
                                    OnCommand="GradeSubmission_Command">Grade</asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="No submissions found." CssClass="alert alert-info d-block" />
</asp:Content>
