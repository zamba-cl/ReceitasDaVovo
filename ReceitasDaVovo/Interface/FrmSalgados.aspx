<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="FrmSalgados.aspx.cs" Inherits="ReceitasDaVovo.Interface.FrmSalgados" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="row">
        <asp:Repeater ID="rptReceitas" runat="server">
            <ItemTemplate>
                <div class="col-md-3 mb-4 d-flex justify-content-center">

                    <div class="receita-box">
                        <h5 class="titulo-receita text-center">
                            <%# Eval("nomeReceita") %>
                        </h5>

                        <a href='<%# "/Interface/FrmReceita.aspx?id=" + Eval("idReceita") %>'
                            class="btn btn-outline-primary mt-auto receita-texto">Ver receita
                        </a>
                    </div>

                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
</asp:Content>
