using ReceitasDaVovo.Transacao;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ReceitasDaVovo.Interface
{
    public partial class FrmSalgados : System.Web.UI.Page
    {
        #region Page_Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ObterReceitasSalgadas();
            }
        }
        #endregion

        #region ObterReceitasSalgadas
        protected void ObterReceitasSalgadas()
        {
            DataTable dttReceitas = ReceitaTransacao.ExibirReceitasSalgadas();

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