<%@ page title="Gestion Articles" language="C#" masterpagefile="~/MasterPage.master" autoeventwireup="true" inherits="Articles, App_Web_cxmzzl3y" enableeventvalidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

  <h2 class="mb-4 text-center">📦 Gestion des Articles</h2

    <!-- Barre de recherche en haut à droite -->
    <div class="d-flex justify-content-end mb-3">
        <asp:TextBox ID="txtRecherche" runat="server" CssClass="form-control" Placeholder="Recherche Code ou Fournisseur" Style="width: 300px;" />
        <asp:Button ID="btnRecherche" runat="server" Text="🔍" CssClass="btn btn-outline-info ms-2" OnClick="btnRecherche_Click" />
    </div>

    <!-- Filtres date en dessous, à gauche -->
    <div class="d-flex justify-content-start align-items-center gap-3 mb-4 flex-wrap">

        <!-- Date De -->
        <div class="input-group" style="width: 180px;">
            <label class="input-group-text" for="txtDateFrom">De <i class="bi bi-calendar-date"></i></label>
            <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control" TextMode="Date" />
        </div>

        <!-- Date À -->
        <div class="input-group" style="width: 180px;">
            <label class="input-group-text" for="txtDateTo">À <i class="bi bi-calendar-date"></i></label>
            <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control" TextMode="Date" />
        </div>

        <!-- Bouton Filtrer -->
        <asp:Button ID="btnFiltrerDate" runat="server" Text="Filtrer" CssClass="btn btn-outline-secondary" OnClick="btnFiltrerDate_Click" />

    </div>

    <asp:Label ID="lblAlertesStock" runat="server" CssClass="fw-bold mb-3"></asp:Label>

    <div class="mb-3 text-end">
        <asp:Button ID="btnAfficherFormulaire" runat="server" Text=" Ajouter un article" CssClass="btn btn-primary" OnClick="btnAfficherFormulaire_Click" />
    </div>

    <asp:Panel ID="pnlFormulaire" runat="server" CssClass="card p-3 mb-4" Visible="false">
        <div class="row g-3">
            <div class="col-md-4">
                <asp:TextBox ID="txtCodeArticle" runat="server" CssClass="form-control" placeholder="Code Article" />
            </div>
            <div class="col-md-4">
                <asp:TextBox ID="txtFournisseur" runat="server" CssClass="form-control" placeholder="Fournisseur" />
            </div>
            <div class="col-md-4">
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" placeholder="Description" />
            </div>
            <div class="col-md-4">
                <asp:TextBox ID="txtQuantite" runat="server" CssClass="form-control" placeholder="Quantité" TextMode="Number" />
            </div>
            <div class="col-md-4">
                <asp:TextBox ID="txtDateAjout" runat="server" CssClass="form-control" TextMode="Date" />
            </div>
            <div class="col-md-4 d-flex align-items-center">
                <asp:Button ID="btnEnregistrer" runat="server" Text=" Enregistrer" CssClass="btn btn-success me-2" OnClick="btnEnregistrer_Click" />
                <asp:Button ID="btnAnnuler" runat="server" Text=" Annuler" CssClass="btn btn-secondary ms-2" OnClick="btnAnnuler_Click" />
            </div>
        </div>
        <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 fw-bold"></asp:Label>
    </asp:Panel>
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
    <asp:GridView ID="gvArticles" runat="server" CssClass="table table-bordered table-hover text-center"
        AutoGenerateColumns="False" DataKeyNames="CodeArticle"
        OnRowEditing="gvArticles_RowEditing"
        OnRowCancelingEdit="gvArticles_RowCancelingEdit"
        OnRowUpdating="gvArticles_RowUpdating"
        OnRowDeleting="gvArticles_RowDeleting"
        AllowSorting="True"
        OnSorting="gvArticles_Sorting">
