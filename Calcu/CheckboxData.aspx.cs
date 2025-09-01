using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class CheckboxData : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            /*
             * Checkbox is used to select multiple options from a list of options.
             * Checkbox has following properties:
             * 1. ID: It is used to identify the checkbox control.
             * 2. Text: It is used to set the text on the checkbox.
             * 3. CssClass: It is used to set the CSS class for the checkbox.
             * 4. Enabled: It is used to enable or disable the checkbox.
             * 5. Visible: It is used to show or hide the checkbox.
             */
            if (chkReading.Checked)
            {
                lblSelectedHobbies.Text = "You have selected Reading .<br/>";
            }
            if (chkTraveling.Checked)
            {
                lblSelectedHobbies.Text += "You have selected Travelling .<br/>";
            }
            if (chkCooking.Checked)
            {
                lblSelectedHobbies.Text += "You have selected Cooking as Hobbies.<br/>";
            }
            if (chkSports.Checked)
            {
                lblSelectedHobbies.Text += "You have selected Sports .<br/>";
            }

        }

        protected void chkReading_CheckedChanged(object sender, EventArgs e)
        {
            if (chkReading.Checked)
            {
                lblSelectedHobbies.Text = "You have selected Reading as Hobbies.";
            }
            else
            {
                lblSelectedHobbies.Text = "You have not selected Reading as Hobbies.";
            }
        }
    }
}