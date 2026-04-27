<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="ForgotPassword" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Forgot Password — NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h1>Forgot Password</h1>

        <!-- Step 1 -->
        <asp:Panel ID="pnlStep1" runat="server">
            <p class="helper">Enter your username and registered email to verify your identity.</p>

            <div class="field">
                <span class="field-label">Username</span>
                <asp:TextBox ID="txtUser" runat="server" />
                <asp:RequiredFieldValidator ControlToValidate="txtUser"
                    ErrorMessage="Username is required." ForeColor="" CssClass="msg msg-error" runat="server" />
            </div>

            <div class="field">
                <span class="field-label">Email Address</span>
                <asp:TextBox ID="txtEmail" runat="server" />
                <asp:RequiredFieldValidator ControlToValidate="txtEmail"
                    ErrorMessage="Email is required." ForeColor="" CssClass="msg msg-error" runat="server" />
            </div>

            <div class="btn-row" style="margin-top:24px;">
                <asp:Button ID="btnVerify" runat="server" Text="Verify Identity"
                    OnClick="btnVerify_Click" CssClass="btn-primary" />
            </div>

            <asp:Label ID="lblStep1Msg" runat="server" CssClass="msg msg-error" ForeColor="" />
        </asp:Panel>

        <!-- Step 2 -->
        <asp:Panel ID="pnlStep2" runat="server" Visible="false">
            <p class="helper" style="color:#00d4b4;">✓ Identity verified. Set your new password below.</p>

            <div class="field">
                <span class="field-label">New Password</span>
                <asp:TextBox ID="txtNewPass" runat="server" TextMode="Password" />
                <asp:RequiredFieldValidator ControlToValidate="txtNewPass"
                    ErrorMessage="New password is required." ForeColor="" CssClass="msg msg-error" runat="server" />
            </div>

            <div class="field">
                <span class="field-label">Confirm New Password</span>
                <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" />
                <asp:RequiredFieldValidator ControlToValidate="txtConfirm"
                    ErrorMessage="Please confirm your password." ForeColor="" CssClass="msg msg-error" runat="server" />
                <asp:CompareValidator ControlToValidate="txtConfirm" ControlToCompare="txtNewPass"
                    ErrorMessage="Passwords do not match." ForeColor="" CssClass="msg msg-error" runat="server" />
            </div>

            <div class="btn-row" style="margin-top:24px;">
                <asp:Button ID="btnReset" runat="server" Text="Reset Password"
                    OnClick="btnReset_Click" CssClass="btn-primary" />
            </div>

            <asp:Label ID="lblStep2Msg" runat="server" CssClass="msg" ForeColor="" />
        </asp:Panel>

        <div class="link-row">
            <a href="Login.aspx">Back to Login</a>
        </div>
    </form>
</body>
</html>
