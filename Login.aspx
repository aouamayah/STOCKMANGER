<%@ page language="C#" autoeventwireup="true" inherits="Login, App_Web_a5ramde4" %>
<!DOCTYPE html>
<html lang="fr">
<head runat="server">
    <meta charset="utf-8" />
    <title>Connexion - StockManager</title>
    <link href="Styles/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server" class="d-flex align-items-center justify-content-center" style="height:100vh;">
        <div class="card shadow-sm" style="width: 350px;">
            <div class="card-body">
                <h4 class="text-center mb-4">🔑 Connexion</h4>

                <div class="mb-3">
                    <label class="form-label">Utilisateur</label>
                    <asp:TextBox ID="txtUser" runat="server" CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <label class="form-label">Mot de passe</label>
                    <asp:TextBox ID="txtPwd" runat="server" TextMode="Password" CssClass="form-control" />
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Se connecter" 
                            CssClass="btn btn-primary w-100" OnClick="btnLogin_Click" />

                <asp:Label ID="lblMsg" runat="server" CssClass="d-block mt-3 text-danger text-center fw-bold" />
            </div>
        </div>
    </form>
    <script src="Styles/js/bootstrap.bundle.min.js"></script>
</body>
</html>
