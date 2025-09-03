using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class CustomValidator : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
        {
            // Custom validation logic
            // For example, check if the input value length is at least 5 characters
            //args.Value contains the value of the input control to validate
            //length of args.Value should be at least 5 characters
            //args.IsValid should be set to true if the validation succeeds, otherwise false
            if (args.Value.Length >= 5)
            {
                args.IsValid = true; // Validation succeeded
            }
            else
            {
                args.IsValid = false; // Validation failed
            }
        }
    }
}