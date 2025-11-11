<%@ Page Title="Expense Summary" Language="C#" MasterPageFile="~/ExpensesMaster.master" AutoEventWireup="true" CodeFile="Expenses.aspx.cs" Inherits="Expenses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<table>
    <tr>
        <td>
            <p><b>Month Summary</b></p>
            <asp:Literal ID="lblExpenseReadout" runat="server" Text="<table><tr><th>Date</th><th>Item</th><th>Category</th><th>Amount</th></tr></table>"></asp:Literal>
        </td>
        <td style="vertical-align:top">
            <asp:Literal ID="lblBudgetBalance" runat="server" Text="<b>Remaining QOL Budget: </b>"></asp:Literal>
        </td>
    </tr>
</table>
</asp:Content>

