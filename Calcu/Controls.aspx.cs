using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    /*
     * WEb Form Controls:
     * 1. Button
     * 2. TextBox
     * 3. Label
     * 4. CheckBox
     * 5. RadioButton
     * 6. DropDownList
     * 7. ListBox
     * 8. HyperLink
     * 9. Image
     * 10. Panel
     * 11. Calendar
     * 12. FileUpload
     * 13. AdRotator
     * 14. BulletedList
     * 15. MultiView
     * 16. Wizard
     * 17. TreeView
     * 18. SiteMapPath
     * 
     * BUtton: It is used to perform some action when user clicks on it.
     * Button has following properties:
     * 1. ID: It is used to identify the button control.
     * 2. Text: It is used to set the text on the button.
     * 3. OnClick: It is used to set the event handler for the button click event.
     * 4. CssClass: It is used to set the CSS class for the button.
     * 5. Enabled: It is used to enable or disable the button.
     * 6. Visible: It is used to show or hide the button.
     * 7. ToolTip: It is used to set the tooltip for the button.
     * 8. CausesValidation: It is used to set whether the button causes validation or not.
     * 
     * Event Handling:
     * 1. Event: It is an action that occurs when the user interacts with the control.
     * 2. Event Handler: It is a method that is executed when the event occurs.
     * Button Click Event: It occurs when the user clicks on the button.
     * To handle the button click event, we need to create an event handler method and set the OnClick property of the button to the name of the event handler method.
     * 3. The event handler method should have the following signature:
     *   protected void btnSubmit_Click(object sender, EventArgs e)
     *   {
     *   // Code to be executed when the button is clicked
     *   }
     *   4. In the event handler method, we can write the code to be executed when the button is clicked.
     *   5. The sender parameter is the control that raised the event (in this case, the button).
     *   The e parameter contains the event data.
     *   
     * 
     * Label: It is used to display some text on the web page.
     * Label has following properties:
     * 1. ID: It is used to identify the label control.
     * 2. Text: It is used to set the text on the label.
     * 3. CssClass: It is used to set the CSS class for the label.
     * 4. Enabled: It is used to enable or disable the label.
     * 5. Visible: It is used to show or hide the label.
     * 6. ToolTip: It is used to set the tooltip for the label.
     * 7. ForeColor: It is used to set the foreground color of the label.
     * 8. BackColor: It is used to set the background color of the label.
     * 
     * TextBox: It is used to get input from the user.
     * TextBox has following properties:
     * 1. ID: It is used to identify the textbox control.
     * 2. Text: It is used to set or get the text from the textbox.
     * 3. CssClass: It is used to set the CSS class for the textbox.
     * 4. Enabled: It is used to enable or disable the textbox.
     * 5. Visible: It is used to show or hide the textbox.
     * 6. ToolTip: It is used to set the tooltip for the textbox.
     * 7. TextMode: It is used to set the mode of the textbox (SingleLine, MultiLine, Password).
     * 
     * CheckBox: It is used to get a boolean input from the user.
     * CheckBox has following properties:
     * 1. ID: It is used to identify the checkbox control.
     * 2. Text: It is used to set the text on the checkbox.
     * 3. CssClass: It is used to set the CSS class for the checkbox.
     * 4. Enabled: It is used to enable or disable the checkbox.
     * 5. Visible: It is used to show or hide the checkbox.
     * 6. ToolTip: It is used to set the tooltip for the checkbox.
     * 7. Checked: It is used to get or set the checked state of the checkbox.
     * 8. AutoPostBack: It is used to set whether the checkbox causes a postback or not.
     * 
     * RadioButton: It is used to get a boolean input from the user.
     * RadioButton has following properties:
     * 1. ID: It is used to identify the radiobutton control.
     * 2. Text: It is used to set the text on the radiobutton.
     * 3. CssClass: It is used to set the CSS class for the radiobutton.
     * 4. Enabled: It is used to enable or disable the radiobutton.
     * 5. Visible: It is used to show or hide the radiobutton.
     * 6. ToolTip: It is used to set the tooltip for the radiobutton.
     * 7. Checked: It is used to get or set the checked state of the radiobutton.
     * 
     * 
     * 
     * 
     */
    public partial class Controls : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblUFirst.Text ="Your name is "+ txtFirst.Text;
            lblUCourse.Text = "Your selected Course is "+txtSecond.Text;
        }
    }
}