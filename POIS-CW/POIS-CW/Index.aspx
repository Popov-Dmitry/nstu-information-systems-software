<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="POIS_CW.Index" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:DataList ID="items_list" runat="server">
        <ItemTemplate>  
                <table cellpadding="2" cellspacing="0" border="1" style="width: 300px; height: 100px;   
                border: dashed 2px #04AFEF; background-color: #FFFFFF">  
                    <tr>  
                        <td>
                            <b>title: </b><span><%# Eval("title") %></span><br />  
                            <b>description: </b><span><%# Eval("description")%></span><br />  
                            <b>date: </b><span><%# Eval("date")%></span><br />  
                            <a runat="server" href='<%# "~/Performance?p=" + Eval("id") %>'>Забронировать билет</a><br /> 
                        </td>  
                    </tr>  
                </table>  
            </ItemTemplate>  
    </asp:DataList>
</asp:Content>
