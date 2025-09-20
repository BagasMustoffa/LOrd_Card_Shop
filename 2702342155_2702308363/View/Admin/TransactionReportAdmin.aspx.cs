using _2702342155_2702308363.Dataset;
using _2702342155_2702308363.Model;
using _2702342155_2702308363.Report;
using _2702342155_2702308363.Handler;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TransactionHandler = _2702342155_2702308363.Handler.TransactionHandler;

namespace _2702342155_2702308363.View.Admin
{
    public partial class TransactionReportAdmin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CrystalReport1 report = new CrystalReport1();
            CrystalReportViewer1.ReportSource = report;
            DataSet1 data = getData(TransactionHandler.GetTransactionList());
            report.SetDataSource(data);
        }

        private DataSet1 getData(List<TransactionHeader> Tran)
        {
            DataSet1 data = new DataSet1();
            var headertable = data.TransactionHeader;
            var detailtable = data.TransactionDetail;

            foreach (TransactionHeader t in Tran)
            {
                var hrow = headertable.NewRow();
                hrow["TransactionId"] = t.TransactionId;
                hrow["TransactionDate"] = t.TransactionDate;
                hrow["CustomerId"] = t.CustomerId;
                hrow["Status"] = t.Status;
                headertable.Rows.Add(hrow);

                foreach (TransactionDetail d in t.TransactionDetails)
                {
                    var drow = detailtable.NewRow();
                    drow["TransactionId"] = d.TransactionId;
                    drow["CardId"] = d.CardId;
                    drow["Quantity"] = d.Quantity;
                    detailtable.Rows.Add(drow);
                }
            }
            return data;
        }
        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/AdminHome.aspx?ID=" + Id);
        }
    }
}