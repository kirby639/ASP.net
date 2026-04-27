<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Login — NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h1>Welcome back</h1>

        <div class="field">
            <span class="field-label">Username</span>
            <asp:TextBox ID="txtUser" runat="server" />
            <asp:RequiredFieldValidator ID="rfvUser" ControlToValidate="txtUser"
                ErrorMessage="Username is required." ForeColor="" CssClass="msg msg-error" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Password</span>
            <asp:TextBox ID="txtPass" runat="server" TextMode="Password" />
            <asp:RequiredFieldValidator ID="rfvPass" ControlToValidate="txtPass"
                ErrorMessage="Password is required." ForeColor="" CssClass="msg msg-error" runat="server" />
        </div>

        <div class="btn-row" style="margin-top:24px;">
            <asp:Button ID="btnLogin" runat="server" Text="Sign In"
                OnClick="btnLogin_Click" CssClass="btn-primary" />
        </div>

        <asp:Label ID="lblMsg" runat="server" CssClass="msg msg-error" ForeColor="" />

        <div class="link-row">
            <a href="Registration.aspx">Create account</a>
            <a href="ForgotPassword.aspx">Forgot password?</a>
        </div>
    </form>
</body>
</html>
