<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CustomerHome.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.CustomerHome" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="~/Css/Home.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <header>
            <div class="container">
                <h1>LOrd Card Shop</h1>
                <h2><asp:Label ID="WelcomeLbl" runat="server" Text=""></asp:Label></h2>
                <asp:Button ID="OrderCardBtn" runat="server" Text=" Order Card " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="OrderCardBtn_Click"/>
                <asp:Button ID="CardBtn" runat="server" Text=" Cart " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="CardBtn_Click"/>
                <asp:Button ID="TransactionHistoryBtn" runat="server" Text=" Transaction History " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="TransactionHistoryBtn_Click"/>
                <asp:Button ID="ProfileBtn" runat="server" Text=" Profile " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="ProfileBtn_Click"/>
                <asp:Button ID="LogoutBtn" runat="server" Text=" Logout " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="LogoutBtn_Click"/>
            </div>
        </header>
    </form>
</body>
</html>
