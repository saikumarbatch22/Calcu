<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Controls.aspx.cs" Inherits="Calcu.Controls" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblFirst" runat="server" Text="Please enter Name"></asp:Label>
                <asp:TextBox ID="txtFirst" runat="server"></asp:TextBox><br />
                <asp:Label ID="lblSecond" runat="server" Text="Please enter Course"></asp:Label>
                <asp:TextBox ID="txtSecond" runat="server" TextMode="Password"></asp:TextBox><br />
                <asp:Button ID="btnSubmit" runat="server"  Text="Submit" OnClick="btnSubmit_Click" /><br />
                <asp:Label ID="lblUFirst" runat="server" ></asp:Label><br />
                <asp:Label ID="lblUCourse" runat="server"></asp:Label>
                
            </div>
        </div>
    </form>
</body>
</html>
