using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class PageLifeCycleEvents : System.Web.UI.Page
    {
        /*
         * pREINTIT: It is the first event that is raised when the page is requested.
         * 
         */
        protected void Page_PreInit(object sender, EventArgs e)
        {
            lblmesg.Text = "Page Pre Init Event is Called";
            //lblmesg.ForeColor = System.Drawing.Color.Red;

        }
        // INIT: It is the second event that is raised when the page is requested.
        protected void Page_Init(object sender, EventArgs e)
        {
            lblmesg.Text += "<br/>Page Init Event is Called";
        }
        // INITCOMPLETE: It is the third event that is raised when the page is requested.
        protected void Page_InitComplete(object sender, EventArgs e)
        {
            lblmesg.Text += "<br/>Page Init Complete Event is Called";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            lblmesg.Text += "<br/>Page Load Event is Called";

            /*
             * Page life cycle events are the events that are raised during the life cycle of a page.
             * The following are the page life cycle events:
             * 1. PreInit: It is the first event that is raised when the page is requested. 
             * It is used to set the master page and theme of the page.
             * 2. Init: It is the second event that is raised when the page is requested.
             * It is used to initialize the controls on the page.
             * 3. InitComplete: It is the third event that is raised when the page is requested.
             * It is used to perform any additional initialization of the controls on the page.
             * 4. PreLoad: It is the fourth event that is raised when the page is requested. 
             * It is used to perform any processing before the page is loaded.
             * 5. Load: It is the fifth event that is raised when the page is requested. 
             * It is used to load the controls on the page.
             * 6. Control events: It is the sixth event that is raised when the page is requested. 
             * It is used to handle the events of the controls on the page.
             * 7. LoadComplete: It is the seventh event that is raised when the page is requested.
             * It is used to perform any additional processing after the page is loaded.
             * 8. PreRender: It is the eighth event that is raised when the page is requested.
             * It is used to perform any processing before the page is rendered.
             * 
             * BUtton Click Event: It occurs when the user clicks on the button.
             * To handle the button click event, we need to create an event handler method and set the OnClick property of 
             * the button to the name of the event handler method.
             * 
             * TextBox TextChanged Event: It occurs when the text in the textbox is changed.
             * 
             * CheckBox CheckedChanged Event: It occurs when the checkbox is checked or unchecked.
             * 
             * DropDownList SelectedIndexChanged Event: It occurs when the selected item in the dropdown list is changed.
             * 
             * RadioButton CheckedChanged Event: It occurs when the radio button is checked or unchecked.
             */

        }

        protected void btnClick_Click(object sender, EventArgs e)
        {
            lblmesg.Text += "<br/>Button Click Event is Called";
            lblmesg.ForeColor = System.Drawing.Color.Red;
        }
    }
}