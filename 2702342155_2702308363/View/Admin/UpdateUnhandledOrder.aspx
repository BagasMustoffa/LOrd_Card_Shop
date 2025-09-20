<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateUnhandledOrder.aspx.cs" Inherits="_2702342155_2702308363.View.Admin.UpdateUnhandledOrder" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="TransactionIdLbl" runat="server" Text="Transaction Id : "></asp:Label>
            <asp:Label ID="TransactionId_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="TransactionDateLbl" runat="server" Text="Transaction Date : "></asp:Label>
            <asp:Label ID="TransactionDate_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="CustomerIdLbl" runat="server" Text="Customer Id : "></asp:Label>
            <asp:Label ID="CustomerId_Lbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="StatusLbl" runat="server" Text="Status"></asp:Label>
            <asp:DropDownList ID="UpdateUnhandledDdl" runat="server">
                <asp:ListItem>Belum Diurus</asp:ListItem>
                <asp:ListItem>Sudah Diurus</asp:ListItem>
            </asp:DropDownList>
        </div>

        <asp:Button ID="UpdateUnhandledBtn" runat="server" Text="Update Order" OnClick="UpdateUnhandledBtn_Click" />
    </form>
</body>
</html>
