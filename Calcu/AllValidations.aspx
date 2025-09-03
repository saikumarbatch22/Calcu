<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AllValidations.aspx.cs" Inherits="Calcu.AllValidations" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <%--Create a form with all server side validations--%>
        <%--    <asp:Label ID="lblFirst" runat="server" Text="Please enter FirstNum"></asp:Label>
            <asp:TextBox ID="txtFirst" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvFirst" runat="server" ControlToValidate="txtFirst" ErrorMessage="First Number is required" ForeColor="Red"></asp:RequiredFieldValidator>
            <br />
            <asp:Label ID="lblSecond" runat="server" Text="Please enter SecondNum"></asp:Label>
            <asp:TextBox ID="txtSecond" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="rfvSecond" runat="server" ControlToValidate="txtSecond" ErrorMessage="Second Number is required" ForeColor="Red"></asp:RequiredFieldValidator>
            <br />
            <asp:Label ID="lblResult" runat="server" Text="Result"></asp:Label>
            <asp:TextBox ID="txtResult" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" Text="Add" />
            <asp:Button ID="btnSub" runat="server" OnClick="btnSub_Click" Text="Subtract" />
            <asp:Button ID="btnMul" runat="server" OnClick="btnMul_Click" Text="Multiply" />
            <asp:Button ID="btnDiv" runat="server" OnClick="btnDiv_Click" Text="Divide" />
            <asp:Button ID="btnMod" runat="server" OnClick="btnMod_Click" Text="Modulus" />--%>
            <%--Create a registration form with firstname,lastname ,email,password,confirmpassword ,mobile number and age with submit button--%>
            <table align="center" style="background-color:aliceblue">
                <tr>
                    <td> <asp:Label ID="lblFirst" runat="server" Text="First Name"></asp:Label></td>
                    <td>
                        <asp:TextBox ID="txtFirst" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvFirst" runat="server" ControlToValidate="txtFirst"
                            ErrorMessage="First Name is required" ForeColor="Red"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                <tr>
                    <td> <asp:Label ID="lblLast" runat="server" Text="Last Name"></asp:Label></td>
                    <td> <asp:TextBox ID="txtLast" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvLast" runat="server" ControlToValidate="txtLast" ErrorMessage="Last Name is required" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    </tr>
                <tr>
                    <td><asp:Label ID="lblEmail" runat="server" Text="Email"></asp:Label></td>
                    <td><asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ErrorMessage="Invalid Email Format" ForeColor="Red" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"></asp:RegularExpressionValidator>
                    </td>
                    </tr>
                <tr>
                    <td> <asp:Label ID="lblPassword" runat="server" Text="Password"></asp:Label></td>
                    <td> <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required" ForeColor="Red"></asp:RequiredFieldValidator>
                    </td>
                    </tr>
                <tr>
                    <td>  <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password"></asp:Label></td>
                    <td> <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ControlToValidate="txtConfirmPassword" ErrorMessage="Confirm Password is required" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="cvPasswords" runat="server" ControlToCompare="txtPassword" ControlToValidate="txtConfirmPassword" ErrorMessage="Passwords do not match" ForeColor="Red"></asp:CompareValidator>
                    </td>
                    </tr>
                <tr>
                    <td><asp:Label ID="lblMobile" runat="server" Text="Mobile Number"></asp:Label></td>
                    <td><asp:TextBox ID="txtMobile" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvMobile" runat="server" ControlToValidate="txtMobile" ErrorMessage="Mobile Number is required" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revMobile" runat="server" ControlToValidate="txtMobile" ErrorMessage="Invalid Mobile Number" ForeColor="Red" ValidationExpression="^\d{10}$"></asp:RegularExpressionValidator>
                    </td>
                    </tr>
                <tr>
                    <td><asp:Label ID="lblAge" runat="server" Text="Age"></asp:Label></td>
                    <td><asp:TextBox ID="txtAge" runat="server"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvAge" runat="server" ControlToValidate="txtAge" ErrorMessage="Age is required" ForeColor="Red"></asp:RequiredFieldValidator>
                        <asp:RangeValidator ID="rvAge" runat="server" ControlToValidate="txtAge" ErrorMessage="Age must be between 18 and 100" ForeColor="Red" MinimumValue="18" MaximumValue="100" Type="Integer"></asp:RangeValidator>
                    </td>
                    </tr>
                <tr>
                    <td>
                        <asp:HyperLink ID="hyp" runat="server" NavigateUrl="~/Login.aspx">Login</asp:HyperLink>
                    </td>
                    <td> <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" /></td>
                    </tr>
                <tr>
                    <td></td>
                    <td >
                        <asp:Label ID="lbFirst" runat="server" ForeColor="Green"></asp:Label>
                    </td>
                    </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbLast" runat="server" ForeColor="Green"></asp:Label>

                    </td>
                    </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbEmail" runat="server" ForeColor="Green"></asp:Label>
                        </td>
                    </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbMobile" runat="server" ForeColor="Green"></asp:Label>

                        </td>
                    </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbPassword" runat="server" ForeColor="Green"></asp:Label>
                    </td>
                    </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbConfirmPassword" runat="server" ForeColor="Green"></asp:Label>
                    </td>
                    </tr>
                <tr>
                    <td></td>
                    <td>
                        <asp:Label ID="lbAge" runat="server" ForeColor="Green"></asp:Label>
                        </td>

                </tr>
                </table>


        </div>
    </form>
</body>
</html>
