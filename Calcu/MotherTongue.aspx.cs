using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class MotherTongue : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if(rdoTamil.Checked)
            {
                lblResult.Text = "You have selected Tamil as your mother tongue.";
            }
            else if(rdoEnglish.Checked)
            {
                lblResult.Text = "You have selected English as your mother tongue.";
            }
            else if(rdoHindi.Checked)
            {
                lblResult.Text = "You have selected Hindi as your mother tongue.";
            }
            else
            {
                lblResult.Text = "Please select your mother tongue.";
            }
        }

        protected void rdoTamil_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoTamil.Checked)
            {
                lblResult.Text = "You have selected Tamil as your mother tongue.";
            }
        }
    }
}