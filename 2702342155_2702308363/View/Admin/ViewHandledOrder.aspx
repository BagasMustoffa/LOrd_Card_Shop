<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewHandledOrder.aspx.cs" Inherits="_2702342155_2702308363.View.Admin.ViewHandledOrder" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:GridView ID="HandledOrderGridView" runat="server" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="TransactionId" HeaderText="No. " SortExpression="TransactionId" />
                    <asp:BoundField DataField="TransactionDate" HeaderText="Date" SortExpression="TransactionDate" />
                    <asp:BoundField DataField="CustomerId" HeaderText="Customer Id" SortExpression="CustomerId" />
                    <asp:BoundField DataField="Status" HeaderText="Status" SortExpression="Status" />
                </Columns>
            </asp:GridView>

            <div><asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" /></div>
        </div>
    </form>
</body>
</html>
