<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="WebForm4.aspx.cs" Inherits="POIS3.WebForm4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1>Изменить данные контакте</h1>

    <form id="form1" runat="server" method="post">    
        <div>Контакт:</div>
 
        <asp:DropDownList ID="contactsList" OnSelectedIndexChanged="contactsList_SelectedIndexChanged" AutoPostBack="True" runat="server" CssClass="form-control" required="true">
            <asp:ListItem Selected="True" Value="0">Выберите контакт</asp:ListItem>
        </asp:DropDownList><br />
               
        <p><asp:TextBox ID="first_name" runat="server" type="text" CssClass="form-control" placeholder="Имя"></asp:TextBox></p>
        <p><asp:TextBox ID="middle_name" runat="server" type="text" CssClass="form-control" placeholder="Отчество"></asp:TextBox></p>
        <p><asp:TextBox ID="second_name" runat="server" type="text" CssClass="form-control" placeholder="Фамилия"></asp:TextBox></p>
        <p><asp:TextBox ID="phone_number" runat="server" type="text" CssClass="form-control" placeholder="Номер телефона" required="true"></asp:TextBox></p>
        <p><asp:TextBox ID="email" runat="server" type="email" CssClass="form-control" placeholder="E-mail"></asp:TextBox></p>
        <p><asp:TextBox ID="address" runat="server" type="text" CssClass="form-control" placeholder="Адрес"></asp:TextBox></p>
        
        <asp:Button ID="submit" OnClick="submit_Click" CssClass="btn btn-primary" text="Изменить в таблице" runat="server" Enabled="false" />
    </form>

</asp:Content>
