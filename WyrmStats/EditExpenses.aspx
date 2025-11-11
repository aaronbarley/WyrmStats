<%@ Page Title="Edit Expenses" Language="C#" MasterPageFile="~/ExpensesMaster.master" AutoEventWireup="true" CodeFile="EditExpenses.aspx.cs" Inherits="EditExpenses" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

    <asp:Label ID="lblError" runat="server" Text="" class="errorBox"></asp:Label>
    <br />
    <asp:Label ID="lblMessage" runat="server" Text=""></asp:Label>
    <div>
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblBeginDate" runat="server" Text="Beginning Date"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblEndDate" runat="server" Text="Ending Date"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:TextBox ID="txtBeginDate" runat="server" Width="74px"></asp:TextBox>
                </td>
                <td>
                    <asp:TextBox ID="txtEndDate" runat="server" Width="74px"></asp:TextBox>
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" onclick="btnRefresh_Click" />
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td>
                    <asp:ListBox ID="lstExpenses" runat="server" Width="262px" 
                        onselectedindexchanged="lstExpenses_SelectedIndexChanged" 
                        AutoPostBack="true" Height="175px">
                        </asp:ListBox>
                </td>
                <td>
                    <div id="divEditBoxes" runat="server" visible="false">
                        <asp:HiddenField ID="hidOldDate" runat="server" />
                        <asp:HiddenField ID="hidOldItem" runat="server" />
                        <asp:TextBox ID="txtDateEntry" runat="server" Width="74px"></asp:TextBox><br />
                        <asp:TextBox ID="txtItemEntry" runat="server"></asp:TextBox><br />
                        <asp:DropDownList ID="lstCategory" runat="server">
                        </asp:DropDownList><br />
                        <asp:TextBox ID="txtAmountEntry" runat="server" Width="73px"></asp:TextBox><br />
                    </div>
                </td>
            </tr>
        </table>
        <asp:Button ID="btnUpdate" runat="server" Text="Update Expense" 
            onclick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete Expense" 
            onclick="btnDelete_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Clear" 
            onclick="btnClear_Click" />
    </div>
</asp:Content>


