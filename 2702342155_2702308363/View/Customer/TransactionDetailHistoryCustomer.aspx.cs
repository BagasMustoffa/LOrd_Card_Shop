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
    public partial class TransactionDetailHistoryCustomer : System.Web.UI.Page
    {
        public TransactionHeader Tran = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            TransactionDetailRepository repo = new TransactionDetailRepository();
            int id = Convert.ToInt32(Request.QueryString["id"]);
            Tran = repo.findById(id);

            if (id <= 0 || Tran == null)
            {
                Response.Redirect("~/View/Customer/TransactionReportHistoryCustomer.aspx");
            }
        }
    }
}