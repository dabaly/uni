<%@ Page Title="Student Dashboard" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="LMS.Student.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">Welcome, <asp:Label ID="lblName" runat="server" />!</h4>

    <!-- STAT CARDS -->
    <div class="row mb-4">
        <div class="col-md-3">
            <div class="stat-card bg-blue">
                <h2><asp:Label ID="lblEnrolled" runat="server" Text="0" /></h2>
                <p>Courses Enrolled</p>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-yellow">
                <h2><asp:Label ID="lblPending" runat="server" Text="0" /></h2>
                <p>Pending Assignments</p>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-green">
                <h2><asp:Label ID="lblSubmitted" runat="server" Text="0" /></h2>
                <p>Submitted</p>
            </div>
        </div>
        <div class="col-md-3">
            <div class="stat-card bg-red">
                <h2><asp:Label ID="lblAverage" runat="server" Text="N/A" /></h2>
                <p>Average Score</p>
            </div>
        </div>
    </div>

    <!-- QUICK ACTIONS -->
    <div class="mb-4">
        <a href="BrowseCourses.aspx"  class="btn btn-primary me-2">Browse Courses</a>
        <a href="Assignments.aspx"    class="btn btn-warning me-2">View Assignments</a>
        <a href="MySubmissions.aspx"  class="btn btn-outline-secondary">My Submissions</a>
    </div>

    <!-- URGENT ASSIGNMENTS -->
    <div class="card mb-4">
        <div class="card-header bg-danger text-white">Urgent — Due Soon or Overdue</div>
        <div class="card-body p-0">
            <asp:GridView ID="gvUrgent" runat="server"
                CssClass="table table-hover mb-0"
                AutoGenerateColumns="false"
                EmptyDataText="No urgent assignments. You're all caught up!">
                <Columns>
                    <asp:BoundField DataField="Title"      HeaderText="Assignment" />
                    <asp:BoundField DataField="CourseCode" HeaderText="Course" />
                    <asp:BoundField DataField="DueDate"    HeaderText="Due Date" DataFormatString="{0:MMM dd, yyyy HH:mm}" />
                    <asp:BoundField DataField="MaxMarks"   HeaderText="Max Marks" />
                    <asp:HyperLinkField Text="Submit →"
                        DataNavigateUrlFields="AssignmentId"
                        DataNavigateUrlFormatString="SubmitAssignment.aspx?aid={0}"
                        HeaderText="Action" ControlStyle-CssClass="btn btn-sm btn-danger" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- RECENT GRADES -->
    <div class="card">
        <div class="card-header bg-success text-white">Recent Grades</div>
        <div class="card-body p-0">
            <asp:GridView ID="gvGrades" runat="server"
                CssClass="table table-hover mb-0"
                AutoGenerateColumns="false"
                EmptyDataText="No grades yet.">
                <Columns>
                    <asp:BoundField DataField="Title"         HeaderText="Assignment" />
                    <asp:BoundField DataField="CourseCode"    HeaderText="Course" />
                    <asp:BoundField DataField="MarksObtained" HeaderText="Marks" />
                    <asp:BoundField DataField="MaxMarks"      HeaderText="Out Of" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
