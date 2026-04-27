using System;
using System.Data.SqlClient;

public partial class Withdraw : System.Web.UI.Page
{
    decimal bal = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null)
            Response.Redirect("Login.aspx");

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT Balance FROM Users WHERE Username=@u", con);
            cmd.Parameters.AddWithValue("@u", Session["user"]);
            bal = Convert.ToDecimal(cmd.ExecuteScalar());

            lblBal.Text = "₱" + bal.ToString("0.00");
        }
    }

    protected void btnWithdraw_Click(object sender, EventArgs e)
    {
        decimal amt;
        if (!decimal.TryParse(txtAmount.Text, out amt))
        {
            lblMsg.Text = "Invalid amount!";
            return;
        }

        if (amt < 100 || amt > 2000 || amt % 100 != 0)
        {
            lblMsg.Text = "Invalid amount! Must be ₱100–₱2,000 in multiples of ₱100.";
            return;
        }

        if (amt > bal)
        {
            lblMsg.Text = "Insufficient funds!";
            return;
        }

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            // Update balance
            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Balance = Balance - @a WHERE Username=@u", con);
            cmd.Parameters.AddWithValue("@a", amt);
            cmd.Parameters.AddWithValue("@u", Session["user"]);
            cmd.ExecuteNonQuery();

            // Log transaction
            SqlCommand log = new SqlCommand(
                @"INSERT INTO Transactions (SenderUsername, ReceiverUsername, Amount, TransactionType, Note, TransactionDate)
                  VALUES (@s, @r, @a, 'Withdraw', 'Cash Withdrawal', GETDATE())", con);
            log.Parameters.AddWithValue("@s", Session["user"]);
            log.Parameters.AddWithValue("@r", Session["user"]);
            log.Parameters.AddWithValue("@a", amt);
            log.ExecuteNonQuery();

            lblMsg.Text = "Withdraw Successful!";
        }
    }
}
