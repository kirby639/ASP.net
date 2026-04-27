<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="ChangePassword" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Change Password — NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h1>Change Password</h1>

        <div class="field">
            <span class="field-label">Old Password</span>
            <asp:TextBox ID="txtOld" runat="server" TextMode="Password" />
        </div>

        <div class="field">
            <span class="field-label">New Password</span>
            <asp:TextBox ID="txtNew" runat="server" TextMode="Password" />
        </div>

        <div class="btn-row" style="margin-top:24px;">
            <asp:Button ID="btnChange" runat="server" Text="Update Password"
                OnClick="btnChange_Click" CssClass="btn-primary" />
            <asp:Button ID="btnBack" runat="server" Text="Back"
                PostBackUrl="Dashboard.aspx" CausesValidation="false" CssClass="btn-ghost" />
        </div>

        <asp:Label ID="lblMsg" runat="server" CssClass="msg" ForeColor="" />
    </form>
</body>
</html>
