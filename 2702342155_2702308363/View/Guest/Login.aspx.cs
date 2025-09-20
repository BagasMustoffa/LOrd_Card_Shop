using _2702342155_2702308363.Controller;
using _2702342155_2702308363.Handler;
using _2702342155_2702308363.Model;
using _2702342155_2702308363.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Guest
{
    public partial class Login : System.Web.UI.Page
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

        protected void LoginBtn_Click(object sender, EventArgs e)
        {
            String Username = UsernameTxb.Text.ToString();
            String Password = PasswordTxb.Text.ToString();
            bool isRemember = RememberMeChkbx.Checked;

            User user = LoginRepository.getUser(Username, Password);
            String role = RoleRepository.getUser(Username, Password);

            String Login = LoginValidation.validation(user);
            String Role = RoleValidation.validation(role);
            String UsernamePassword = LoginVerify.checkUsername(Username, Password);
            int Id = IdRepository.getId(Username, Password);

            if (UsernamePassword == "False")
            {
                ErrorLabel("Username And Password Must Be Filled.");
            }
            else if (Login == "False")
            {
                ErrorLabel("Incorrect Username Or Password.");
            }
            else
            {
                if (isRemember)
                {
                    String id = Convert.ToString(user.UserId);
                    HttpCookie cookie = new HttpCookie("user_cookie");
                    cookie.Value = id;
                    cookie.Expires = DateTime.Now.AddHours(3);
                    Response.Cookies.Add(cookie);
                }

                if (Application["count_user"] == null)
                {
                    Application["count_user"] = 1;
                }
                else
                {
                    Application["count_user"] = ((int)Application["count_user"]) + 1;
                }

                if (Role == "True")
                {
                    Session["user"] = "Admin";
                    Response.Redirect("~/View/Admin/AdminHome.aspx?ID=" + Id);
                }
                else if (Role == "False")
                {
                    Session["user"] = "Customer";
                    Response.Redirect("~/View/Customer/CustomerHome.aspx?ID=" + Id);
                }
            }
        }
    }
}