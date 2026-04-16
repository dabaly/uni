<%@ Page Title="My Grades" Language="C#" MasterPageFile="~/Master/Site.master"
    AutoEventWireup="true" CodeBehind="MyGrades.aspx.cs" Inherits="LMS.Student.MyGrades" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server" />

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h4 class="page-title">My Grades</h4>

    <div class="alert alert-primary mb-4">
        <strong>Overall Average:</strong> <asp:Label ID="lblAverage" runat="server" Text="N/A" />
    </div>

    <asp:Repeater ID="rptGrades" runat="server">
        <ItemTemplate>
            <div class="course-card" style="border-left-color:#198754;">
                <div class="d-flex justify-content-between">
                    <div>
                        <h5><%# Eval("Title") %> <small class="text-muted">— <%# Eval("CourseCode") %></small></h5>
                        <p class="mb-1">
                            <strong>Marks:</strong> <%# Eval("MarksObtained") %> / <%# Eval("MaxMarks") %>
                            (<%# Math.Round(Convert.ToDouble(Eval("MarksObtained")) / Convert.ToDouble(Eval("MaxMarks")) * 100, 1) %>%)
                        </p>
                        <p class="mb-1"><strong>Graded on:</strong> <%# Convert.ToDateTime(Eval("GradedAt")).ToString("MMM dd, yyyy") %></p>
                        <p class="mb-0"><strong>Feedback:</strong> <%# Eval("Feedback") %></p>
                    </div>
                    <div>
                        <span class="badge-graded" style="font-size:1rem;">
                            <%# GetLetterGrade(Convert.ToDouble(Eval("MarksObtained")) / Convert.ToDouble(Eval("MaxMarks")) * 100) %>
                        </span>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="No graded assignments yet." CssClass="alert alert-info d-block" />
</asp:Content>
