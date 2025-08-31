<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Calc.aspx.cs" Inherits="Calcu.Calc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
        .auto-style2 {
            height: 29px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table class="auto-style1">
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="lblFirst" runat="server" Text="Please enter FirstNum"></asp:Label>
                    </td>
                    <td class="auto-style2">
                        <asp:TextBox ID="txtFirst" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv" runat="server" ErrorMessage="Please enter number" ForeColor="Red" ControlToValidate="txtFirst"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="lblSecond" runat="server" Text="Please enter SecondNum"></asp:Label>
                    </td>
                    <td class="auto-style2">
                        <asp:TextBox ID="txtSecond" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtSecond" ErrorMessage="Please enter Number" ForeColor="#FF3300"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblResult" runat="server" Text="Result"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtResult" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnSub" runat="server" OnClick="btnSub_Click" Text="-" Width="60px" />
                    </td>
                    <td>
                        <asp:Button ID="btnMul" runat="server" OnClick="btnMul_Click" Text="Mul" />
                    </td>
                    <td>
                        <asp:Button ID="btnDiv" runat="server"  Text="Div" Width="60px" OnClick="btnDiv_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnMod" runat="server"  Text="Mod" Width="60px" OnClick="btnMod_Click" />
                    </td>
                </tr>
            </table>
        </div>
        <asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" Text="Add" />
    </form>
</body>
</html>
