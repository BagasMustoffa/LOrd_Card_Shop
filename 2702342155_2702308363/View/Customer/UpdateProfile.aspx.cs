using _2702342155_2702308363.Controller;
using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Customer
{
    public partial class UpdateProfile : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ErrorLabel(String error)
        {
            ErrorLbl.Text = error;
            ErrorLbl.ForeColor = System.Drawing.Color.Red;
        }

        protected void UpdateProfileBtn_Click(object sender, EventArgs e)
        {
            int newUserId = Convert.ToInt32(Request["ID"]);
            String newUsername = UsernameTxb.Text.ToString();
            String newEmail = EmailTxb.Text.ToString();
            String oldPassword = OldPasswordTxb.Text.ToString();
            String previousPassword = (from x in db.Users where x.UserId == newUserId select x.UserPassword).FirstOrDefault();
            String newPassword = NewPasswordTxb.Text.ToString();
            String confirmPassword = ConfirmPasswordTxb.Text.ToString();
            DateTime DOB = DOBCalendar.SelectedDate;

            if (!RegisterVerify.ValidationUsername(newUsername))
            {
                ErrorLabel("Username Lenght Must Be Between 5 And 30 And Alphabet With Space Only.");
            }
            else if (!RegisterVerify.ValidationEmail(newEmail))
            {
                ErrorLabel("Email must contain ‘@’.");
            }
            else if (oldPassword != previousPassword)
            {
                ErrorLabel("Incorrect Old Password");
            }
            else if (!RegisterVerify.ValidationPassword(newPassword))
            {
                ErrorLabel("New Password Length Must Be At Least 8 Characters And Alphanumeric.");
            }
            else if (newPassword != confirmPassword)
            {
                ErrorLabel("Confirm Password Must Same As New Password");
            }
            else if (!MaleRadioBtn.Checked && !FemaleRadioBtn.Checked)
            {
                ErrorLabel("Gender Must be chosen.");
            }
            else if (DOB == null)
            {
                ErrorLabel("Date Of Birth Must be chosen.");
            }
            else
            {
                User newUser = db.Users.Find(newUserId);
                newUser.UserId = newUserId;
                newUser.UserName = newUsername;
                newUser.UserEmail = newEmail;
                newUser.UserPassword = newPassword;
                newUser.UserDOB = DOB;
                newUser.UserRole = "Customer";
                if (MaleRadioBtn.Checked)
                {
                    newUser.UserGender = "Male";
                }
                else if (FemaleRadioBtn.Checked)
                {
                    newUser.UserGender = "Female";
                }

                db.SaveChanges();

                Response.Redirect("~/View/Customer/Profile.aspx?ID=" + newUserId);
            }
        }
    }
}