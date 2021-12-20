<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="WebForm3.aspx.cs" Inherits="POIS3.WebForm3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Удаление контакта из телефонного справочника</h1>
    <div>Выберите контакт из списка:</div>
    <form id="form1" runat="server" method="post">
        <asp:DropDownList ID="contactsList" runat="server" CssClass="form-control" required="true">
            <asp:ListItem Selected="True" Value="0">Выберите контакт</asp:ListItem>
        </asp:DropDownList><br />
        <asp:Button ID="submit" OnClick="submit_Click" CssClass="btn btn-primary" text="Удалить из справочника" runat="server" />
        <asp:Button ID="delete_all" OnClick="delete_all_Click" CssClass="btn btn-primary" text="Удалить все из справочника" runat="server" />
    </form>

</asp:Content>
