using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Admin
{
    public partial class ManageCard : System.Web.UI.Page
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

            CardGridView.DataSource = cardViews;
            CardGridView.DataBind();
        }

        protected void GoToInsertCardBtn_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/View/Admin/InsertCard.aspx");
        }

        protected void CardGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewRow row = CardGridView.Rows[e.NewEditIndex];
            int Id = Convert.ToInt32(row.Cells[0].Text.ToString());
            Response.Redirect("~/View/Admin/UpdateCard.aspx?ID=" + Id);
        }

        protected void CardGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow row = CardGridView.Rows[e.RowIndex];
            int Id = Convert.ToInt32(row.Cells[0].Text.ToString());

            Card card = db.Cards.Find(Id);

            db.Cards.Remove(card);
            db.SaveChanges();

            Response.Redirect("~/View/Admin/ManageCard.aspx");
        }

        protected void BackBtn_Click(object sender, EventArgs e)
        {
            int Id = Convert.ToInt32(Request["ID"]);
            Response.Redirect("~/View/Admin/AdminHome.aspx?ID=" + Id);
        }
    }
}