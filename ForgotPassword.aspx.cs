using System;
using System.Data.SqlClient;

public partial class ForgotPassword : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // If already logged in, go to dashboard
        if (Session["user"] != null)
            Response.Redirect("Dashboard.aspx");
    }

    // Step 1: verify username + email
    protected void btnVerify_Click(object sender, EventArgs e)
    {
        string username = txtUser.Text.Trim();
        string email = txtEmail.Text.Trim();

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Username=@u AND Email=@e", con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@e", email);

            int found = (int)cmd.ExecuteScalar();

            if (found == 1)
            {
                // Store verified username in session so Step 2 knows who to update
                Session["reset_user"] = username;

                // Hide Step 1, show Step 2
                pnlStep1.Visible = false;
                pnlStep2.Visible = true;
            }
            else
            {
                lblStep1Msg.Text = "No account found with that username and email combination.";
            }
        }
    }

    // Step 2: save the new password
    protected void btnReset_Click(object sender, EventArgs e)
    {
        // Guard: session must still hold the verified username
        if (Session["reset_user"] == null)
        {
            lblStep2Msg.ForeColor = System.Drawing.Color.Red;
            lblStep2Msg.Text = "Session expired. Please start over.";
            pnlStep1.Visible = true;
            pnlStep2.Visible = false;
            return;
        }

        string username = Session["reset_user"].ToString();
        string newPassword = txtNewPass.Text;

        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Password=@p WHERE Username=@u", con);
            cmd.Parameters.AddWithValue("@p", newPassword);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.ExecuteNonQuery();
        }

        // Clear the reset session key
        Session.Remove("reset_user");

        lblStep2Msg.ForeColor = System.Drawing.Color.Green;
        lblStep2Msg.Text = "Password reset successfully! You can now log in.";
        btnReset.Enabled = false;
    }
}