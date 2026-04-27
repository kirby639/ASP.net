using System;
using System.Data.SqlClient;

public partial class registration_aspx : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    // Incase naa nay account pwede naka login ditso
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        Response.Redirect("Login.aspx");
    }


    protected void btnRegister_Click(object sender, EventArgs e)
    {
        // i confirm ang password if na match ba or wala
        if (txtPass.Text != txtConfirm.Text)
        {
            lblMessage.Text = "Passwords do not match!";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            using (SqlConnection con = DB.GetCon())
            {
                con.Open();

                // Check if username already exists
                SqlCommand checkUser = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@u", con);
                checkUser.Parameters.AddWithValue("@u", txtUser.Text.Trim());
                int exists = (int)checkUser.ExecuteScalar();

                if (exists > 0)
                {
                    lblMessage.Text = "Username already taken. Please choose another.";
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                // Generate a simple account number (timestamp-based)
                string accountNo = "ACC" + DateTime.Now.ToString("yyyyMMddHHmmss");

                // Insert tanan credentials nimo padung sa Users na database table
                string query = @"INSERT INTO Users 
                    (FullName, Username, Password, Email, ContactNo, AccountNo, DateRegistered, Balance) 
                    VALUES 
                    (@FullName, @Username, @Password, @Email, @ContactNo, @AccountNo, @DateRegistered, @Balance)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@Username", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@Password", txtPass.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@ContactNo", txtContact.Text.Trim());
                cmd.Parameters.AddWithValue("@AccountNo", accountNo);
                cmd.Parameters.AddWithValue("@DateRegistered", DateTime.Now);
                cmd.Parameters.AddWithValue("@Balance", 0.00m);

                cmd.ExecuteNonQuery();


                // Clear fields after success
                txtName.Text = "";
                txtUser.Text = "";
                txtPass.Text = "";
                txtConfirm.Text = "";
                txtEmail.Text = "";
                txtContact.Text = "";
            }
        }
        catch (Exception ex)
        {
            // error message lng
            lblMessage.Text = "An error occurred: " + ex.Message;
            lblMessage.ForeColor = System.Drawing.Color.Red;
        }
    }

    // clearing operation
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtName.Text = "";
        txtUser.Text = "";
        txtPass.Text = "";        
        txtConfirm.Text = "";
        txtEmail.Text = "";
        txtContact.Text = "";
        lblMessage.Text = "";
    }
}
