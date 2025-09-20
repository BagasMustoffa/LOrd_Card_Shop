using _2702342155_2702308363.Factory;
using _2702342155_2702308363.Model;
using _2702342155_2702308363.View.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Customer
{
    public partial class Cart : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(Request["ID"]);

            List<CartView> cartViews = (from x in db.Carts where x.UserId.Equals(id) select x).ToList().Select(cart => new CartView
            {
                CartId = cart.CartId,
                CardId = cart.CardId,
                UserId = cart.UserId,
                Quantity = cart.Quantity,

            }).ToList();

            CartGridView.DataSource = cartViews;
            CartGridView.DataBind();
        }

        protected int generateTranH_Id()
        {
            int newTransactionId = 0;

            int lastId = (from Tran in db.TransactionHeaders select Tran.TransactionId).ToList().LastOrDefault();

            if (lastId == null) newTransactionId = 1;
            else newTransactionId = lastId + 1;

            return newTransactionId;
        }

        protected int generateTranD_Id()
        {
            int newTransactionId = 0;

            int lastId = (from Tran in db.TransactionDetails select Tran.TransactionId).ToList().LastOrDefault();

            if (lastId == null) newTransactionId = 1;
            else newTransactionId = lastId + 1;

            return newTransactionId;
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/CustomerHome.aspx?ID=" + Id);
        }

        protected void CartGridView_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            GridViewRow row = CartGridView.Rows[e.NewSelectedIndex];
            int Id = Convert.ToInt32(Request["ID"]);
            int id = Convert.ToInt32(row.Cells[0].Text.ToString());

            TransactionHeader TranH = new TransactionHeader();

            TranH.TransactionId = generateTranH_Id();
            TranH.TransactionDate = DateTime.Now;
            TranH.CustomerId = Id;
            TranH.Status = "Belum Diurus";

            // tidak bisa menggunakan Cart cart = db.Carts.Find(Id); karena error
            var cart = (from x in db.Carts where x.CartId.Equals(id) select x).FirstOrDefault();

            db.Carts.Remove(cart);
            db.TransactionHeaders.Add(TranH);
            db.SaveChanges();
            Response.Redirect("~/View/Customer/Cart.aspx?ID=" + Id);
        }

        protected void ClearCartBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            var cart = (from x in db.Carts where x.UserId.Equals(Id) select x).LastOrDefault();

            db.Carts.Remove(cart);
            db.SaveChanges();
            Response.Redirect("~/View/Customer/Cart.aspx?ID=" + Id);
        }

    }
}