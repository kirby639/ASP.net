<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="registration_aspx" %>
<!DOCTYPE html>
<html lang="en" xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Register — NeoBank</title>
    <link rel="stylesheet" href="Site.css" />
</head>
<body>
    <form id="form1" runat="server">
        <h1>Create account</h1>

        <div class="field">
            <span class="field-label">Full Name</span>
            <asp:TextBox ID="txtName" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Username</span>
            <asp:TextBox ID="txtUser" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Password</span>
            <asp:TextBox ID="txtPass" runat="server" TextMode="Password" />
        </div>

        <div class="field">
            <span class="field-label">Confirm Password</span>
            <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" />
            <asp:CompareValidator ID="cvPassMatch" ControlToValidate="txtConfirm"
                ControlToCompare="txtPass" ErrorMessage="Passwords do not match."
                ForeColor="" CssClass="msg msg-error" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Email</span>
            <asp:TextBox ID="txtEmail" runat="server" />
        </div>

        <div class="field">
            <span class="field-label">Contact No</span>
            <asp:TextBox ID="txtContact" runat="server" />
        </div>

        <div class="btn-row" style="margin-top:24px;">
            <asp:Button ID="btnRegister" runat="server" Text="Register"
                OnClick="btnRegister_Click" CssClass="btn-primary" />
            <asp:Button ID="btnClear" runat="server" Text="Clear"
                OnClick="btnClear_Click" CausesValidation="false" CssClass="btn-ghost" />
        </div>

        <asp:Label ID="lblMessage" runat="server" CssClass="msg" ForeColor="" />

        <div class="link-row">
            <a href="Login.aspx">Already have an account? Sign in</a>
        </div>
    </form>
</body>
</html>
