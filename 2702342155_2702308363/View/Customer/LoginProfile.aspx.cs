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

namespace _2702342155_2702308363.View.Customer
{
    public partial class LoginProfile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void LoginBtn_Click(object sender, EventArgs e)
        {
            String Username = UsernameTxb.Text.ToString();
            String Password = PasswordTxb.Text.ToString();

            User user = LoginRepository.getUser(Username, Password);
            String role = RoleRepository.getUser(Username, Password);

            String Login = LoginValidation.validation(user);
            String Role = RoleValidation.validation(role);
            String UsernamePassword = LoginVerify.checkUsername(Username, Password);
            int Id = IdRepository.getId(Username, Password);

            if (UsernamePassword == "False")
            {
                ErrorLbl.Text = "Username And Password Must Be Filled.";
                ErrorLbl.ForeColor = System.Drawing.Color.Red;
            }
            else if (Login == "False")
            {
                ErrorLbl.Text = "Incorrect Username Or Password.";
                ErrorLbl.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                if (Role == "False")
                {
                    Response.Redirect("~/View/Customer/Profile.aspx?ID=" + Id);
                }
            }
        }
    }
}