<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SendMoney.aspx.cs" Inherits="SendMoney" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Send Money - NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form runat="server">
        <h2>Send Money</h2>

        <div class="balance-chip">
            &#8369; <asp:Label ID="lblBal" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Recipient Account Number</span>
            <asp:TextBox ID="txtRecipient" runat="server" />
            <asp:RequiredFieldValidator ControlToValidate="txtRecipient"
                ErrorMessage="Account number is required." ForeColor="" CssClass="msg msg-error" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Amount (&#8369;) &mdash; multiples of &#8369;100</span>
            <asp:TextBox ID="txtAmount" runat="server" />
            <asp:RequiredFieldValidator ControlToValidate="txtAmount"
                ErrorMessage="Amount is required." ForeColor="" CssClass="msg msg-error" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Note (optional)</span>
            <asp:TextBox ID="txtNote" runat="server" MaxLength="255" />
        </div>

        <div class="btn-row" style="margin-top:24px;">
            <asp:Button ID="btnSend" runat="server" Text="Send Money"
                OnClick="btnSend_Click" CssClass="btn-primary" />
            <asp:Button ID="btnBack" runat="server" Text="Back"
                PostBackUrl="Dashboard.aspx" CausesValidation="false" CssClass="btn-ghost" />
        </div>

        <asp:Label ID="lblMsg" runat="server" CssClass="msg" ForeColor="" />
    </form>
</body>
</html>
