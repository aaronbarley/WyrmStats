<%@ Page Title="Login to WyrmStats" Language="C#" MasterPageFile="~/LoginMaster.master" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">
    <asp:Literal ID="lblError" runat="server"></asp:Literal>
    <br />
<table>
    <tr>
        <td>
            Username:
            <asp:TextBox ID="txtUser" runat="server" MaxLength="50"></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td>
            Password:
            <asp:TextBox ID="txtPass" runat="server" MaxLength="50" TextMode="Password"></asp:TextBox>
        </td>
    </tr>
</table>
<br />
    <asp:Button ID="btnLogin" runat="server" Text="Login" 
        onclick="btnLogin_Click" />

</asp:Content>

