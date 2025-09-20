<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HandleOrder.aspx.cs" Inherits="_2702342155_2702308363.View.Admin.HandleOrder" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Button ID="ViewUnhandledBtn" runat="server" Text="View Unhandled Order" OnClick="ViewUnhandledBtn_Click" />
            <asp:Button ID="ViewHandledBtn" runat="server" Text="View Handled Order" OnClick="ViewHandledBtn_Click" />
            <div><asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" /></div>
        </div>
    </form>
</body>
</html>
