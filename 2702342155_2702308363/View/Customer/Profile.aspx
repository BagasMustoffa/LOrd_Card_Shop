<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.Profile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Profile</h1>

        <div>
            <asp:Label ID="UsernameLbl" runat="server" Text="Name : "></asp:Label>
            <asp:Label ID="User_UsernameLbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="EmailLbl" runat="server" Text="Email : "></asp:Label>
            <asp:Label ID="User_UserEmailLbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="PasswordLbl" runat="server" Text="Password : "></asp:Label>
            <asp:Label ID="User_UserPasswordLbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="GenderLbl" runat="server" Text="Gender : "></asp:Label>
            <asp:Label ID="User_UserGenderLbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Label ID="DOB" runat="server" Text="Date Of Birth : "></asp:Label>
            <asp:Label ID="User_UserDOBLbl" runat="server" Text=""></asp:Label>
        </div>

        <div>
            <asp:Button ID="UpdateProfileBtn" runat="server" Text="Update Profile" OnClick="UpdateProfileBtn_Click" />
        </div>

        <asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" />
    </form>
</body>
</html>
