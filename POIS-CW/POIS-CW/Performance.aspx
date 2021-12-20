<%@ Page Title="Выбор билетов" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Performance.aspx.cs" Inherits="POIS_CW.Performance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <p style="text-align: center; margin-top: 10px">
        <button style="cursor: not-allowed; pointer-events: none; width: 520px; height: 35px; border: none">Сцена</button>
    </p>
    <p style="text-align: center">
        <span>1 &nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p1_1" runat="server" OnClientClick="return btnClick('p1_1')" Text="1" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_2" runat="server" OnClientClick="return btnClick('p1_2')" Text="2" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_3" runat="server" OnClientClick="return btnClick('p1_3')" Text="3" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_4" runat="server" OnClientClick="return btnClick('p1_4')" Text="4" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_5" runat="server" OnClientClick="return btnClick('p1_5')" Text="5" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_6" runat="server" OnClientClick="return btnClick('p1_6')" Text="6" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p1_7" runat="server" OnClientClick="return btnClick('p1_7')" Text="7" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_8" runat="server" OnClientClick="return btnClick('p1_8')" Text="8" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_9" runat="server" OnClientClick="return btnClick('p1_9')" Text="9" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_10" runat="server" OnClientClick="return btnClick('p1_10')" Text="10" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_11" runat="server" OnClientClick="return btnClick('p1_11')" Text="11" Width="30" Height="30"/></span>
        <span><asp:Button ID="p1_12" runat="server" OnClientClick="return btnClick('p1_12')" Text="12" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
    </p>
    <p style="text-align: center">
        <span>2 &nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p2_1" runat="server" OnClientClick="return btnClick('p2_1')" Text="1" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_2" runat="server" OnClientClick="return btnClick('p2_2')" Text="2" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_3" runat="server" OnClientClick="return btnClick('p2_3')" Text="3" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_4" runat="server" OnClientClick="return btnClick('p2_4')" Text="4" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_5" runat="server" OnClientClick="return btnClick('p2_5')" Text="5" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_6" runat="server" OnClientClick="return btnClick('p2_6')" Text="6" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p2_7" runat="server" OnClientClick="return btnClick('p2_7')" Text="7" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_8" runat="server" OnClientClick="return btnClick('p2_8')" Text="8" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_9" runat="server" OnClientClick="return btnClick('p2_9')" Text="9" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_10" runat="server" OnClientClick="return btnClick('p2_10')" Text="10" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_11" runat="server" OnClientClick="return btnClick('p2_11')" Text="11" Width="30" Height="30"/></span>
        <span><asp:Button ID="p2_12" runat="server" OnClientClick="return btnClick('p2_12')" Text="12" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
    </p>
    <p style="text-align: center">
        <span>3 &nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p3_1" runat="server" OnClientClick="return btnClick('p3_1')" Text="1" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_2" runat="server" OnClientClick="return btnClick('p3_2')" Text="2" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_3" runat="server" OnClientClick="return btnClick('p3_3')" Text="3" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_4" runat="server" OnClientClick="return btnClick('p3_4')" Text="4" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_5" runat="server" OnClientClick="return btnClick('p3_5')" Text="5" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p3_6" runat="server" OnClientClick="return btnClick('p3_6')" Text="6" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_7" runat="server" OnClientClick="return btnClick('p3_7')" Text="7" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_8" runat="server" OnClientClick="return btnClick('p3_8')" Text="8" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_9" runat="server" OnClientClick="return btnClick('p3_9')" Text="9" Width="30" Height="30"/></span>
        <span><asp:Button ID="p3_10" runat="server" OnClientClick="return btnClick('p3_10')" Text="10" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
    </p>
    <p style="text-align: center">
        <span>4 &nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p4_1" runat="server" OnClientClick="return btnClick('p4_1')" Text="1" Width="30" Height="30"/></span>
        <span><asp:Button ID="p4_2" runat="server" OnClientClick="return btnClick('p4_2')" Text="2" Width="30" Height="30"/></span>
        <span><asp:Button ID="p4_3" runat="server" OnClientClick="return btnClick('p4_3')" Text="3" Width="30" Height="30"/></span>
        <span><asp:Button ID="p4_4" runat="server" OnClientClick="return btnClick('p4_4')" Text="4" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p4_5" runat="server" OnClientClick="return btnClick('p4_5')" Text="5" Width="30" Height="30"/></span>
        <span><asp:Button ID="p4_6" runat="server" OnClientClick="return btnClick('p4_6')" Text="6" Width="30" Height="30"/></span>
        <span><asp:Button ID="p4_7" runat="server" OnClientClick="return btnClick('p4_7')" Text="7" Width="30" Height="30"/></span>
        <span><asp:Button ID="p4_8" runat="server" OnClientClick="return btnClick('p4_8')" Text="8" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
    </p>
    <p style="text-align: center">
        <span>5 &nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p5_1" runat="server" OnClientClick="return btnClick('p5_1')" Text="1" Width="30" Height="30"/></span>
        <span><asp:Button ID="p5_2" runat="server" OnClientClick="return btnClick('p5_2')" Text="2" Width="30" Height="30"/></span>
        <span><asp:Button ID="p5_3" runat="server" OnClientClick="return btnClick('p5_3')" Text="3" Width="30" Height="30"/></span>
        <span><asp:Button ID="p5_4" runat="server" OnClientClick="return btnClick('p5_4')" Text="4" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p5_5" runat="server" OnClientClick="return btnClick('p5_5')" Text="5" Width="30" Height="30"/></span>
        <span><asp:Button ID="p5_6" runat="server" OnClientClick="return btnClick('p5_6')" Text="6" Width="30" Height="30"/></span>
        <span><asp:Button ID="p5_7" runat="server" OnClientClick="return btnClick('p5_7')" Text="7" Width="30" Height="30"/></span>
        <span><asp:Button ID="p5_8" runat="server" OnClientClick="return btnClick('p5_8')" Text="8" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
    </p>
    <p style="text-align: center">
        <span>6 &nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p6_1" runat="server" OnClientClick="return btnClick('p6_1')" Text="1" Width="30" Height="30"/></span>
        <span><asp:Button ID="p6_2" runat="server" OnClientClick="return btnClick('p6_2')" Text="2" Width="30" Height="30"/></span>
        <span><asp:Button ID="p6_3" runat="server" OnClientClick="return btnClick('p6_3')" Text="3" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
        <span><asp:Button ID="p6_4" runat="server" OnClientClick="return btnClick('p6_4')" Text="5" Width="30" Height="30"/></span>
        <span><asp:Button ID="p6_5" runat="server" OnClientClick="return btnClick('p6_5')" Text="6" Width="30" Height="30"/></span>
        <span><asp:Button ID="p6_6" runat="server" OnClientClick="return btnClick('p6_6')" Text="7" Width="30" Height="30"/></span>
        <span>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp</span>
    </p>

    <div id="choice" style="font-size: 18px"></div>
    <a id="order" href="#" class="btn btn-primary btn-lg active" role="button" aria-pressed="true" style="visibility: hidden">Выбрать</a>

    <script type="text/javascript">
        var choice = new Array();

        function btnClick(place) {
            if (choice.includes(place)) {
                choice = choice.filter(item => item !== place)
                document.getElementById('choice').removeChild(document.getElementById('c' + place))
                btnVisible();
                changeHref();
                return false;
            }
            choice.push(place);
            var c = document.createElement('p');
            c.id = "c" + place;
            c.innerText = "Ряд: " + place.split("_")[0].replace("p", "") + ", место: " + place.split("_")[1];
            document.getElementById('choice').appendChild(c);
            btnVisible();
            changeHref();
            return false;
        }

        function btnVisible() {
            if (choice.length === 0) {
                document.getElementById('order').style.visibility = "hidden";
            }
            else {
                document.getElementById('order').style.visibility = "visible";
            }
        }

        function changeHref() {
            var c = "/Order?" + window.location.href.split("?")[1] + "&c=";
            for (var i = 0; i < choice.length; i++) {
                c += choice[i] + "-";
            }
            console.log(c);
            document.getElementById('order').setAttribute('href', c.slice(0, -1));
        }
    </script>

</asp:Content>
