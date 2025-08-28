using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.IO;

public partial class Demandes : System.Web.UI.Page
{
    string connectionString = ConfigurationManager.ConnectionStrings["StockManagerDB"].ConnectionString;
    string sortDirection = "ASC";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            RemplirDropDowns();
            ChargerDemandes();
        }
    }

    private void RemplirDropDowns()
    {
        // Remplir ddlCodeArticle (formulaire + GridView édition)
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT CodeArticle FROM Articles ORDER BY CodeArticle", conn);
            SqlDataReader reader = cmd.ExecuteReader();

            ddlCodeArticle.Items.Clear();
            ddlCodeArticle.Items.Add(new ListItem("-- Sélectionner Article --", ""));
            while (reader.Read())
            {
                ddlCodeArticle.Items.Add(new ListItem(reader["CodeArticle"].ToString()));
            }
            reader.Close();

            // Pour GridView édition, on remplira dynamiquement à l'édition

            // Remplir ddlDepartement (formulaire + GridView édition)
            ddlDepartement.Items.Clear();
            ddlDepartement.Items.Add(new ListItem("-- Sélectionner Département --", ""));
            // Exemple statique, adapte à ta liste réelle de départements
            string[] departements = { "GM","HR-1", "HR-2", "MPC", "CUTTING", "QUALITY", "ASSEMBLEY", "MAINTENANCE" };
            foreach (string dep in departements)
                ddlDepartement.Items.Add(new ListItem(dep));

            conn.Close();
        }
    }

    private void ChargerDemandes(string sortExpression = "DateDemande")
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"SELECT d.IDDemande, d.CodeArticle, a.Description, d.Departement, d.QuantiteDemandee, d.DateDemande
                             FROM Demandes d
                             INNER JOIN Articles a ON d.CodeArticle = a.CodeArticle
                             WHERE 1=1";

            // Recherche texte
            if (!string.IsNullOrWhiteSpace(txtRecherche.Text))
            {
                query += " AND (d.CodeArticle LIKE @recherche OR d.Departement LIKE @recherche)";
            }

            // Filtre dates
            DateTime dateFrom, dateTo;
            bool hasDateFrom = DateTime.TryParse(txtDateFrom.Text, out dateFrom);
            bool hasDateTo = DateTime.TryParse(txtDateTo.Text, out dateTo);
            if (hasDateFrom)
                query += " AND d.DateDemande >= @DateFrom";
            if (hasDateTo)
                query += " AND d.DateDemande <= @DateTo";

            query += " ORDER BY " + sortExpression + " " + sortDirection;

            SqlCommand cmd = new SqlCommand(query, conn);

            if (!string.IsNullOrWhiteSpace(txtRecherche.Text))
                cmd.Parameters.AddWithValue("@recherche", "%" + txtRecherche.Text.Trim() + "%");
            if (hasDateFrom)
                cmd.Parameters.AddWithValue("@DateFrom", dateFrom);
            if (hasDateTo)
                cmd.Parameters.AddWithValue("@DateTo", dateTo);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            gvDemandes.DataSource = dt;
            gvDemandes.DataBind();
        }
        VerifierAlertesStock();
    }

    private void VerifierAlertesStock()
    {
        // A adapter si tu veux des alertes stock liées aux demandes
        lblAlertesStock.Text = ""; // Pas d'alerte spécifique pour demandes ici
    }

    protected void btnAfficherFormulaire_Click(object sender, EventArgs e)
    {
        pnlFormulaire.Visible = true;
        btnAfficherFormulaire.Visible = false;
        lblMessage.Text = "";
        ClearForm();
    }

    protected void btnAnnuler_Click(object sender, EventArgs e)
    {
        pnlFormulaire.Visible = false;
        btnAfficherFormulaire.Visible = true;
        lblMessage.Text = "";
    }

    private void ClearForm()
    {
        ddlCodeArticle.SelectedIndex = 0;
        ddlDepartement.SelectedIndex = 0;
        txtQuantite.Text = "";
        txtDateDemande.Text = "";
    }

    protected void btnEnregistrer_Click(object sender, EventArgs e)
    {
        string codeArticle = ddlCodeArticle.SelectedValue;
        string departement = ddlDepartement.SelectedValue;
        int quantite;
        DateTime dateDemande;

        lblMessage.CssClass = "text-danger";
        lblMessage.Text = "";

        if (string.IsNullOrEmpty(codeArticle) || string.IsNullOrEmpty(departement) ||
            !int.TryParse(txtQuantite.Text.Trim(), out quantite) ||
            !DateTime.TryParse(txtDateDemande.Text.Trim(), out dateDemande))
        {
            lblMessage.Text = "Veuillez remplir tous les champs correctement.";
            return;
        }

        // Vérifier stock disponible
        if (!VerifierStockDisponible(codeArticle, quantite))
        {
            lblMessage.Text = "Stock insuffisant pour cet article.";
            return;
        }

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string insertQuery = "INSERT INTO Demandes (CodeArticle, Departement, QuantiteDemandee, DateDemande) VALUES (@code, @dep, @quantite, @date)";
            SqlCommand cmd = new SqlCommand(insertQuery, conn);
            cmd.Parameters.AddWithValue("@code", codeArticle);
            cmd.Parameters.AddWithValue("@dep", departement);
            cmd.Parameters.AddWithValue("@quantite", quantite);
            cmd.Parameters.AddWithValue("@date", dateDemande);

            conn.Open();
            cmd.ExecuteNonQuery();

            // Mettre à jour stock
            string updateStock = "UPDATE Articles SET Quantite = Quantite - @quantite WHERE CodeArticle = @code";
            SqlCommand cmdStock = new SqlCommand(updateStock, conn);
            cmdStock.Parameters.AddWithValue("@quantite", quantite);
            cmdStock.Parameters.AddWithValue("@code", codeArticle);
            cmdStock.ExecuteNonQuery();

            conn.Close();
        }

        lblMessage.CssClass = "text-success";
        lblMessage.Text = "Demande ajoutée avec succès.";

        pnlFormulaire.Visible = false;
        btnAfficherFormulaire.Visible = true;
        ClearForm();
        ChargerDemandes();
    }

    private bool VerifierStockDisponible(string codeArticle, int quantiteDemandee)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT Quantite FROM Articles WHERE CodeArticle = @code";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@code", codeArticle);
            conn.Open();
            object result = cmd.ExecuteScalar();
            conn.Close();

            if (result == null) return false;

            int quantiteDispo = Convert.ToInt32(result);
            return quantiteDispo >= quantiteDemandee;
        }
    }

    protected void gvDemandes_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvDemandes.EditIndex = e.NewEditIndex;
        ChargerDemandes();
    }

    protected void gvDemandes_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvDemandes.EditIndex = -1;
        ChargerDemandes();
    }

    protected void gvDemandes_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int idDemande = Convert.ToInt32(gvDemandes.DataKeys[e.RowIndex].Value);
        GridViewRow row = gvDemandes.Rows[e.RowIndex];

        DropDownList ddlCodeArticleEdit = (DropDownList)row.FindControl("ddlCodeArticleEdit");
        DropDownList ddlDepartementEdit = (DropDownList)row.FindControl("ddlDepartementEdit");
        TextBox txtQuantiteEdit = (TextBox)row.FindControl("txtQuantiteEdit");
        TextBox txtDateDemandeEdit = (TextBox)row.FindControl("txtDateDemandeEdit");

        if (ddlCodeArticleEdit == null || ddlDepartementEdit == null || txtQuantiteEdit == null || txtDateDemandeEdit == null)
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text = "Erreur lors de la récupération des champs.";
            return;
        }

        string nouveauCodeArticle = ddlCodeArticleEdit.SelectedValue;
        string nouveauDepartement = ddlDepartementEdit.SelectedValue;
        int nouvelleQuantite;
        DateTime nouvelleDate;

        lblMessage.CssClass = "text-danger";
        lblMessage.Text = "";

        if (string.IsNullOrEmpty(nouveauCodeArticle) || string.IsNullOrEmpty(nouveauDepartement) ||
            !int.TryParse(txtQuantiteEdit.Text.Trim(), out nouvelleQuantite) ||
            !DateTime.TryParse(txtDateDemandeEdit.Text.Trim(), out nouvelleDate))
        {
            lblMessage.Text = "Veuillez remplir tous les champs correctement.";
            return;
        }

        // Récupérer demande actuelle pour ajuster stock
        DemandeInfo ancienneDemande = GetDemandeById(idDemande);
        if (ancienneDemande == null)
        {
            lblMessage.Text = "Demande introuvable.";
            return;
        }

        // Calcul stock nécessaire : on doit remettre l'ancienne quantité en stock puis retirer la nouvelle
        int stockDisponible = GetStockDisponible(nouveauCodeArticle);
        int stockApresModification = stockDisponible + ancienneDemande.QuantiteDemandee - nouvelleQuantite;

        if (stockApresModification < 0)
        {
            lblMessage.Text = "Stock insuffisant (disponible : " + stockDisponible + ").";

            return;
        }

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string updateQuery = @"UPDATE Demandes 
                                   SET CodeArticle = @code, Departement = @dep, QuantiteDemandee = @quantite, DateDemande = @date
                                   WHERE IDDemande = @id";

            SqlCommand cmd = new SqlCommand(updateQuery, conn);
            cmd.Parameters.AddWithValue("@code", nouveauCodeArticle);
            cmd.Parameters.AddWithValue("@dep", nouveauDepartement);
            cmd.Parameters.AddWithValue("@quantite", nouvelleQuantite);
            cmd.Parameters.AddWithValue("@date", nouvelleDate);
            cmd.Parameters.AddWithValue("@id", idDemande);

            conn.Open();
            cmd.ExecuteNonQuery();

            // Mise à jour stock : remettre l'ancienne quantité et retirer la nouvelle
            string majStockQuery = @"
                UPDATE Articles SET Quantite = Quantite + @ancienneQuantite WHERE CodeArticle = @ancienCode;
                UPDATE Articles SET Quantite = Quantite - @nouvelleQuantite WHERE CodeArticle = @nouveauCode;";

            SqlCommand cmdStock = new SqlCommand(majStockQuery, conn);
            cmdStock.Parameters.AddWithValue("@ancienneQuantite", ancienneDemande.QuantiteDemandee);
            cmdStock.Parameters.AddWithValue("@ancienCode", ancienneDemande.CodeArticle);
            cmdStock.Parameters.AddWithValue("@nouvelleQuantite", nouvelleQuantite);
            cmdStock.Parameters.AddWithValue("@nouveauCode", nouveauCodeArticle);

            cmdStock.ExecuteNonQuery();

            conn.Close();
        }

        gvDemandes.EditIndex = -1;
        lblMessage.CssClass = "text-success";
        lblMessage.Text = "Demande modifiée avec succès.";
        ChargerDemandes();
    }

    protected void gvDemandes_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int idDemande = Convert.ToInt32(gvDemandes.DataKeys[e.RowIndex].Value);
        DemandeInfo demandeASupprimer = GetDemandeById(idDemande);

        if (demandeASupprimer == null)
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text = "Demande introuvable.";
            return;
        }

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string deleteQuery = "DELETE FROM Demandes WHERE IDDemande = @id";
            SqlCommand cmd = new SqlCommand(deleteQuery, conn);
            cmd.Parameters.AddWithValue("@id", idDemande);

            string majStock = "UPDATE Articles SET Quantite = Quantite + @quantite WHERE CodeArticle = @code";

            SqlCommand cmdMajStock = new SqlCommand(majStock, conn);
            cmdMajStock.Parameters.AddWithValue("@quantite", demandeASupprimer.QuantiteDemandee);
            cmdMajStock.Parameters.AddWithValue("@code", demandeASupprimer.CodeArticle);

            conn.Open();
            cmd.ExecuteNonQuery();
            cmdMajStock.ExecuteNonQuery();
            conn.Close();
        }

        lblMessage.CssClass = "text-warning";
        lblMessage.Text = "Demande supprimée.";
        ChargerDemandes();
    }

    protected void gvDemandes_Sorting(object sender, GridViewSortEventArgs e)
    {
        if (ViewState["SortDirection"] == null || (string)ViewState["SortDirection"] == "DESC")
            ViewState["SortDirection"] = "ASC";
        else
            ViewState["SortDirection"] = "DESC";

        sortDirection = ViewState["SortDirection"].ToString();
        ChargerDemandes(e.SortExpression);
    }

    protected void btnRecherche_Click(object sender, EventArgs e)
    {
        ChargerDemandes();
    }

    protected void btnFiltrerDate_Click(object sender, EventArgs e)
    {
        ChargerDemandes();
    }

    protected void gvDemandes_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvDemandes.PageIndex = e.NewPageIndex;
        ChargerDemandes();
    }

    protected void gvDemandes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && gvDemandes.EditIndex == e.Row.RowIndex)
        {
            // Remplir dropdown ddlCodeArticleEdit
            DropDownList ddlCodeArticleEdit = (DropDownList)e.Row.FindControl("ddlCodeArticleEdit");
            if (ddlCodeArticleEdit != null)
            {
                ddlCodeArticleEdit.Items.Clear();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT CodeArticle FROM Articles ORDER BY CodeArticle", conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        ddlCodeArticleEdit.Items.Add(new ListItem(reader["CodeArticle"].ToString()));
                    }
                    conn.Close();
                }
                // Sélectionner la valeur actuelle
                string currentCode = DataBinder.Eval(e.Row.DataItem, "CodeArticle").ToString();
                ddlCodeArticleEdit.SelectedValue = currentCode;
            }

            // Remplir dropdown ddlDepartementEdit
            DropDownList ddlDepartementEdit = (DropDownList)e.Row.FindControl("ddlDepartementEdit");
            if (ddlDepartementEdit != null)
            {
                ddlDepartementEdit.Items.Clear();
                string[] departements = { "GM", "HR-1", "HR-2", "MPC", "CUTTING", "QUALITY", "ASSEMBLEY", "MAINTENANCE" };
                foreach (string dep in departements)
                    ddlDepartementEdit.Items.Add(new ListItem(dep));

                string currentDep = DataBinder.Eval(e.Row.DataItem, "Departement").ToString();
                ddlDepartementEdit.SelectedValue = currentDep;
            }
        }
    }

    // Helper pour récupérer demande complète par ID
    private DemandeInfo GetDemandeById(int id)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = @"SELECT IDDemande, CodeArticle, Departement, QuantiteDemandee, DateDemande FROM Demandes WHERE IDDemande = @id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var demande = new DemandeInfo()
                {
                    IDDemande = id,
                    CodeArticle = reader["CodeArticle"].ToString(),
                    Departement = reader["Departement"].ToString(),
                    QuantiteDemandee = Convert.ToInt32(reader["QuantiteDemandee"]),
                    DateDemande = Convert.ToDateTime(reader["DateDemande"])
                };
                conn.Close();
                return demande;
            }
            conn.Close();
            return null;
        }
    }

    // Helper pour obtenir stock dispo d'un article
    private int GetStockDisponible(string codeArticle)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT Quantite FROM Articles WHERE CodeArticle = @code";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@code", codeArticle);
            conn.Open();
            object result = cmd.ExecuteScalar();
            conn.Close();

            if (result == null) return 0;
            return Convert.ToInt32(result);
        }
    }

    // Classe interne pour faciliter la gestion
    private class DemandeInfo
    {
        public int IDDemande { get; set; }
        public string CodeArticle { get; set; }
        public string Departement { get; set; }
        public int QuantiteDemandee { get; set; }
        public DateTime DateDemande { get; set; }
    }
    


}