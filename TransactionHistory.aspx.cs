using System;
using System.Data;
using System.Data.SqlClient;

public partial class TransactionHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null)
            Response.Redirect("Login.aspx");

        if (!IsPostBack)
            LoadHistory("All");
    }

    protected void ddlFilter_Changed(object sender, EventArgs e)
    {
        LoadHistory(ddlFilter.SelectedValue);
    }

    private void LoadHistory(string filter)
    {
        string user = Session["user"].ToString();

        // One row per transfer. The user sees it as "Sent" if they are the sender,
        // or "Received" if they are the receiver. Deposit/Withdraw rows always
        // have SenderUsername = ReceiverUsername = the account owner.
        string sql = @"
            SELECT
                TransactionDate,
                TransactionType,
                Amount,
                SenderUsername,
                ReceiverUsername,
                Note,
                CASE
                    WHEN TransactionType IN ('Deposit','Withdraw') THEN TransactionType
                    WHEN SenderUsername   = @u                     THEN 'Sent'
                    ELSE                                                'Received'
                END AS DisplayType
            FROM Transactions
            WHERE SenderUsername = @u OR ReceiverUsername = @u";

        // Filter
        if (filter == "Sent")
            sql += " AND TransactionType = 'Transfer' AND SenderUsername = @u2";
        else if (filter == "Received")
            sql += " AND TransactionType = 'Transfer' AND ReceiverUsername = @u2";
        else if (filter == "Deposit")
            sql += " AND TransactionType = 'Deposit'";
        else if (filter == "Withdraw")
            sql += " AND TransactionType = 'Withdraw'";

        sql += " ORDER BY TransactionDate DESC";

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@u", user);

            if (filter == "Sent" || filter == "Received")
                cmd.Parameters.AddWithValue("@u2", user);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvHistory.DataSource = dt;
            gvHistory.DataBind();
        }
    }

    // Colour-coded badge using the computed DisplayType column
    protected string GetTypeBadge(string displayType)
    {
        string css;
        switch (displayType)
        {
            case "Deposit": css = "badge badge-deposit"; break;
            case "Withdraw": css = "badge badge-withdraw"; break;
            case "Sent": css = "badge badge-send"; break;
            case "Received": css = "badge badge-receive"; break;
            default: css = "badge"; break;
        }
        return string.Format("<span class=\"{0}\">{1}</span>", css, displayType);
    }

    // Green + for credits, red - for debits
    protected string GetAmountDisplay(string displayType, decimal amount)
    {
        bool isCredit = (displayType == "Deposit" || displayType == "Received");
        string css = isCredit ? "amount-credit" : "amount-debit";
        string sign = isCredit ? "+" : "-";
        return string.Format("<span class=\"{0}\">{1}P{2}</span>",
                             css, sign, amount.ToString("0.00"));
    }

    // Show the other party for transfers only
    protected string GetCounterpart(string displayType, string senderUsername, string receiverUsername)
    {
        switch (displayType)
        {
            case "Sent": return "To: " + receiverUsername;
            case "Received": return "From: " + senderUsername;
            default: return "—";
        }
    }
}