<%@ Page Title="Assignments" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Assignments.aspx.cs" Inherits="LMS.Student.Assignments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">My Assignments</h4>

    <div class="table-responsive">
        <table class="table table-bordered table-hover">
            <thead>
                <tr>
                    <th>Title</th><th>Course</th><th>Due Date</th>
                    <th>Max Marks</th><th>Status</th><th>Action</th>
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
                            <td>
                                <%# Eval("Status") != DBNull.Value
                                    ? "<span class='badge-graded'>" + Eval("Status") + "</span>"
                                    : "<span class='badge-pending'>Not Submitted</span>" %>
                            </td>
                            <td>
                                <a href='SubmitAssignment.aspx?aid=<%# Eval("AssignmentId") %>'
                                   class="btn btn-sm btn-primary">
                                    <%# Eval("Status") != DBNull.Value ? "View" : "Submit" %>
                                </a>
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </div>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="No assignments found. Enroll in courses to see assignments."
        CssClass="alert alert-info d-block" />
</asp:Content>