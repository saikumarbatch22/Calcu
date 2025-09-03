using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class AllValidations : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
           

            lbFirst.Text="your name is "+ txtFirst.Text;
            lbLast.Text="your last name is "+txtLast.Text;
            lbEmail.Text="your email is "+txtEmail.Text;
            lbPassword.Text="your password is "+txtPassword.Text;
            lbConfirmPassword.Text="your confirm password is "+txtConfirmPassword.Text;
            lbMobile.Text="your mobile number is "+txtMobile.Text;
            lbLast.Text="your age is "+txtAge.Text;
            txtFirst.Text = "";
            txtLast.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtMobile.Text = "";
            txtAge.Text = "";


        }
    }
}