<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="_2702342155_2702308363.View.Guest.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Login Form</h1>
        <div>
            <asp:Label ID="UsernameLbl" runat="server" Text="Username"></asp:Label>
            <asp:TextBox ID="UsernameTxb" runat="server"></asp:TextBox>
        </div>
        <div>
            <asp:Label ID="PasswordLbl" runat="server" Text="Password"></asp:Label>
            <asp:TextBox ID="PasswordTxb" runat="server" TextMode="Password"></asp:TextBox>
        </div>

        <asp:CheckBox ID="RememberMeChkbx" runat="server" Text="Remember Me"/>

        <div>
            <asp:Button ID="LoginBtn" runat="server" Text="Login" OnClick="LoginBtn_Click" />
        </div>

        <div>
            <asp:Label ID="ErrorLbl" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
