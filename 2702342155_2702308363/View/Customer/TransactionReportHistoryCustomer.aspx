<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransactionReportHistoryCustomer.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.TransactionReportHistoryCustomer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Transaction Report History</h1>
        <hr />
        <div style="padding: 50px">
            <table style="width: 500px" border="1">
                <tr>
                    <td>Date</td>
                    <td>Buyer</td>
                    <td>Total Product</td>
                    <td>Details</td>
                </tr>

                <% foreach (var x in transaction){ %>
                    <tr>
                        <td><% Response.Write(x.TransactionDate); %></td>
                        <td><%= x.User.UserName %></td>
                        <td><%= x.TransactionDetails.Count() %></td>
                        <td><a href="/View/Customer/TransactionDetailHistoryCustomer.aspx?id=<%=x.TransactionId %>">View Detail</a></td>
                    </tr>

                <%  } %>
                
            </table>

        </div>        

        <asp:Button ID="BackBtn" runat="server" Text="Back" OnClick="BackBtn_Click" />
    </form>
    </form>
</body>
</html>
