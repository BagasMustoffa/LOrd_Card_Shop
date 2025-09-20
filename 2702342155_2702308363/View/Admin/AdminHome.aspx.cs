using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Admin
{
    public partial class AdminHome : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            if (Session["user"] == null && Request.Cookies["user_cookie"] == null)
            {
                Response.Redirect("~/View/Guest/Login.aspx");
            }
            else
            {
                if (Application["count_user"] != null)
                {
                    UserLoggedInCountLbl.Text = Application["count_user"] + " User(s) Online";
                }

                var u = (from x in db.Users where x.UserRole.Equals("Customer") select x);
                foreach (var x in u)
                {
                    if (x.UserRole.Equals("Customer"))
                    {
                        UserListBox.Items.Add(x.UserName);
                    }
                }
            }

            WelcomeLbl.Text = "Welcome, Admin " + (from x in db.Users where x.UserId.Equals(Id) select x.UserName).FirstOrDefault() + "!!!";
        }

        protected void ManageCardBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/ManageCard.aspx?ID=" + Id);
        }

        protected void LogoutBtn_Click(object sender, EventArgs e)
        {
            string[] cookies = Request.Cookies.AllKeys;

            foreach (string cookie in cookies)
            {
                Response.Cookies[cookie].Expires = DateTime.Now.AddDays(-1);
            }

            Application["count_user"] = ((int)Application["count_user"]) - 1;
            Session.Remove("user");
            Response.Redirect("~/View/Guest/GuestHome.aspx");
        }

        protected void TransactionBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/TransactionReportAdmin.aspx?ID=" + Id);
        }

        protected void TransactionHistoryBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/TransactionReportHistoryAdmin.aspx?ID=" + Id);
        }

        protected void ProfileBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            if (Id == 0)
            {
                Response.Redirect("~/View/Admin/LoginProfile.aspx?ID=" + Id);
            }
            else
            {
                Response.Redirect("~/View/Admin/Profile.aspx?ID=" + Id);
            }
        }

        protected void HandleOrderBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/HandleOrder.aspx?ID=" + Id);
        }
    }
}