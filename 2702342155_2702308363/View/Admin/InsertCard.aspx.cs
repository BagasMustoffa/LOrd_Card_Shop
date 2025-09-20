using _2702342155_2702308363.Handler;
using _2702342155_2702308363.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace _2702342155_2702308363.View.Admin
{
    public partial class InsertCard : System.Web.UI.Page
    {
        Database1Entities db = new Database1Entities();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ErrorLabel(String error)
        {
            ErrorLbl.Text = error;
            ErrorLbl.ForeColor = System.Drawing.Color.Red;
        }

        protected int generateId()
        {
            int newCardId = 0;

            int lastId = (from card in db.Cards select card.CardId).ToList().LastOrDefault();

            if (lastId == null) newCardId = 1;
            else newCardId = lastId + 1;

            return newCardId;
        }

        protected void InsertCardBtn_Click(object sender, EventArgs e)
        {
            int newCardId = generateId();
            String newCardName = CardNameTxb.Text.ToString();
            int newCardPrice = Convert.ToInt32(CardPriceTxb.Text);
            String newCardDesc = CardDescTxb.Text.ToString();
            String newCardType = CardTypeDdl.Text.ToString();
            String newIsFoil = CardFoilDdl.Text.Trim().ToLower();
            byte[] foilBytes = new byte[1];

            if (newIsFoil == "yes")
            {
                foilBytes[0] = 1;
            }
            else if (newIsFoil == "no")
            {
                foilBytes[0] = 0;
            }

            if (!CardValidation.ValidationUsername(newCardName))
            {
                ErrorLabel("Username Lenght Must Be Between 5 And 30 And Alphabet With Space Only.");
            }
            else if (newCardPrice < 10000)
            {
                ErrorLabel("Price Must be greater or equal than 10000.");
            }
            else if (newCardDesc == "")
            {
                ErrorLabel("Description must not be empty.");
            }
            else
            {
                Card newCard = new Card();
                newCard.CardId = newCardId;
                newCard.CardName = newCardName;
                newCard.CardPrice = newCardPrice;
                newCard.CardDesc = newCardDesc;
                newCard.CardType = newCardType;
                newCard.isFoil = foilBytes;

                db.Cards.Add(newCard);
                db.SaveChanges();

                Response.Redirect("~/View/Admin/ManageCard.aspx");
            }
        }
    }
}