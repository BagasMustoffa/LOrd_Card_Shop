<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GuestHome.aspx.cs" Inherits="_2702342155_2702308363.View.Guest.GuestHome" %>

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
                <h2>Welcome, Guest!!!</h2>
                <asp:Button ID="RegisterBtn" runat="server" Text="Register" BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="RegisterBtn_Click" />
                <asp:Button ID="LoginBtn" runat="server" Text="Login" BackColor="#33cc33" ForeColor="#000000" BorderColor="#33cc33" OnClick="LoginBtn_Click" />
            </div>
        </header>
    </form>
</body>
</html>
