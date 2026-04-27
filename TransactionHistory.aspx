<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TransactionHistory.aspx.cs" Inherits="TransactionHistory" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Transaction History — NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body class="wide">
    <form runat="server">
        <h2>Transaction History</h2>

        <div class="filter-bar">
            <label>Filter</label>
            <asp:DropDownList ID="ddlFilter" runat="server" AutoPostBack="true"
                OnSelectedIndexChanged="ddlFilter_Changed">
                <asp:ListItem Value="All"      Text="All" />
                <asp:ListItem Value="Deposit"  Text="Deposit" />
                <asp:ListItem Value="Withdraw" Text="Withdraw" />
                <asp:ListItem Value="Sent"     Text="Sent" />
                <asp:ListItem Value="Received" Text="Received" />
            </asp:DropDownList>
            <asp:Button ID="btnBack" runat="server" Text="Back to Dashboard"
                PostBackUrl="Dashboard.aspx" CausesValidation="false" CssClass="btn-ghost" />
        </div>

        <div class="grid-wrap">
            <asp:GridView ID="gvHistory" runat="server" AutoGenerateColumns="false"
                EmptyDataText="No transactions found." GridLines="None">
                <Columns>
                    <asp:BoundField DataField="TransactionDate" HeaderText="Date"
                        DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    <asp:TemplateField HeaderText="Type">
                        <ItemTemplate>
                            <%# GetTypeBadge(Eval("DisplayType").ToString()) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount">
                        <ItemTemplate>
                            <%# GetAmountDisplay(Eval("DisplayType").ToString(),
                                                 Convert.ToDecimal(Eval("Amount"))) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Counterpart">
                        <ItemTemplate>
                            <%# GetCounterpart(Eval("DisplayType").ToString(),
                                               Eval("SenderUsername").ToString(),
                                               Eval("ReceiverUsername").ToString()) %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Note" HeaderText="Note" />
                </Columns>
            </asp:GridView>
        </div>

        <asp:Label ID="lblMsg" runat="server" CssClass="msg msg-info" ForeColor="" />
    </form>
</body>
</html>
