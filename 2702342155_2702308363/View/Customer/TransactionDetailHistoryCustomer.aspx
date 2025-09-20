<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TransactionDetailHistoryCustomer.aspx.cs" Inherits="_2702342155_2702308363.View.Customer.TransactionDetailHistoryCustomer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <h1>Transaction Detail History</h1>
        <hr />

        <div style="padding: 50px">
            <table style="width: 500px" border="1">
                <tr>
                    <td>Date</td>
                    <td><%= Tran.TransactionDate %></td>
                </tr>

                <tr>
                    <td>Buyer</td>
                    <td><%= Tran.User.UserName %></td>
                </tr>

                <tr>
                    <td>Total Product</td>
                    <td><%= Tran.TransactionDetails.Count() %></td>
                </tr>

                <tr>
                    <td>Total Quantity</td>
                    <td><%= Tran.TransactionDetails.Sum(detail => detail.Quantity) %></td>
                </tr>

                <tr>
                    <td>Total Type</td>
                    <td><%= Tran.TransactionDetails.GroupBy(x => x.Card.CardType).Count() %></td>
                </tr>

                <tr>
                    <td>Total Money Spent</td>
                    <td><%= Tran.User.TransactionHeaders.Sum(x => x.TransactionDetails.Sum(y => y.Quantity * y.Card.CardPrice)) %></td>
                </tr>

                <tr>
                    <td>Max Money Spent</td>
                    <td><%= Tran.User.TransactionHeaders.Max(x => x.TransactionDetails.Sum(y => y.Quantity * y.Card.CardPrice)) %></td>
                </tr>

                <tr>
                    <td>Min Money Spent</td>
                    <td><%= Tran.User.TransactionHeaders.Min(x => x.TransactionDetails.Sum(y => y.Quantity * y.Card.CardPrice)) %></td>
                </tr>

                <tr>
                    <td>Avg Money Spent</td>
                    <td><%= Tran.User.TransactionHeaders.Average(x => x.TransactionDetails.Sum(y => y.Quantity * y.Card.CardPrice)) %></td>
                </tr>
                
            </table>

        </div>

        <hr />

        <table style="width: 800px" border="1">
            <tr>
                <th>Card Name</th>
                <th>Card Type</th>
                <th>Quantity</th>
                <th>SubTotal</th>
            </tr>

            <% foreach (var x in Tran.TransactionDetails) { %>
                <tr>
                    <td><%= x.Card.CardName %></td>
                    <td><%= x.Card.CardType%></td>
                    <td><%= x.Quantity%></td>
                    <td><%= x.Quantity * x.Card.CardPrice%></td>
                </tr>

             <% } %>

            <tr>
                <td colspan="3">Total</td>
                <td colspan="1"><%= Tran.TransactionDetails.Sum(x => x.Card.CardPrice * x.Quantity) %></td>
            </tr>
        </table>
    </form>
</body>
</html>
