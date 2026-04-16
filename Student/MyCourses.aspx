<%@ Page Title="My Courses" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="MyCourses.aspx.cs" Inherits="LMS.Student.MyCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">My Courses</h4>

    <asp:Repeater ID="rptCourses" runat="server">
        <ItemTemplate>
            <div class="course-card">
                <h5><%# Eval("CourseCode") %> — <%# Eval("CourseName") %></h5>
                <p class="text-muted mb-1"><%# Eval("TeacherName") %></p>
                <p class="mb-1"><%# Eval("Semester") %> <%# Eval("Year") %></p>
                <p class="mb-0"><%# Eval("AssignmentCount") %> Assignments</p>
                <div class="mt-2">
                    <a href='Assignments.aspx?cid=<%# Eval("CourseId") %>' class="btn btn-sm btn-primary">View Assignments</a>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="You are not enrolled in any courses yet. Browse available courses to enroll."
        CssClass="alert alert-info d-block" />
</asp:Content>
