using System;
using System.Data.SqlClient;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Redirect to dashboard if mana ka naka login
        if (Session["user"] != null)
            Response.Redirect("Dashboard.aspx");
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            // Check niya imo username and password if naa ba sa table then if naa mo continue siya sa dashboard
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", con);

            cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
            cmd.Parameters.AddWithValue("@p", txtPass.Text);

            // check if nay multiple entry 
            int result = (int)cmd.ExecuteScalar();

            //if isa ra then continue
            if (result == 1)
            {
                Session["user"] = txtUser.Text.Trim();
                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMsg.Text = "Invalid username or password.";
            }
        }
    }
}
