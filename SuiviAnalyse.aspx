<%@ page title="Suivi & Analyse" language="C#" masterpagefile="~/MasterPage.master" autoeventwireup="true" inherits="SuiviAnalyse, App_Web_cxmzzl3y" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="text-center mb-4">📊 Suivi & Analyse de la Consommation</h2>
    <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-danger d-block text-center" Visible="false" />


    <div class="row mb-3">
        <div class="col-md-3">
            <label>Date de début :</label>
            <asp:TextBox ID="txtDateFrom" runat="server" CssClass="form-control" TextMode="Date" />
        </div>
        <div class="col-md-3">
            <label>Date de fin :</label>
            <asp:TextBox ID="txtDateTo" runat="server" CssClass="form-control" TextMode="Date" />
        </div>
        <div class="col-md-3">
            <label>Article :</label>
            <asp:DropDownList ID="ddlArticle" runat="server" CssClass="form-control" AppendDataBoundItems="true">
                <asp:ListItem Text="-- Tous les articles --" Value="" />
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <label>Département :</label>
            <asp:DropDownList ID="ddlDepartement" runat="server" CssClass="form-control">
                <asp:ListItem Text="-- Tous --" Value="" />
                <asp:ListItem Text="GM" Value="GM" />
                <asp:ListItem Text="RH" Value="RH" />
                <asp:ListItem Text="MPC" Value="MPC" />
                <asp:ListItem Text="CUTTING" Value="CUTTING" />
                <asp:ListItem Text="QUALITY" Value="QUALITY" />
                <asp:ListItem Text="ASSEMBLEY" Value="ASSEMBLEY" />
                <asp:ListItem Text="MAINTENANCE" Value="MAINTENANCE" />
            </asp:DropDownList>
        </div>
    </div>
    <div id="loader" class="text-center" style="display:none;">
    <div class="spinner-border text-primary" role="status">
        <span class="visually-hidden">Chargement...</span>
    </div>
    <div>Chargement des statistiques...</div>
</div>

    <div class="text-center mb-4">
        <asp:Button ID="btnAfficher" runat="server" CssClass="btn btn-primary" Text=" 📊Afficher les Statistiques" OnClick="btnAfficher_Click" OnClientClick=showLoader(); />
    </div>

    <canvas id="chartConsommation" width="100%" height="50"></canvas>
    <script>
    function showLoader() {
        document.getElementById('loader').style.display = 'block';
    }
    </script>

</asp:Content>
