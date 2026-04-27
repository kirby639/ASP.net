using System;
using System.Data.SqlClient;

public partial class SendMoney : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null)
            Response.Redirect("Login.aspx");

        if (!IsPostBack)
            LoadBalance();
    }

    private void LoadBalance()
    {
        using (SqlConnection con = DB.GetCon())
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT Balance FROM Users WHERE Username=@u", con);
            cmd.Parameters.AddWithValue("@u", Session["user"]);
            decimal bal = Convert.ToDecimal(cmd.ExecuteScalar());
            lblBal.Text = bal.ToString("0.00");
        }
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        string senderUser = Session["user"].ToString();
        string recipientAcc = txtRecipient.Text.Trim();
        string note = txtNote.Text.Trim();

        decimal amt;
        if (!decimal.TryParse(txtAmount.Text, out amt) || amt < 100 || amt % 100 != 0)
        {
            lblMsg.ForeColor = System.Drawing.Color.Red;
            lblMsg.Text = "Invalid amount! Must be P100 or more, in multiples of P100.";
            return;
        }

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            // Look up recipient by AccountNo — also get their Username for logging
            SqlCommand checkRec = new SqlCommand(
                "SELECT Username FROM Users WHERE AccountNo=@acc", con);
            checkRec.Parameters.AddWithValue("@acc", recipientAcc);
            object recObj = checkRec.ExecuteScalar();

            if (recObj == null)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Account number not found.";
                return;
            }

            string recipientUser = recObj.ToString();

            // Cannot send to yourself
            if (recipientUser.Equals(senderUser, StringComparison.OrdinalIgnoreCase))
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "You cannot send money to your own account.";
                return;
            }

            // Check sender balance
            SqlCommand getBal = new SqlCommand(
                "SELECT Balance FROM Users WHERE Username=@u", con);
            getBal.Parameters.AddWithValue("@u", senderUser);
            decimal senderBal = Convert.ToDecimal(getBal.ExecuteScalar());

            if (amt > senderBal)
            {
                lblMsg.ForeColor = System.Drawing.Color.Red;
                lblMsg.Text = "Insufficient funds.";
                return;
            }

            // Deduct from sender
            SqlCommand deduct = new SqlCommand(
                "UPDATE Users SET Balance = Balance - @a WHERE Username=@u", con);
            deduct.Parameters.AddWithValue("@a", amt);
            deduct.Parameters.AddWithValue("@u", senderUser);
            deduct.ExecuteNonQuery();

            // Add to recipient
            SqlCommand credit = new SqlCommand(
                "UPDATE Users SET Balance = Balance + @a WHERE Username=@u", con);
            credit.Parameters.AddWithValue("@a", amt);
            credit.Parameters.AddWithValue("@u", recipientUser);
            credit.ExecuteNonQuery();

            // Insert ONE transaction row — type Transfer
            string logNote = string.IsNullOrEmpty(note) ? "Money Transfer" : note;
            SqlCommand log = new SqlCommand(
                "INSERT INTO Transactions (SenderUsername, ReceiverUsername, Amount, TransactionType, Note, TransactionDate) " +
                "VALUES (@s, @r, @a, 'Transfer', @n, GETDATE())", con);
            log.Parameters.AddWithValue("@s", senderUser);
            log.Parameters.AddWithValue("@r", recipientUser);
            log.Parameters.AddWithValue("@a", amt);
            log.Parameters.AddWithValue("@n", logNote);
            log.ExecuteNonQuery();

            lblMsg.ForeColor = System.Drawing.Color.FromArgb(0, 212, 180);
            lblMsg.Text = "Sent successfully to account " + recipientAcc + "!";

            LoadBalance();
            txtRecipient.Text = "";
            txtAmount.Text = "";
            txtNote.Text = "";
        }
    }
}