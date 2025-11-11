<%@ Page Title="Detailed Expense Views" Language="C#" MasterPageFile="~/ExpensesMaster.master" AutoEventWireup="true" CodeFile="ExpenseViews.aspx.cs" Inherits="ExpenseViews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
    <style type="text/css">
        th.Left
        {
            text-align: left;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<div>
    <div style="margin:0px;padding:0px;width:350px;float:left;">
        <asp:Literal ID="litExpenseCategories" runat="server" />
        <hr />
        <a href="ExpenseViews.aspx?category=All&ReportType=MonthTotal">Month Totals</a> | <a href="ExpenseViews.aspx?category=All&ReportType=ExpenseTotal">Expense Totals</a> | <a href="ExpenseViews.aspx?category=All&ReportType=QOLTotal">QOL Totals</a><br />
        <a href="ExpenseViews.aspx?category=All&ReportType=HistoricalPercent">Category % (Historical)</a> | <a href="ExpenseViews.aspx?category=All&ReportType=MonthlyPercent">Category % (Monthly)</a><br />
    </div>
    <div style="float:left;margin-right:5px;">
        <asp:Literal ID="litReport" runat="server" Text="<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr></table>"></asp:Literal>
    </div>
</div>
</asp:Content>

