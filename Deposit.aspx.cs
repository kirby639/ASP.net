using System;
using System.Data.SqlClient;

public partial class Deposit : System.Web.UI.Page
{
    protected void btnDeposit_Click(object sender, EventArgs e)
    {
        decimal amt;
        // if di number imo i input mo error
        if (!decimal.TryParse(txtAmount.Text, out amt))
        {
            lblMsg.Text = "Invalid amount!";
            return;
        }
        // Amount Required na i input nimo
        if (amt < 100 || amt > 2000 || amt % 100 != 0)
        {
            // error if not in hundreds ang pag input
            lblMsg.Text = "Invalid deposit amount! Must be ₱100–₱2,000 in multiples of ₱100.";
            return;
        }

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();
            // select ang balance based sa username nimo used for checking if ni exceed ba imong balance ig Deposit og 10,000
            SqlCommand getBal = new SqlCommand(
                "SELECT Balance FROM Users WHERE Username=@u", con);
            getBal.Parameters.AddWithValue("@u", Session["user"]);
            decimal bal = Convert.ToDecimal(getBal.ExecuteScalar());

            if (bal + amt > 10000)
            {
                lblMsg.Text = "Balance cannot exceed ₱10,000!";
                return;
            }

            // Update balance
            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Balance = Balance + @a WHERE Username=@u", con);
            cmd.Parameters.AddWithValue("@a", amt);
            cmd.Parameters.AddWithValue("@u", Session["user"]);
            cmd.ExecuteNonQuery();

            // Log transaction history
            SqlCommand log = new SqlCommand(
                @"INSERT INTO Transactions (SenderUsername, ReceiverUsername, Amount, TransactionType, Note, TransactionDate)
                  VALUES (@s, @r, @a, 'Deposit', 'Cash Deposit', GETDATE())", con);
            log.Parameters.AddWithValue("@s", Session["user"]);
            log.Parameters.AddWithValue("@r", Session["user"]);
            log.Parameters.AddWithValue("@a", amt);
            log.ExecuteNonQuery();

            lblMsg.Text = "Deposit Successful!";
        }
    }
}
