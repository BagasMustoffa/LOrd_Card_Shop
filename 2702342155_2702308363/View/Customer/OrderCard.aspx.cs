using _2702342155_2702308363.Factory;
using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Customer
{
    public partial class OrderCard : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();
        protected void Page_Load(object sender, EventArgs e)
        {
            List<CardView> cardViews = db.Cards.ToList().Select(card => new CardView
            {
                CardId = card.CardId,
                CardName = card.CardName,
                CardPrice = card.CardPrice,
                CardDesc = card.CardDesc,
                CardType = card.CardType,
                isFoil = (card.isFoil != null && card.isFoil[0] == 1) ? "Yes" : "No"
            }).ToList();

            OrderCardGridView.DataSource = cardViews;
            OrderCardGridView.DataBind();
        }

        protected void ErrorLabel(String error)
        {
            ErrorLbl.Text = error;
            ErrorLbl.ForeColor = System.Drawing.Color.Red;
        }

        protected int generateId()
        {
            int newCartId = 0;

            int lastId = (from cart in db.Carts select cart.CartId).ToList().LastOrDefault();

            if (lastId == null) newCartId = 1;
            else newCartId = lastId + 1;

            return newCartId;
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Customer/CustomerHome.aspx?ID=" + Id);
        }

        protected void CheckCardBtn_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(CardIdTxb.Text);
            Card card = db.Cards.Find(id);

            if (id <= 0)
            {
                ErrorLabel("Please Input A Valid Card To Order.");
            }
            else
            {
                CardId_Lbl.Text = card.CardId.ToString();
                CardName_Lbl.Text = card.CardName;
                CardPrice_Lbl.Text = card.CardPrice.ToString();
                CardDesc_Lbl.Text = card.CardDesc;
                CardType_Lbl.Text = card.CardType;
                if (card.isFoil != null && card.isFoil[0] == 1)
                {
                    CardFoil_Lbl.Text = "Yes";
                }
                else
                {
                    CardFoil_Lbl.Text = "No";
                }
            }
        }

        protected void OrderCardBtn_Click(object sender, EventArgs e)
        {
            int cartId = generateId();
            int cardId = Convert.ToInt32(CardId_Lbl.Text);
            int userId = Convert.ToInt32(Request["ID"]);
            int quantity = Convert.ToInt32(QuantityTxb.Text);

            if (quantity <= 0)
            {
                ErrorLabel("Order Must Be Greater Than 0.");
            }
            else
            {
                // tidak bisa menggunakan Cart cart = new Cart(); karena error
                var cart = CartsFactory.Create(cartId, cardId, userId, quantity);
                db.Carts.Add(cart);
                db.SaveChanges();
                SuccessLbl.Text = "Order Card No. " + cardId + " Success!";
                SuccessLbl.ForeColor = System.Drawing.Color.Green;
            }
        }
    }
}