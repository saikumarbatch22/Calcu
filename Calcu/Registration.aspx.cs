using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Calcu
{
    public partial class Registration : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /*
             * Compare validator is used to compare the value of two input controls.
             * It is used to ensure that the value of the input control matches a specified value.
             * Properties:
             * ControlToValidate: The ID of the input control to validate.
             * ControlToCompare: The ID of the input control to compare with.
             * Operator: The comparison operator to use (Equal, NotEqual, GreaterThan, LessThan, GreaterThanEqual, LessThanEqual).
             * Type: The data type of the input control (String, Integer, Double, Date).
             * ErrorMessage: The error message to display if the validation fails.
             * IsValid: A boolean value that indicates whether the validation succeeded or failed.
             * 
             * RegularExpressionValidator: It is used to ensure that the value of the input control matches a specified regular expression.
             * It is used to validate the format of the input control.
             * Properties:
             * ControlToValidate: The ID of the input control to validate.
             * ValidationExpression: The regular expression to match the input control value.
             * ErrorMessage: The error message to display if the validation fails.
             * IsValid: A boolean value that indicates whether the validation succeeded or failed.
             * 
             * 
             * RangeValidator: It is used to ensure that the value of the input control is within a specified range.
             * Properties:
             * ControlToValidate: The ID of the input control to validate.
             * MinimumValue: The minimum value allowed for the input control.
             * MaximumValue: The maximum value allowed for the input control.
             * Type: The data type of the input control (String, Integer, Double, Date).
             * ErrorMessage: The error message to display if the validation fails.
             * IsValid: A boolean value that indicates whether the validation succeeded or failed.
             * 
             * Custom Validator: It is used to create a custom validation logic.
             * Custom validation logic is implemented in the server-side code.
             * Properties:
             * ControlToValidate: The ID of the input control to validate.
             * ErrorMessage: The error message to display if the validation fails.
             * IsValid: A boolean value that indicates whether the validation succeeded or failed.
             * ServerValidate: The event handler that contains the custom validation logic.
             * 
             * Event Handling:
             * The btnSubmit_Click event handler is executed when the user clicks the submit button.
             * example:
             * CustomValidator1.ServerValidate += new ServerValidateEventHandler(CustomValidator1_ServerValidate);
             * 
             * 
             */
        }
    }
}