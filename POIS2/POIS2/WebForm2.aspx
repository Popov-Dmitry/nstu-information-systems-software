<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="POIS2.WebForm2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br/>
    <br/>
    <br/>
    <h2>Регистрация пользователя</h2>
    <input type="text" placeholder="Введите логин" name="login" required/>
    <input type="password" placeholder="Введите пароль" name="password" required/>
    <button type="submit">Подтвердить</button>
</asp:Content>
