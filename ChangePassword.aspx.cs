using System;
using System.Data.SqlClient;

public partial class ChangePassword : System.Web.UI.Page
{
    protected void btnChange_Click(object sender, EventArgs e)
    {
        using (SqlConnection con = DB.GetCon())
        {
            con.Open();

            // Check or select niya ang username and password na imong gi access
            SqlCommand check = new SqlCommand(
            "SELECT COUNT(*) FROM Users WHERE Username=@u AND Password=@p", con);

            check.Parameters.AddWithValue("@u", Session["user"]);
            check.Parameters.AddWithValue("@p", txtOld.Text);

            // checking if kaisa pa nimo naka open ani
            int x = (int)check.ExecuteScalar();

            if (x == 1)
            {
                // sa pag change password nani

                // update niya ang password nimo based sa username nimo or credentials
                SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Password=@n WHERE Username=@u", con);

                cmd.Parameters.AddWithValue("@n", txtNew.Text);
                cmd.Parameters.AddWithValue("@u", Session["user"]);

                cmd.ExecuteNonQuery();

                lblMsg.Text = "Password Changed!";
            }
            else
            {
                lblMsg.Text = "Wrong old password!";
            }
        }
    }
}