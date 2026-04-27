<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Withdraw.aspx.cs" Inherits="Withdraw" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Withdraw - NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form runat="server">
        <h2>Withdraw</h2>

        <div class="balance-chip">
            &#8369; <asp:Label ID="lblBal" runat="server" />
        </div>

        <p class="helper">Minimum &#8369;100 &middot; Maximum &#8369;2,000 &middot; Multiples of &#8369;100 only</p>

        <div class="field">
            <span class="field-label">Amount (&#8369;)</span>
            <asp:TextBox ID="txtAmount" runat="server" />
        </div>

        <div class="btn-row" style="margin-top:24px;">
            <asp:Button ID="btnWithdraw" runat="server" Text="Withdraw"
                OnClick="btnWithdraw_Click" CssClass="btn-primary" />
            <asp:Button ID="btnBack" runat="server" Text="Back"
                PostBackUrl="Dashboard.aspx" CausesValidation="false" CssClass="btn-ghost" />
        </div>

        <asp:Label ID="lblMsg" runat="server" CssClass="msg" ForeColor="" />
    </form>
</body>
</html>
