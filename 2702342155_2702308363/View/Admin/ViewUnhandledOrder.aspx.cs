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
    public partial class ViewUnhandledOrder : System.Web.UI.Page
    {
        public List<TransactionHeader> unhandledOrder = new List<TransactionHeader>();

        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            TransactionHeaderRepository repo = new TransactionHeaderRepository();
            unhandledOrder = repo.getUnhandledOrder();

            UnhandledOrderGridView.DataSource = unhandledOrder;
            UnhandledOrderGridView.DataBind();
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/HandleOrder.aspx?ID=" + Id);
        }

        protected void UnhandledOrderGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewRow row = UnhandledOrderGridView.Rows[e.NewEditIndex];
            int Id = Convert.ToInt32(row.Cells[0].Text.ToString());
            Response.Redirect("~/View/Admin/UpdateUnhandledOrder.aspx?ID=" + Id);
        }
    }
}