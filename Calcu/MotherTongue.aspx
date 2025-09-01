<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MotherTongue.aspx.cs" Inherits="Calcu.MotherTongue" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div>
                <asp:Label ID="lblLangauge" runat="server" Text="Please enter Mother Tongue"></asp:Label><br />
                <asp:RadioButton ID="rdoTamil" runat="server" GroupName="Lang" Text="Tamil" AutoPostBack="True" OnCheckedChanged="rdoTamil_CheckedChanged" /><br />
                <asp:RadioButton ID="rdoEnglish" runat="server" GroupName="Lang" Text="English" /><br />
                <asp:RadioButton ID="rdoHindi" runat="server" GroupName="Lang" Text="Hindi" /><br />
                <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click"  /><br />
                <asp:Label ID="lblResult" runat="server"></asp:Label>

            </div>
        </div>
    </form>
</body>
</html>
