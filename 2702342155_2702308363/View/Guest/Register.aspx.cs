using _2702342155_2702308363.Controller;
using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Guest
{
    public partial class Register : System.Web.UI.Page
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

        protected int generateId()
        {
            int newUserId = 0;

            int lastId = (from user in db.Users select user.UserId).ToList().LastOrDefault();

            if (lastId == null) newUserId = 1;
            else newUserId = lastId + 1;

            return newUserId;
        }

        protected void RegisterBtn_Click(object sender, EventArgs e)
        {
            int Id = generateId();
            String Username = UsernameTxb.Text.ToString();
            String Email = EmailTxb.Text.ToString();
            String Password = PasswordTxb.Text.ToString();
            String ConfirmPassword = ConfirmPasswordTxb.Text.ToString();
            DateTime DOB = DOBCalendar.SelectedDate;
            String Role = RoleDdl.Text.ToString();

            if (!RegisterVerify.ValidationUsername(Username))
            {
                ErrorLabel("Username Lenght Must Be Between 5 And 30 And Alphabet With Space Only.");
            }
            else if (!RegisterVerify.ValidationEmail(Email))
            {
                ErrorLabel("Email must contain ‘@’.");
            }
            else if (!RegisterVerify.ValidationPassword(Password))
            {
                ErrorLabel("Password Length Must Be At Least 8 Characters And Alphanumeric.");
            }
            else if (ConfirmPassword != Password)
            {
                ErrorLabel("Confirm Password Must Same As Password");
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
                User newUser = new User();
                newUser.UserId = Id;
                newUser.UserName = Username;
                newUser.UserEmail = Email;
                newUser.UserPassword = Password;
                newUser.UserDOB = DOB;
                newUser.UserRole = Role;
                if (MaleRadioBtn.Checked)
                {
                    newUser.UserGender = "Male";
                }
                else if (FemaleRadioBtn.Checked)
                {
                    newUser.UserGender = "Female";
                }

                db.Users.Add(newUser);
                db.SaveChanges();

                Response.Redirect("~/View/Guest/Login.aspx");
            }
        }
    }
}