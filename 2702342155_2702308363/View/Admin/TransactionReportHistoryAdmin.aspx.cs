using _2702342155_2702308363.Model;
using _2702342155_2702308363.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Admin
{
    public partial class TransactionReportHistoryAdmin : System.Web.UI.Page
    {
        public List<TransactionHeader> transaction = new List<TransactionHeader>();
        protected void Page_Load(object sender, EventArgs e)
        {
            TransactionHeaderRepository repo = new TransactionHeaderRepository();
            transaction = repo.getTransactionAdmin();
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/AdminHome.aspx?ID=" + Id);
        }
    }
}