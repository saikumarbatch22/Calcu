using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class TextBox : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Button1.Visible=false;


        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            if (TextBox1.Text.Length > 0)
            {
                //lblMessage.Text = "You have entered some text.";
                Button1.Visible = true;
            }
            else
            {
                // lblMessage.Text = "TextBox is empty. Please enter some text.";
                Button1.Visible = false;
            }
        }
    }
}