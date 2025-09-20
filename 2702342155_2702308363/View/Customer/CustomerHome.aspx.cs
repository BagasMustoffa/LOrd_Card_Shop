using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Customer
{
    public partial class CustomerHome : System.Web.UI.Page
    {
        private Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            if (Session["user"] == null && Request.Cookies["user_cookie"] == null)
            {
                Response.Redirect("~/View/Guest/Login.aspx");
            }

            WelcomeLbl.Text = "Welcome, Customer " + (from x in db.Users where x.UserId.Equals(Id) select x.UserName).FirstOrDefault() + "!!!";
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

        protected void ProfileBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            if (Id == 0)
            {
                Response.Redirect("~/View/Customer/LoginProfile.aspx?ID=" + Id);
            }
            else
            {
                Response.Redirect("~/View/Customer/Profile.aspx?ID=" + Id);
            }
        }

        protected void TransactionHistoryBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/TransactionReportHistoryCustomer.aspx?ID=" + Id);
        }

        protected void OrderCardBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/OrderCard.aspx?ID=" + Id);
        }

        protected void CardBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/Cart.aspx?ID=" + Id);
        }
    }
}