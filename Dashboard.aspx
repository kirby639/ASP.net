<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Dashboard" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Dashboard — NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h2>Dashboard</h2>

        <div class="info-card">
            <div class="stat">
                <span class="stat-label">Account Holder</span>
                <asp:Label ID="lblName" runat="server" CssClass="stat-value" />
            </div>
            <div class="stat">
                <span class="stat-label">Account No</span>
                <asp:Label ID="lblAcc" runat="server" CssClass="stat-value" />
            </div>
            <div class="stat">
                <span class="stat-label">Member Since</span>
                <asp:Label ID="lblDate" runat="server" CssClass="stat-value" />
            </div>
            <div class="stat">
                <span class="stat-label">Balance</span>
                <asp:Label ID="lblBal" runat="server" CssClass="stat-value balance" />
            </div>
        </div>

        <div class="btn-row">
            <asp:Button ID="btnDeposit"  runat="server" Text="Deposit"       PostBackUrl="Deposit.aspx"            CssClass="btn-primary" />
            <asp:Button ID="btnWithdraw" runat="server" Text="Withdraw"      PostBackUrl="Withdraw.aspx"           CssClass="btn-ghost" />
            <asp:Button ID="btnSend"     runat="server" Text="Send Money"    PostBackUrl="SendMoney.aspx"          CssClass="btn-ghost" />
            <asp:Button ID="btnHistory"  runat="server" Text="History"       PostBackUrl="TransactionHistory.aspx" CssClass="btn-ghost" />
            <asp:Button ID="btnChange"   runat="server" Text="Change Password" PostBackUrl="ChangePassword.aspx"   CssClass="btn-ghost" />
            <asp:Button ID="btnLogout"   runat="server" Text="Logout"        OnClick="btnLogout_Click"             CssClass="btn-danger" />
        </div>
    </form>
</body>
</html>
