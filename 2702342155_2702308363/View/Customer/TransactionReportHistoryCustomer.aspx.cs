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
    public partial class TransactionReportHistoryCustomer : System.Web.UI.Page
    {
        public List<TransactionHeader> transaction = new List<TransactionHeader>();
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Request["ID"]);
            TransactionHeaderRepository repo = new TransactionHeaderRepository();
            transaction = repo.getTransactionCustomer(id);
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/CustomerHome.aspx?ID=" + Id);
        }
    }
}