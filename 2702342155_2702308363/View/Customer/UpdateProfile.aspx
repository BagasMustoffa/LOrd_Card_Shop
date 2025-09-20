<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdateProfile.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.UpdateProfile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Update Profile</h1>

        <div>
            <asp:Label ID="UsernameLbl" runat="server" Text="Username"></asp:Label>
            <asp:TextBox ID="UsernameTxb" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="EmailLbl" runat="server" Text="Email"></asp:Label>
            <asp:TextBox ID="EmailTxb" runat="server"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="OldPasswordLbl" runat="server" Text="Old Password"></asp:Label>
            <asp:TextBox ID="OldPasswordTxb" runat="server" TextMode="Password"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="NewPasswordLbl" runat="server" Text="New Password"></asp:Label>
            <asp:TextBox ID="NewPasswordTxb" runat="server" TextMode="Password"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="ConfirmPasswordLbl" runat="server" Text="Confirm Password"></asp:Label>
            <asp:TextBox ID="ConfirmPasswordTxb" runat="server" TextMode="Password"></asp:TextBox>
        </div>

        <div>
            <asp:Label ID="GenderLbl" runat="server" Text="Gender"></asp:Label>
        </div>

        <div>
            <asp:RadioButton ID="MaleRadioBtn" runat="server" GroupName="gender" Text="Male"/>
            <asp:RadioButton ID="FemaleRadioBtn" runat="server" GroupName="gender" Text="Female"/>
        </div>

        <div>
            <asp:Label ID="DOBlbl" runat="server" Text="Date Of Birth"></asp:Label>
            <asp:Calendar ID="DOBCalendar" runat="server" BackColor="White" BorderColor="#999999" DayNameFormat="Shortest" Font-Names="Verdana" Font-Size="8pt" ForeColor="Black" Height="180px" Width="200px" CellPadding="4">
                <DayHeaderStyle BackColor="#CCCCCC" Font-Bold="True" Font-Size="7pt" />
                <NextPrevStyle VerticalAlign="Bottom" />
                <OtherMonthDayStyle ForeColor="#808080" />
                <SelectedDayStyle BackColor="#666666" ForeColor="White" Font-Bold="True" />
                <SelectorStyle BackColor="#CCCCCC" />
                <TitleStyle BackColor="#999999" Font-Bold="True" BorderColor="Black" />
                <TodayDayStyle BackColor="#CCCCCC" ForeColor="Black" />
                <WeekendDayStyle BackColor="#FFFFCC" />
            </asp:Calendar>
        </div>

        <asp:Button ID="UpdateProfileBtn" runat="server" Text="Update Profile" OnClick="UpdateProfileBtn_Click" />
        <div>
            <asp:Label ID="ErrorLbl" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
