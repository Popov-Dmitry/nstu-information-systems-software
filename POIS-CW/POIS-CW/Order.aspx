<%@ Page Title="Бронирование билетов" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Order.aspx.cs" Inherits="POIS_CW.Order" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h3>Заполните информацию о себе:</h3>
    <p>При выкупе билетов вам необходимо будет назвать эти данные</p>
    <asp:TextBox ID="first_name" runat="server" placeholder="Имя" CssClass="form-control" Width="100%" ></asp:TextBox>
    <br />
    <asp:TextBox ID="second_name" runat="server" placeholder="Фамилия" CssClass="form-control" Width="100%" ></asp:TextBox>
    <br />
    <asp:TextBox ID="phone_number" runat="server" placeholder="Номер телефона" CssClass="form-control" Width="100%" ></asp:TextBox>
    <hr />
    <h3>Выбранные места:</h3>
    <div id="pls" runat="server"></div>
    <asp:Button ID="book" runat="server" Text="Подтвердить" CssClass="inp btn btn-primary btn-lg active" OnClick="book_Click"/>

    <style>
        .inp{
            margin-top: 15px;
        }
    </style>
</asp:Content>
