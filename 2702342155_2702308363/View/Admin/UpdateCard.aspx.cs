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
    public partial class UpdateCard : System.Web.UI.Page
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

        protected void UpdateCardBtn_Click(object sender, EventArgs e)
        {
            int newCardId = Convert.ToInt32(Request["ID"]);
            String newCardName = CardNameTxb.Text.ToString();
            int newCardPrice = Convert.ToInt32(CardPriceTxb.Text.ToString());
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
                Card updateCard = db.Cards.Find(newCardId);
                updateCard.CardName = newCardName;
                updateCard.CardPrice = newCardPrice;
                updateCard.CardDesc = newCardDesc;
                updateCard.CardType = newCardType;
                updateCard.isFoil = foilBytes;

                db.SaveChanges();
                Response.Redirect("~/View/Admin/ManageCard.aspx");
            }
        }
    }
}