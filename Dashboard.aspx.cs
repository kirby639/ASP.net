using System;
using System.Data.SqlClient;

public partial class Dashboard : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // redirect sa login page if wala paka naka login
        if (Session["user"] == null)
            Response.Redirect("Login.aspx");

        // connection para sa database
        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            // checking niya ang username sa Users table
            SqlCommand cmd = new SqlCommand(
            "SELECT * FROM Users WHERE Username=@u", con);

            cmd.Parameters.AddWithValue("@u", Session["user"]);

            // database table reader. basahon niya ang rows sa kana na username
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                lblName.Text = dr["FullName"].ToString();
                lblAcc.Text = dr["AccountNo"].ToString();
                lblDate.Text = Convert.ToDateTime(dr["DateRegistered"]).ToShortDateString();
                lblBal.Text = "₱" + dr["Balance"].ToString();
            }
        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Response.Redirect("Login.aspx");
    }
}
