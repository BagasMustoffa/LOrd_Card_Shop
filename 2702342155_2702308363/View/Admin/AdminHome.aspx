<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="_2702342155_2702308363.View.Admin.AdminHome" %>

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
                <asp:Button ID="ManageCardBtn" runat="server" Text=" Manage Card (Insert, Update, Delete) " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="ManageCardBtn_Click"/>
                <asp:Button ID="TransactionBtn" runat="server" Text=" Transaction Report " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="TransactionBtn_Click"/>
                <asp:Button ID="TransactionHistoryBtn" runat="server" Text=" Transaction History " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="TransactionHistoryBtn_Click"/>
                <asp:Button ID="HandleOrderBtn" runat="server" Text=" Handle Order " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="HandleOrderBtn_Click" />
                <asp:Button ID="ProfileBtn" runat="server" Text=" Profile " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="ProfileBtn_Click" />
                <asp:Button ID="LogoutBtn" runat="server" Text=" Logout " BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="LogoutBtn_Click"/>        
            </div>
        </header>

        <div class="container">
            <div>
                <h2>List Customer(s)</h2>
                <asp:ListBox ID="UserListBox" runat="server" Height="300"></asp:ListBox>
            </div>
            <div>
                <asp:Label ID="UserLoggedInCountLbl" runat="server" Text="0 User(s) Online"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
