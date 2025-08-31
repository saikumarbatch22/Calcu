using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class Calc : System.Web.UI.Page
    {
        public int a, b, c;

        protected void btnSub_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirst.Text);
            b=Convert.ToInt32(txtSecond.Text);
            c = a - b;
            txtResult.Text = c.ToString();
                
        }

        protected void btnMul_Click(object sender, EventArgs e)
        {
            a = Convert.ToInt32(txtFirst.Text);
            b = Convert.ToInt32(txtSecond.Text);
            c = a * b;
            txtResult.Text = c.ToString();
        }

        protected void btnDiv_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirst.Text);
            b=Convert.ToInt32(txtSecond.Text);
            c = a / b;
            txtResult.Text = c.ToString();
        }

        protected void btnMod_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirst.Text);
            b=Convert.ToInt32(txtSecond.Text);
            c = a % b;
            txtResult.Text = c.ToString();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            a=Convert.ToInt32(txtFirst.Text);
            b=Convert.ToInt32(txtSecond.Text);
            c = a + b;
            txtResult.Text=c.ToString();

        }
    }
}