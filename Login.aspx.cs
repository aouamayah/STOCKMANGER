using System;
using System.Configuration;
using System.Data.SqlClient;

public partial class Login : System.Web.UI.Page
{
    string Conn
    {
        get { return ConfigurationManager.ConnectionStrings["StockManagerDB"].ConnectionString; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        // Si déjà connecté, va à l'accueil
        if (Session["auth"] as string == "ok")
            Response.Redirect("~/Accueil.aspx");
    }
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        var user = txtUser.Text.Trim();
        var pwd = txtPwd.Text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pwd))
        {
            lblMsg.Text = "Entrez utilisateur et mot de passe.";
            return;
        }

        try
        {
            using (var cn = new SqlConnection(Conn))
            using (var cmd = new SqlCommand("SELECT Role FROM dbo.Users WHERE Username=@u AND Password=@p", cn))
            {
                cmd.Parameters.AddWithValue("@u", user);
                cmd.Parameters.AddWithValue("@p", pwd);
                cn.Open();
                var role = cmd.ExecuteScalar() as string;

                if (!string.IsNullOrEmpty(role))
                {
                    Session["auth"] = "ok";
                    Session["username"] = user;
                    Session["role"] = role;

                    if (role == "Admin")
                        Response.Redirect("~/Accueil.aspx");
                    else if (role == "Chef")
                        Response.Redirect("~/Demandes.aspx");
                }
                else
                {
                    lblMsg.Text = "Identifiants incorrects.";
                }
            }
        }
        catch
        {
            lblMsg.Text = "Erreur de connexion à la base.";
        }
    }

}
