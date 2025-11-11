<%@ Page Title="Category Updates" Language="C#" MasterPageFile="~/ExpensesMaster.master" AutoEventWireup="true" CodeFile="CategoryUpdates.aspx.cs" Inherits="CategoryUpdates" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" Runat="Server">

    <asp:Literal ID="lblError" runat="server"></asp:Literal>

    <div>
        <asp:DropDownList ID="drpCategories" runat="server" OnSelectedIndexChanged="drpCategories_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
    </div>

    <div style="padding-top:10px;">

        <div style="float:left;">
            <asp:TextBox ID="txtCategoryName" runat="server" MaxLength="25"></asp:TextBox>
        </div>

        <div style="float:left;">
            <asp:CheckBox ID="chkCategoryIsQOL" runat="server" Text="QOL" />

            <div style="clear:left;">
                <asp:CheckBox ID="chkAveragereports" runat="server" Text="Include on Average Reports" />
            </div>

            <asp:CheckBox ID="chkMonthReports" runat="server" Text="Include on Monthly Reports" />
        </div>

    </div>

    <div style="clear:left;padding-top:10px;">
        <asp:Button ID="btnUpdateCategory" runat="server" Text="Update" OnClick="btnUpdateCategory_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
    </div>

</asp:Content>

