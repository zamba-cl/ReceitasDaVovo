using ReceitasDaVovo.Transacao;
using System;
using System.Data;

namespace ReceitasDaVovo.Interface
{
    public partial class FrmInicio : System.Web.UI.Page
    {
        #region Page_Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ObterReceitas();
            }
        }
        #endregion

        #region ObterReceitas
        protected void ObterReceitas()
        {
            DataTable dttReceitas = ReceitaTransacao.ExibirReceitas();

            ViewState["dttReceitas"] = dttReceitas;

            PreencherReceitas(dttReceitas);
        }
        #endregion

        #region PreencherReceitas
        private void PreencherReceitas(DataTable dttReceitas)
        {
            rptReceitas.DataSource = dttReceitas;
            rptReceitas.DataBind();
        }
        #endregion
    }
}