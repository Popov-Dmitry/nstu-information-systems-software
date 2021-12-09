<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Order.aspx.cs" Inherits="POIS_CW.Order" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h3>Заполните информацию о себе:</h3>
    <p>При выкупе билетов вам необходимо будет назвать эти данные</p>
    <asp:TextBox ID="first_name" runat="server" placeholder="Имя" CssClass="inp" Width="100%" ></asp:TextBox>
    <br />
    <asp:TextBox ID="second_name" runat="server" placeholder="Фамилия" CssClass="inp" Width="100%" ></asp:TextBox>
    <br />
    <asp:TextBox ID="phone_number" runat="server" placeholder="Номер телефона" CssClass="inp" Width="100%" ></asp:TextBox>
    <br />
    <hr />
    <h3>Выбранные места:</h3>
    <div id="pls" runat="server"></div>
    <asp:Button ID="book" runat="server" Text="Подтвердить" CssClass="inp" OnClick="book_Click"/>

    <style>
        .inp{
            margin-top: 15px;
        }
    </style>
</asp:Content>
