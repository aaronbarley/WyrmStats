<%@ Page Title="Update Budget" Language="C#" MasterPageFile="~/ExpensesMaster.master" AutoEventWireup="true" CodeFile="UpdateBudget.aspx.cs" Inherits="UpdateBudget" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
<asp:Label ID="lblError" runat="server" Text="" class="errorBox"></asp:Label>
<table>
    <tr>
        <td style="text-align:right;">
            Your Current Remaining QOL: 
            <br />
        </td>
        <td>
            <asp:TextBox ID="txtBudget" runat="server" MaxLength="25" />
            <br />
        </td>
    </tr>
    <tr>
        <td style="text-align:right;">
            Monthly Budget: 
        </td>
        <td>
            <asp:TextBox ID="txtMonthly" runat="server" MaxLength="25" />
        </td>
    </tr>
</table>
<asp:Button ID="btnUpdate" runat="server" Text="Update" onclick="btnUpdate_Click" /> 
<asp:Button ID="btnClear" runat="server" Text="Clear" onclick="btnClear_Click" />
</asp:Content>

