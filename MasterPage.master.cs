using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string page = Request.AppRelativeCurrentExecutionFilePath.ToLower();
        string role = Session["role"] as string;

        // 🔒 Si pas connecté → Login
        if (!page.EndsWith("/login.aspx") && Session["auth"] == null)
        {
            Response.Redirect("~/Login.aspx");
            return;
        }

        // ✅ Afficher utilisateur connecté
        pnlUser.Visible = (Session["auth"] as string) == "ok";
        if (pnlUser.Visible) lblUser.Text = (Session["username"] as string) ?? "Utilisateur";

        // 🚫 Bloquer Chef : accès seulement à Demandes.aspx
        if (role == "Chef")
        {
            bool isDemandes = page.EndsWith("/demandes.aspx");
            bool isLogin = page.EndsWith("/login.aspx");

            if (!isDemandes && !isLogin)
                Response.Redirect("~/Demandes.aspx");
        }

    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Response.Redirect("~/Login.aspx");
    }

}
