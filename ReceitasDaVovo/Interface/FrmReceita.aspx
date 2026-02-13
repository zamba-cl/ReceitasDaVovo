<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmReceita.aspx.cs" Inherits="ReceitasDaVovo.Interface.FrmManterReceita" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="receita-container caderno">

        <a href="<%= ResolveUrl("~/Interface/FrmInicio.aspx") %>" class="btn-voltar">← Voltar</a>

        <h1 class="receita-titulo">
            <asp:Literal ID="litNomeReceita" runat="server" />
        </h1>

        <h2 class="receita-subtitulo">INGREDIENTES</h2>

        <asp:Repeater ID="rptIngredientes" runat="server">
            <ItemTemplate>
                <div class="ingrediente-item">
                    • <%# Eval("descricaoIngrediente") %>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <h2 class="receita-subtitulo-2">MODO DE FAZER</h2>

        <div class="receita-modo-preparo">
            <asp:Literal ID="litModoPreparo" runat="server" />
        </div>

    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
</asp:Content>
