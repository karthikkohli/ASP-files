<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="Index.aspx.cs" Inherits="WebApplication2.Index" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Token Demo</title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Button ID="btnGetToken" runat="server" Text="Get Token" OnClick="btnGetToken_Click" />
        <br /><br />
        <asp:Label ID="lblToken" runat="server" ForeColor="Green"></asp:Label>
        <br />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
    </form>
</body>
</html>
