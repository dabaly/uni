<%@ Page Title="My Courses" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Courses.aspx.cs" Inherits="LMS.Teacher.Courses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" >

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h4 class="page-title mb-0">My Courses</h4>
        <a href="CreateCourse.aspx" class="btn btn-success">+ Create New Course</a>
    </div>

    <asp:Label ID="lblMessage" runat="server" Visible="false" CssClass="alert d-block mb-3" />

    <asp:Repeater ID="rptCourses" runat="server">
        <ItemTemplate>
            <div class="course-card">
                <div class="d-flex justify-content-between">
                    <div>
                        <h5><%# Eval("CourseCode") %> — <%# Eval("CourseName") %></h5>
                        <p class="text-muted mb-1"><%# Eval("Semester") %> <%# Eval("Year") %></p>
                        <p class="mb-1"><%# Eval("EnrolledCount") %> / <%# Eval("MaxEnrollment") %> Students</p>
                        <p class="mb-0"><%# Eval("AssignmentCount") %> Assignments</p>
                    </div>
                    <div class="d-flex flex-column gap-2" style="min-width:120px">
                        <a href='EditCourse.aspx?id=<%# Eval("CourseId") %>' class="btn btn-sm btn-warning">Edit</a>
                        <asp:LinkButton runat="server" CssClass="btn btn-sm btn-danger"
                            CommandName="Delete" CommandArgument='<%# Eval("CourseId") %>'
                            OnCommand="DeleteCourse_Command"
                            OnClientClick="return confirm('Delete this course?');">Delete</asp:LinkButton>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="You have no courses yet. Click '+ Create New Course' to get started."
        CssClass="alert alert-info d-block" />
</asp:Content>
