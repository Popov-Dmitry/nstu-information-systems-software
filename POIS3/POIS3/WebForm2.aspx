<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="POIS3.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Добавление контакта в телефонный справочник</h1>
    <form id="form1" runat="server" method="post">
        <p><asp:TextBox ID="first_name" runat="server" type="text" CssClass="form-control" placeholder="Имя"></asp:TextBox></p>
        <p><asp:TextBox ID="middle_name" runat="server" type="text" CssClass="form-control" placeholder="Отчество"></asp:TextBox></p>
        <p><asp:TextBox ID="second_name" runat="server" type="text" CssClass="form-control" placeholder="Фамилия"></asp:TextBox></p>
        <p><asp:TextBox ID="phone_number" runat="server" type="text" CssClass="form-control" placeholder="Номер телефона" required="true"></asp:TextBox></p>
        <p><asp:TextBox ID="email" runat="server" type="email" CssClass="form-control" placeholder="E-mail"></asp:TextBox></p>
        <p><asp:TextBox ID="address" runat="server" type="text" CssClass="form-control" placeholder="Адрес"></asp:TextBox></p>
        <hr />
        
        <asp:Button ID="submit" OnClick="submit_Click" CssClass="btn btn-primary" text="Добавить контакт в справочник" runat="server" />
    </form>

</asp:Content>