<Columns>
    <asp:TemplateField HeaderText="Code Article" SortExpression="CodeArticle">
        <ItemTemplate>
            <span style="display:inline-block; width:12px; height:12px; border-radius:50%; background-color:<%# Convert.ToInt32(Eval("Quantite")) < 10 ? "red" : "green" %>; margin-right:5px;" title="Seuil de stock"></span>
            <%# Eval("CodeArticle") %>
        </ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtCodeArticleEdit" runat="server" Text='<%# Bind("CodeArticle") %>' CssClass="form-control" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Fournisseur" SortExpression="Fournisseur">
        <ItemTemplate>
            <%# Eval("Fournisseur") %>
        </ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtFournisseurEdit" runat="server" Text='<%# Bind("Fournisseur") %>' CssClass="form-control" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Description" SortExpression="Description">
        <ItemTemplate>
            <%# Eval("Description") %>
        </ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtDescriptionEdit" runat="server" Text='<%# Bind("Description") %>' CssClass="form-control" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Quantité" SortExpression="Quantite">
        <ItemTemplate>
            <asp:Label ID="lblQuantite" runat="server" Text='<%# Eval("Quantite") %>' 
                CssClass='<%# Convert.ToInt32(Eval("Quantite")) < 10 ? "badge bg-danger" : "badge bg-success" %>' />
        </ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtQuantiteEdit" runat="server" Text='<%# Bind("Quantite") %>' CssClass="form-control" TextMode="Number" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Date d'ajout" SortExpression="DateAjout">
        <ItemTemplate>
            <%# Eval("DateAjout", "{0:dd/MM/yyyy}") %>
        </ItemTemplate>
        <EditItemTemplate>
            <asp:TextBox ID="txtDateAjoutEdit" runat="server" Text='<%# Bind("DateAjout", "{0:yyyy-MM-dd}") %>' CssClass="form-control" TextMode="Date" />
        </EditItemTemplate>
    </asp:TemplateField>

    <asp:TemplateField HeaderText="Actions">
        <ItemTemplate>
            <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" CssClass="btn btn-outline-primary btn-sm" ToolTip="Modifier">
                🖊️
            </asp:LinkButton>
            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" OnClientClick="return confirm('Êtes-vous sûr de vouloir supprimer cet article ?');" CssClass="btn btn-outline-danger btn-sm" ToolTip="Supprimer">
                🗑️
            </asp:LinkButton>
        </ItemTemplate>
        <EditItemTemplate>
            <asp:LinkButton ID="lnkUpdate" runat="server" CommandName="Update" CssClass="btn btn-success btn-sm" ToolTip="Mettre à jour">
                ✔️
            </asp:LinkButton>
            <asp:LinkButton ID="lnkCancel" runat="server" CommandName="Cancel" CssClass="btn btn-secondary btn-sm" ToolTip="Annuler">
                ✖️
            </asp:LinkButton>
        </EditItemTemplate>
    </asp:TemplateField>
</Columns>

    </asp:GridView>
        
    </ContentTemplate>
</asp:UpdatePanel>

    <!-- Script JS pour synchroniser les dates De / À -->
    <script type="text/javascript">
        document.addEventListener('DOMContentLoaded', function () {
            var dateFrom = document.getElementById('<%= txtDateFrom.ClientID %>');
            var dateTo = document.getElementById('<%= txtDateTo.ClientID %>');

            dateFrom.addEventListener('change', function () {
                if (dateFrom.value) {
                    dateTo.min = dateFrom.value;
                    if (dateTo.value && dateTo.value < dateFrom.value) {
                        dateTo.value = '';
                    }
                } else {
                    dateTo.min = '';
                }
            });
        });
    </script>
    <div class="d-grid gap-2 d-md-flex justify-content-md-end">
    <button type="button" class="btn btn-outline-secondary " onclick="imprimerTableau()">⎙ Imprimer</button>
        </div>
<script>
    function imprimerTableau() {
        const gridId = '<%= gvArticles.ClientID %>';
        const table = document.getElementById(gridId);

        if (!table) {
            alert("Tableau introuvable.");
            return;
        }

        const clone = table.cloneNode(true);

        // Supprimer la colonne "Actions"
        const headerCells = clone.rows[0].cells;
        let actionsColIndex = -1;
        for (let i = 0; i < headerCells.length; i++) {
            if (headerCells[i].innerText.trim().toLowerCase() === "actions") {
                actionsColIndex = i;
                break;
            }
        }

        if (actionsColIndex !== -1) {
            for (let row of clone.rows) {
                row.deleteCell(actionsColIndex);
            }
        }

        const w = window.open();
        w.document.write('<html><head><title>Impression Articles</title>');
        w.document.write('<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css">');
        w.document.write('</head><body>');
        w.document.write('<h3 class="text-center me-md-2">📄 Impression du tableau Articles</h3>');
        w.document.write(clone.outerHTML);
        w.document.write('</body></html>');
        w.document.close();
        w.print();
    }
</script>


</asp:Content>