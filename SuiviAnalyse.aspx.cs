using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.Script.Serialization;
using System.Web.UI;

public partial class SuiviAnalyse : System.Web.UI.Page
{
    string connectionString = ConfigurationManager.ConnectionStrings["StockManagerDB"].ConnectionString;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ChargerArticles();
        }
    }

    private void ChargerArticles()
    {
        using (SqlConnection con = new SqlConnection(connectionString))
        {
            string query = "SELECT CodeArticle, Description FROM Articles ORDER BY CodeArticle";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            ddlArticle.DataSource = cmd.ExecuteReader();
            ddlArticle.DataTextField = "CodeArticle";
            ddlArticle.DataValueField = "CodeArticle";
            ddlArticle.DataBind();
        }
    }
    protected void btnAfficher_Click(object sender, EventArgs e)
    {
        lblMessage.Visible = false; // Cache le message à chaque clic

        string dateFrom = txtDateFrom.Text.Trim();
        string dateTo = txtDateTo.Text.Trim();
        string codeArticle = ddlArticle.SelectedValue;
        string departement = ddlDepartement.SelectedValue;

        // 1. Vérifier que les dates sont remplies
        if (string.IsNullOrEmpty(dateFrom) || string.IsNullOrEmpty(dateTo))
        {
            lblMessage.Text = "🛑 Veuillez sélectionner une date de début et de fin.";
            lblMessage.Visible = true;
            return;
        }

        // 2. Vérifier le format des dates
        DateTime from, to;
        if (!DateTime.TryParse(dateFrom, out from) || !DateTime.TryParse(dateTo, out to))
        {
            lblMessage.Text = "❌ Format de date invalide.";
            lblMessage.Visible = true;
            return;
        }

        // 3. Vérifier que la date de début est avant la fin
        if (from > to)
        {
            lblMessage.Text = "⚠️ La date de début doit être antérieure à la date de fin.";
            lblMessage.Visible = true;
            return;
        }

        try
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT CodeArticle, SUM(QuantiteDemandee) AS QuantiteTotale
                             FROM Demandes
                             WHERE (CodeArticle = @CodeArticle OR @CodeArticle = '')
                               AND (Departement = @Departement OR @Departement = '')
                               AND (DateDemande BETWEEN @DateFrom AND @DateTo)
                             GROUP BY CodeArticle
                             ORDER BY CodeArticle";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CodeArticle", codeArticle);
                cmd.Parameters.AddWithValue("@Departement", departement);
                cmd.Parameters.AddWithValue("@DateFrom", from);
                cmd.Parameters.AddWithValue("@DateTo", to);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                var labels = new System.Collections.Generic.List<string>();
                var data = new System.Collections.Generic.List<int>();

                while (reader.Read())
                {
                    labels.Add(reader["CodeArticle"].ToString());
                    data.Add(Convert.ToInt32(reader["QuantiteTotale"]));
                }

                if (labels.Count == 0)
                {
                    lblMessage.Text = "ℹ️ Aucune donnée trouvée pour les critères sélectionnés.";
                    lblMessage.Visible = true;
                    return;
                }

                string labelsJson = new JavaScriptSerializer().Serialize(labels);
                string dataJson = new JavaScriptSerializer().Serialize(data);
                string script = string.Format(@"
                var ctx = document.getElementById('chartConsommation').getContext('2d');
                new Chart(ctx, {{
                    type: 'bar',
                    data: {{
                        labels: {0},
                        datasets: [{{
                            label: 'Consommation totale',
                            data: {1},
                            backgroundColor: 'rgba(54, 162, 235, 0.6)',
                            borderColor: 'rgba(54, 162, 235, 1)',
                            borderWidth: 1
                        }}]
                    }},
                    options: {{
                        responsive: true,
                        scales: {{
                            y: {{
                                beginAtZero: true
                            }}
                        }}
                    }}
                }});
            ", labelsJson, dataJson);

                ScriptManager.RegisterStartupScript(this, this.GetType(), "drawChart", script, true);
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "❌ Erreur lors du chargement des statistiques : " + ex.Message;
            lblMessage.Visible = true;
        }
    }


}
