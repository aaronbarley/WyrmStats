<%@ Page Title="Add Expenses" Language="C#" MasterPageFile="~/ExpensesMaster.master" AutoEventWireup="true" CodeFile="AddExpense.aspx.cs" Inherits="AddExpense" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <asp:Literal ID="lblError" runat="server"></asp:Literal>
    <table>
        <tr>
            <td>
                Date: 
                <asp:TextBox ID="txtDate" runat="server"></asp:TextBox>
            </td>
            <td>
                Item:
                <asp:TextBox ID="txtItem" runat="server"></asp:TextBox>
            </td>
            <td>
                Category:
                <asp:DropDownList ID="drpCategory" runat="server">
                </asp:DropDownList>
            </td>
            <td>
                Amount:
                <asp:TextBox ID="txtAmount" runat="server"></asp:TextBox>
            </td>
        </tr>
    </table>
    <br />
    <asp:Button ID="btnEnter" runat="server" Text="Add Expense" 
        onclick="btnEnter_Click" />
    <asp:Button ID="btnClear" runat="server" Text="Clear" 
        onclick="btnClear_Click" />

</asp:Content>

