<%@ page title="Accueil" language="C#" masterpagefile="~/MasterPage.master" autoeventwireup="true" inherits="Accueil, App_Web_cxmzzl3y" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="text-center mt-5">
        <h1 class="display-4 mb-4">Bienvenue sur <span class="text-primary">StockManager</span></h1>
        <p class="lead mb-5">
            Cette application permet de gérer efficacement le stock de la salle de bibliotèque,<br />
            suivre les articles disponibles et enregistrer les demandes.
        </p>

        <div class="row justify-content-center">
            <div class="col-md-4 mb-3">
                <a href="Articles.aspx" class="btn btn-outline-primary btn-lg w-100">📦 Gestion des Articles</a>
            </div>
            <div class="col-md-4 mb-3">
                <a href="Demandes.aspx" class="btn btn-outline-success btn-lg w-100">📋 Gestion des Demandes</a>
            </div>
            <div class="col-md-4 mb-3">
    <a href="SuiviAnalyse.aspx" class="btn btn-outline-success btn-lg w-100">📊 Suivi & Analyse</a>
</div>
        </div>
    </div>

</asp:Content>
