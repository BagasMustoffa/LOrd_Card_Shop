<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.Cart" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Your Cart</h1>
        <asp:GridView ID="CartGridView" runat="server" AutoGenerateColumns="False" OnSelectedIndexChanging="CartGridView_SelectedIndexChanging">
            <Columns>
                <asp:BoundField DataField="CartId" HeaderText="No." SortExpression="CartId" />
                <asp:BoundField DataField="CardId" HeaderText="Card Name" SortExpression="CardId" />
                <asp:BoundField DataField="UserId" HeaderText="Username" SortExpression="UserId" />
                <asp:BoundField DataField="Quantity" HeaderText="Quantity" SortExpression="Quantity" />
                <asp:CommandField ButtonType="Button" HeaderText="Checkout" ShowSelectButton="true" ShowHeader="True" />
            </Columns>
        </asp:GridView>

        <div><asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" /></div>
    </form>
</body>
</html>
