<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="InsertCard.aspx.cs" Inherits="_2702342155_2702308363.View.Admin.InsertCard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Insert New Card</h1>
        <div>
           <asp:Label ID="CardNameLbl" runat="server" Text="Name"></asp:Label>
           <asp:TextBox ID="CardNameTxb" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="CardPriceLbl" runat="server" Text="Price"></asp:Label>
            <asp:TextBox ID="CardPriceTxb" runat="server"></asp:TextBox>

        </div>

        <div>
            <asp:Label ID="CardDescLbl" runat="server" Text="Description"></asp:Label>
            <asp:TextBox ID="CardDescTxb" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="CardTypeLbl" runat="server" Text="Type"></asp:Label>
            <asp:DropDownList ID="CardTypeDdl" runat="server">
                <asp:ListItem>Monster</asp:ListItem>
                <asp:ListItem>Spell</asp:ListItem>
            </asp:DropDownList>
        </div>

         <div>
            <asp:Label ID="CardFoilLbl" runat="server" Text="Foil"></asp:Label>
            <asp:DropDownList ID="CardFoilDdl" runat="server">
                <asp:ListItem Text="Yes" Value="Yes" />
                <asp:ListItem Text="No" Value="No" />
            </asp:DropDownList>
        </div>

        <asp:Button ID="InsertCardBtn" runat="server" Text="Insert Card" OnClick="InsertCardBtn_Click" />

        <div>
            <asp:Label ID="ErrorLbl" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
