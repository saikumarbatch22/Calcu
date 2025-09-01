<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PageLifeCycleEvents.aspx.cs" Inherits="Calcu.PageLifeCycleEvents" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lblmesg" runat="server" ></asp:Label>
            <asp:Button ID="btnClick" runat="server" Text="Click Me" OnClick="btnClick_Click"  />
        </div>
    </form>
</body>
</html>
