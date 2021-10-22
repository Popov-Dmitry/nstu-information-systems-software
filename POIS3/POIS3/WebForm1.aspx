<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="POIS3.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Телефонный справочник</h1>
    <p>На этой странице отображаются контакты, содержащиеся в телефонном справочнике. Список можно изменить, добавив, удалив или обновив сведения о контактах.</p>
    <hr />
    <asp:Table ID="table" runat="server" CssClass="table" HorizontalAlign="Center"></asp:Table>
</asp:Content>
