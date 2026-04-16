<%@ Page Title="Browse Courses" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="BrowseCourses.aspx.cs" Inherits="LMS.Student.BrowseCourses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">Browse Available Courses</h4>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <asp:Repeater ID="rptCourses" runat="server">
        <ItemTemplate>
            <div class="course-card">
                <div class="d-flex justify-content-between align-items-center">
                    <div>
                        <h5><%# Eval("CourseCode") %> — <%# Eval("CourseName") %></h5>
                        <p class="text-muted mb-1">👨‍🏫 <%# Eval("TeacherName") %></p>
                        <p class="mb-1"><%# Eval("Semester") %> <%# Eval("Year") %></p>
                        <p class="mb-0"><%# Eval("EnrolledCount") %> / <%# Eval("MaxEnrollment") %> enrolled</p>
                    </div>
                    <div>
                        <asp:LinkButton runat="server" CssClass="btn btn-primary"
                            CommandName="Enroll" CommandArgument='<%# Eval("CourseId") %>'
                            OnCommand="Enroll_Command">Enroll</asp:LinkButton>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="No available courses at the moment." CssClass="alert alert-info d-block" />
</asp:Content>
