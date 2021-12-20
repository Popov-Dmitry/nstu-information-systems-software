<%@ Page Title="Афиша" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="POIS_CW.Index" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:DataList ID="items_list" runat="server">
        <ItemTemplate>  
                <table cellpadding="2" cellspacing="0" border="1" class="tb">  
                    <tr>  
                        <td class="data">
                            <b class="mrg" style="font-size: 22px"><span><%# Eval("title") %></span></b><br />  
                            <b class="mrg">Описание: </b><span><%# Eval("description")%></span><br />  
                            <b class="mrg" class="mrg">Дата: </b><span><%# Eval("date")%></span><br />  
                            <a class="mrg book btn btn-primary btn-lg active" runat="server" href='<%# "~/Performance?p=" + Eval("id") %>'>Забронировать билет</a><br /> 
                        </td>  
                    </tr>  
                </table>  
            </ItemTemplate>  
    </asp:DataList>

    <style>
        .tb {
            width: 1000px; 
            height: 100px;   
            border: solid 2px #1e7bd4; 
            background-color: #fbf8f8;
            margin-top: 4px;
        }
        .data {
            font-size: 18px;
        }
        .mrg {
            margin-left: 4px;
            margin-right: 4px;
        }
        .book {
            font-size: 16px; 
            margin-top: 4px;
            margin-bottom:6px
        }
        
    </style>
</asp:Content>
