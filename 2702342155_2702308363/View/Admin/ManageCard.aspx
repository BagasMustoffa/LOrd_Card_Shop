<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManageCard.aspx.cs" Inherits="_2702342155_2702308363.View.Admin.ManageCard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>These Are The Cards</h1>

        <asp:Button ID="GoToInsertCardBtn" runat="server" Text="Insert New Button" OnClick="GoToInsertCardBtn_Click" />
        <asp:GridView ID="CardGridView" runat="server" AutoGenerateColumns="False" OnRowDeleting="CardGridView_RowDeleting" OnRowEditing="CardGridView_RowEditing">
            <Columns>
                <asp:BoundField DataField="CardId" HeaderText="No." SortExpression="CardId" />
                <asp:BoundField DataField="CardName" HeaderText="Name" SortExpression="CardName" />
                <asp:BoundField DataField="CardPrice" HeaderText="Price" SortExpression="CardPrice" />
                <asp:BoundField DataField="CardDesc" HeaderText="Description" SortExpression="CardDesc" />
                <asp:BoundField DataField="CardType" HeaderText="Type" SortExpression="CardType" />
                <asp:BoundField DataField="isFoil" HeaderText="Foil" SortExpression="isFoil" />
                <asp:CommandField ButtonType="Button" HeaderText="Update &amp; Delete" ShowCancelButton="False" ShowDeleteButton="True" ShowEditButton="True" ShowHeader="True" />
            </Columns>
        </asp:GridView>
        <asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" />
    </form>
</body>
</html>
