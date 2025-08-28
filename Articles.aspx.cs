using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Drawing;


public partial class Articles : System.Web.UI.Page
{
    string connectionString = ConfigurationManager.ConnectionStrings["StockManagerDB"].ConnectionString;
    string sortDirection = "ASC";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ChargerArticles();
        }
    }

    private void ChargerArticles(string sortExpression = "CodeArticle")
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT CodeArticle, Fournisseur, Description, Quantite, DateAjout FROM Articles ORDER BY " + sortExpression + " " + sortDirection;
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvArticles.DataSource = dt;
            gvArticles.DataBind();
        }
        VerifierAlertesStock();
    }

    private void VerifierAlertesStock()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT CodeArticle, Quantite FROM Articles WHERE Quantite < 10";
            SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                string alertes = "⚠ Stock faible pour les articles : ";
                while (reader.Read())
                {
                    alertes += "[" + reader["CodeArticle"].ToString() + "](" + reader["Quantite"].ToString() + "), ";
                }
                alertes = alertes.TrimEnd(',', ' ') + ".";
                lblAlertesStock.Text = alertes;
                lblAlertesStock.CssClass = "text-danger fw-bold";
            }
            else
            {
                lblAlertesStock.Text = "✅ Aucun article en stock critique.";
                lblAlertesStock.CssClass = "text-success fw-bold";
            }
            conn.Close();
        }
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
        txtCodeArticle.Text = "";
        txtFournisseur.Text = "";
        txtDescription.Text = "";
        txtQuantite.Text = "";
        txtDateAjout.Text = "";
    }

    protected void btnEnregistrer_Click(object sender, EventArgs e)
    {
        string code = txtCodeArticle.Text.Trim();
        string fournisseur = txtFournisseur.Text.Trim();
        string description = txtDescription.Text.Trim();
        int quantite;
        DateTime dateAjout;

        lblMessage.CssClass = "text-danger";
        lblMessage.Text = "";

        if (code == "" || fournisseur == "" || description == "" ||
            !int.TryParse(txtQuantite.Text.Trim(), out quantite) ||
            !DateTime.TryParse(txtDateAjout.Text.Trim(), out dateAjout))
        {
            lblMessage.Text = "Veuillez remplir tous les champs correctement.";
            return;
        }

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string checkQuery = "SELECT COUNT(*) FROM Articles WHERE CodeArticle = @code";
            SqlCommand cmdCheck = new SqlCommand(checkQuery, conn);
            cmdCheck.Parameters.AddWithValue("@code", code);
            conn.Open();
            int count = (int)cmdCheck.ExecuteScalar();
            conn.Close();

            if (count > 0)
            {
                lblMessage.Text = "Ce code article existe déjà.";
                return;
            }

            string insertQuery = "INSERT INTO Articles (CodeArticle, Fournisseur, Description, Quantite, DateAjout) " +
                                 "VALUES (@code, @fournisseur, @description, @quantite, @dateAjout)";
            SqlCommand cmdInsert = new SqlCommand(insertQuery, conn);
            cmdInsert.Parameters.AddWithValue("@code", code);
            cmdInsert.Parameters.AddWithValue("@fournisseur", fournisseur);
            cmdInsert.Parameters.AddWithValue("@description", description);
            cmdInsert.Parameters.AddWithValue("@quantite", quantite);
            cmdInsert.Parameters.AddWithValue("@dateAjout", dateAjout);

            conn.Open();
            cmdInsert.ExecuteNonQuery();
            conn.Close();
        }

        lblMessage.CssClass = "text-success";
        lblMessage.Text = "Article ajouté avec succès !";

        pnlFormulaire.Visible = false;
        btnAfficherFormulaire.Visible = true;
        ClearForm();
        ChargerArticles();
    }

    protected void gvArticles_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gvArticles.EditIndex = e.NewEditIndex;
        ChargerArticles();
    }

    protected void gvArticles_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gvArticles.EditIndex = -1;
        ChargerArticles();
    }

    protected void gvArticles_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        // Ancien code article (clé actuelle) pour la clause WHERE
        string ancienCode = gvArticles.DataKeys[e.RowIndex].Value.ToString();

        GridViewRow row = gvArticles.Rows[e.RowIndex];

        TextBox txtCodeArticleEdit = (TextBox)row.FindControl("txtCodeArticleEdit");
        TextBox txtFournisseurEdit = (TextBox)row.FindControl("txtFournisseurEdit");
        TextBox txtDescriptionEdit = (TextBox)row.FindControl("txtDescriptionEdit");
        TextBox txtQuantiteEdit = (TextBox)row.FindControl("txtQuantiteEdit");
        TextBox txtDateAjoutEdit = (TextBox)row.FindControl("txtDateAjoutEdit");

        if (txtCodeArticleEdit == null || txtFournisseurEdit == null || txtDescriptionEdit == null || txtQuantiteEdit == null || txtDateAjoutEdit == null)
        {
            lblMessage.CssClass = "text-danger";
            lblMessage.Text = "Erreur lors de la récupération des champs.";
            return;
        }

        string nouveauCode = txtCodeArticleEdit.Text.Trim();
        string fournisseur = txtFournisseurEdit.Text.Trim();
        string description = txtDescriptionEdit.Text.Trim();

        int quantite;
        DateTime dateAjout;

        lblMessage.CssClass = "text-danger";
        lblMessage.Text = "";

        if (nouveauCode == "" || fournisseur == "" || description == "" ||
            !int.TryParse(txtQuantiteEdit.Text.Trim(), out quantite) ||
            !DateTime.TryParse(txtDateAjoutEdit.Text.Trim(), out dateAjout))
        {
            lblMessage.Text = "Veuillez remplir tous les champs correctement.";
            return;
        }

        // Si le code a changé, vérifier qu'il n'existe pas déjà dans la base
        if (!nouveauCode.Equals(ancienCode, StringComparison.OrdinalIgnoreCase))
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string checkQuery = "SELECT COUNT(*) FROM Articles WHERE CodeArticle = @nouveauCode";
                SqlCommand cmdCheck = new SqlCommand(checkQuery, conn);
                cmdCheck.Parameters.AddWithValue("@nouveauCode", nouveauCode);
                conn.Open();
                int count = (int)cmdCheck.ExecuteScalar();
                conn.Close();

                if (count > 0)
                {
                    lblMessage.Text = "Le nouveau code article existe déjà. Choisissez un autre code.";
                    return;
                }
            }
        }

        // Mise à jour avec nouveau code (clé) possible
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string updateQuery = @"UPDATE Articles 
                               SET CodeArticle = @nouveauCode, Fournisseur = @fournisseur, Description = @description, Quantite = @quantite, DateAjout = @dateAjout 
                               WHERE CodeArticle = @ancienCode";

            SqlCommand cmd = new SqlCommand(updateQuery, conn);
            cmd.Parameters.AddWithValue("@nouveauCode", nouveauCode);
            cmd.Parameters.AddWithValue("@fournisseur", fournisseur);
            cmd.Parameters.AddWithValue("@description", description);
            cmd.Parameters.AddWithValue("@quantite", quantite);
            cmd.Parameters.AddWithValue("@dateAjout", dateAjout);
            cmd.Parameters.AddWithValue("@ancienCode", ancienCode);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        gvArticles.EditIndex = -1;
        lblMessage.CssClass = "text-success";
        lblMessage.Text = "Article modifié avec succès.";
        ChargerArticles();
    }

    protected void gvArticles_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        string code = gvArticles.DataKeys[e.RowIndex].Value.ToString();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string deleteQuery = "DELETE FROM Articles WHERE CodeArticle = @code";
            SqlCommand cmd = new SqlCommand(deleteQuery, conn);
            cmd.Parameters.AddWithValue("@code", code);
            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();
        }

        lblMessage.CssClass = "text-warning";
        lblMessage.Text = "Article supprimé.";
        ChargerArticles();
    }

    protected void gvArticles_Sorting(object sender, GridViewSortEventArgs e)
    {
        // Toggle sort direction
        if (ViewState["SortDirection"] == null || (string)ViewState["SortDirection"] == "DESC")
            ViewState["SortDirection"] = "ASC";
        else
            ViewState["SortDirection"] = "DESC";

        sortDirection = ViewState["SortDirection"].ToString();

        ChargerArticles(e.SortExpression);
    }
    protected void btnRecherche_Click(object sender, EventArgs e)
    {
        string recherche = txtRecherche.Text.Trim();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Articles WHERE 1=1";

            if (!string.IsNullOrEmpty(recherche))
            {
                query += " AND (CodeArticle LIKE @recherche OR Fournisseur LIKE @recherche)";
            }

            SqlCommand cmd = new SqlCommand(query, conn);

            if (!string.IsNullOrEmpty(recherche))
            {
                cmd.Parameters.AddWithValue("@recherche", "%" + recherche + "%");
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvArticles.DataSource = dt;
            gvArticles.DataBind();
        }
    }

    protected void btnFiltrerDate_Click(object sender, EventArgs e)
    {
        string dateFromText = txtDateFrom.Text.Trim();
        string dateToText = txtDateTo.Text.Trim();

        DateTime dateFrom, dateTo;
        bool hasDateFrom = DateTime.TryParse(dateFromText, out dateFrom);
        bool hasDateTo = DateTime.TryParse(dateToText, out dateTo);

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Articles WHERE 1=1";

            if (hasDateFrom)
            {
                query += " AND DateAjout >= @DateFrom";
            }
            if (hasDateTo)
            {
                query += " AND DateAjout <= @DateTo";
            }

            SqlCommand cmd = new SqlCommand(query, conn);

            if (hasDateFrom)
            {
                cmd.Parameters.AddWithValue("@DateFrom", dateFrom);
            }
            if (hasDateTo)
            {
                cmd.Parameters.AddWithValue("@DateTo", dateTo);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            gvArticles.DataSource = dt;
            gvArticles.DataBind();
        }
    }
}