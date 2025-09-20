using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Customer
{
    public partial class Profile : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            String username = (from x in db.Users where x.UserId.Equals(Id) select x.UserName).FirstOrDefault();
            String email = (from x in db.Users where x.UserId.Equals(Id) select x.UserEmail).FirstOrDefault();
            String password = (from x in db.Users where x.UserId.Equals(Id) select x.UserPassword).FirstOrDefault();
            String gender = (from x in db.Users where x.UserId.Equals(Id) select x.UserGender).FirstOrDefault();
            String DOB = (from x in db.Users where x.UserId.Equals(Id) select x.UserDOB).FirstOrDefault().ToString("dd-MM-yyyy");

            User_UsernameLbl.Text = username;
            User_UserEmailLbl.Text = email;
            User_UserPasswordLbl.Text = password;
            User_UserGenderLbl.Text = gender;
            User_UserDOBLbl.Text = DOB;
        }

        protected void UpdateProfileBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/UpdateProfile.aspx?ID=" + Id);
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/CustomerHome.aspx?ID=" + Id);
        }
    }
}