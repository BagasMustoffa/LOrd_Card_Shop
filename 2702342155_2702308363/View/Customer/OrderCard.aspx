<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderCard.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.OrderCard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>These Are The Cards</h1>
        <asp:GridView ID="OrderCardGridView" runat="server" AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="CardId" HeaderText="No." SortExpression="CardId" />
                <asp:BoundField DataField="CardName" HeaderText="Name" SortExpression="CardName" />
                <asp:BoundField DataField="CardPrice" HeaderText="Price" SortExpression="CardPrice" />
                <asp:BoundField DataField="CardDesc" HeaderText="Description" SortExpression="CardDesc" />
                <asp:BoundField DataField="CardType" HeaderText="Type" SortExpression="CardType" />
                <asp:BoundField DataField="isFoil" HeaderText="Foil" SortExpression="isFoil" />
            </Columns>
        </asp:GridView>

        <div>
            <asp:Label ID="InputCardIdLbl" runat="server" Text="No. Card"></asp:Label>
            <asp:TextBox ID="CardIdTxb" runat="server"></asp:TextBox>
            <asp:Button ID="CheckCardBtn" runat="server" Text="Check" OnClick="CheckCardBtn_Click"/>
        </div>

        <div>
            <asp:Label ID="CardIdLbl" runat="server" Text="No Card : "></asp:Label>
            <asp:Label ID="CardId_Lbl" runat="server" Text=""></asp:Label>
        </div>
        
        <div>
            <asp:Label ID="CardNameLbl" runat="server" Text="Name : "></asp:Label>
            <asp:Label ID="CardName_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="CardPriceLbl" runat="server" Text="Price : "></asp:Label>
            <asp:Label ID="CardPrice_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="CardDescLbl" runat="server" Text="Description : "></asp:Label>
            <asp:Label ID="CardDesc_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="CardTypeLbl" runat="server" Text="Type : "></asp:Label>
            <asp:Label ID="CardType_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="CardFoilLbl" runat="server" Text="Foil : "></asp:Label>
            <asp:Label ID="CardFoil_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="QuantityLbl" runat="server" Text="Quantity"></asp:Label>
            <asp:TextBox ID="QuantityTxb" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Button ID="OrderCardBtn" runat="server" Text="Order Card" OnClick="OrderCardBtn_Click" />
        </div>

        <div><asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" /></div>

        <div><asp:Label ID="ErrorLbl" runat="server" Text=""></asp:Label></div>

        <asp:Label ID="SuccessLbl" runat="server" Text=""></asp:Label>
    </form>
</body>
</html>
