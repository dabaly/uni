<%@ Page Title="Assignments" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Assignments.aspx.cs" Inherits="LMS.Teacher.Assignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h4 class="page-title mb-0">My Assignments</h4>
        <a href="CreateAssignment.aspx" class="btn btn-primary">+ Create New Assignment</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <div class="table-responsive">
        <table class="table table-bordered table-hover">
            <thead>
                <tr>
                    <th>Title</th><th>Course</th><th>Due Date</th>
                    <th>Max Marks</th><th>Submissions</th><th>Actions</th>
                </tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptAssignments" runat="server">
                    <ItemTemplate>
                        <tr class='<%# GetRowClass(Convert.ToDateTime(Eval("DueDate"))) %>'>
                            <td><%# Eval("Title") %></td>
                            <td><%# Eval("CourseCode") %></td>
                            <td><%# Convert.ToDateTime(Eval("DueDate")).ToString("MMM dd, yyyy HH:mm") %></td>
                            <td><%# Eval("MaxMarks") %></td>
                            <td><%# Eval("SubCount") %></td>
                            <td>
                                <a href='EditAssignment.aspx?id=<%# Eval("AssignmentId") %>' class="btn btn-sm btn-warning">Edit</a>
                                <a href='Submissions.aspx?aid=<%# Eval("AssignmentId") %>' class="btn btn-sm btn-info text-white">Submissions</a>
                                <asp:LinkButton runat="server" CssClass="btn btn-sm btn-danger"
                                    CommandArgument='<%# Eval("AssignmentId") %>'
                                    OnCommand="DeleteAssignment_Command"
                                    OnClientClick="return confirm('Delete this assignment?');">Delete</asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="No assignments yet. Click '+ Create New Assignment' to begin."
        CssClass="alert alert-info d-block" />
</asp:Content>
