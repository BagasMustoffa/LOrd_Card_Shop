using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Admin
{
    public partial class UpdateUnhandledOrder : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            int newTranId = Convert.ToInt32(Request["ID"]);
            TransactionHeader updateOrder = db.TransactionHeaders.Find(newTranId);
            TransactionId_Lbl.Text = updateOrder.TransactionId.ToString();
            TransactionDate_Lbl.Text = updateOrder.TransactionDate.ToString("MM/dd/yyyy");
            CustomerId_Lbl.Text = updateOrder.CustomerId.ToString();
        }

        protected void UpdateUnhandledBtn_Click(object sender, EventArgs e)
        {
            int newTranId = Convert.ToInt32(Request["ID"]);
            String newStatus = UpdateUnhandledDdl.Text.ToString();

            TransactionHeader updateOrder = db.TransactionHeaders.Find(newTranId);
            updateOrder.Status = newStatus;
            db.SaveChanges();
            Response.Redirect("~/View/Admin/ViewUnhandledOrder.aspx");
        }
    }
}