<%@ Page Title="My Submissions" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="MySubmissions.aspx.cs" Inherits="LMS.Student.MySubmissions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">My Submissions</h4>

    <div class="table-responsive">
        <table class="table table-bordered table-hover">
            <thead>
                <tr>
                    <th>Assignment</th><th>Course</th><th>File</th>
                    <th>Submitted</th><th>Late?</th><th>Status</th><th>Marks</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptSubmissions" runat="server">
                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("Title") %></td>
                            <td><%# Eval("CourseCode") %></td>
                            <td><a href='<%# ResolveUrl("~/" + Eval("FilePath")) %>' target="_blank"><%# Eval("FileName") %></a></td>
                            <td><%# Convert.ToDateTime(Eval("SubmittedAt")).ToString("MMM dd, yyyy HH:mm") %></td>
                            <td><%# Convert.ToBoolean(Eval("IsLate")) ? "<span class='badge-late'>Late</span>" : "On Time" %></td>
                            <td><%# Eval("Status").ToString() == "Graded"
                                    ? "<span class='badge-graded'>Graded</span>"
                                    : "<span class='badge-pending'>Awaiting Grade</span>" %></td>
                            <td><%# Eval("MarksObtained") != DBNull.Value ? Eval("MarksObtained") + "/" + Eval("MaxMarks") : "—" %></td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="You have not submitted any assignments yet."
        CssClass="alert alert-info d-block" />
</asp:Content>
