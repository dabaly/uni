<%@ Page Title="Teacher Dashboard" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="LMS.Teacher.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">Welcome, <asp:Label ID="lblName" runat="server" />!</h4>

    <!-- CARDS -->
    <div class="row mb-4">
        <div class="col-md-3">
            <div class="stat-card bg-blue">
                <h2><asp:Label ID="lblCourseCount" runat="server" Text="0" /></h2>
                <p>Courses</p>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-green">
                <h2><asp:Label ID="lblAssignmentCount" runat="server" Text="0" /></h2>
                <p>Assignments</p>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-yellow">
                <h2><asp:Label ID="lblPendingCount" runat="server" Text="0" /></h2>
                <p>Pending Submissions</p>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-red">
                <h2><asp:Label ID="lblStudentCount" runat="server" Text="0" /></h2>
                <p>Students</p>
            </div>
        </div>
    </div>

    <!-- QUICK ACTIONS -->
    <div class="mb-4">
        <a href="CreateCourse.aspx"     class="btn btn-success me-2">+ Create Course</a>
        <a href="CreateAssignment.aspx" class="btn btn-primary me-2">+ Create Assignment</a>
        <a href="Submissions.aspx"      class="btn btn-warning">View Submissions</a>
    </div>

    <!-- RECENT SUBMISSIONS -->
    <div class="card">
        <div class="card-header bg-primary text-white">Recent Submissions Needing Grading</div>
        <div class="card-body p-0">
            <asp:GridView ID="gvRecentSubmissions" runat="server"
                CssClass="table table-hover mb-0"
                AutoGenerateColumns="false"
                EmptyDataText="No pending submissions at the moment.">
                <Columns>
                    <asp:BoundField DataField="StudentName"     HeaderText="Student" />
                    <asp:BoundField DataField="AssignmentTitle" HeaderText="Assignment" />
                    <asp:BoundField DataField="CourseName"      HeaderText="Course" />
                    <asp:BoundField DataField="SubmittedAt"     HeaderText="Submitted"  DataFormatString="{0:MMM dd, yyyy}" />
                    <asp:HyperLinkField Text="Grade →"
                        DataNavigateUrlFields="SubmissionId"
                        DataNavigateUrlFormatString="Submissions.aspx?sid={0}"
                        HeaderText="Action" ControlStyle-CssClass="btn btn-sm btn-warning" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
