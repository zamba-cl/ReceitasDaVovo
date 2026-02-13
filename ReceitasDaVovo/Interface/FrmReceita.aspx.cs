using ReceitasDaVovo.Transacao;
using System;
using System.Data;

namespace ReceitasDaVovo.Interface
{
    public partial class FrmManterReceita : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                PreencherReceitaPorId();
            }
        }

        private void PreencherReceitaPorId()
        {
            int idReceita = Convert.ToInt32(Request.QueryString["id"]);

            DataTable dttReceita = ReceitaTransacao.ExibirReceitaPorId(idReceita);

            if (dttReceita.Rows.Count > 0)
            {
                DataRow row = dttReceita.Rows[0];

                litNomeReceita.Text = row["nomeReceita"].ToString();
                litModoPreparo.Text = row["modoPreparo"].ToString();                
                rptIngredientes.DataSource = ReceitaTransacao.ExibirIngredientesPorReceita(idReceita);
                rptIngredientes.DataBind();
            }
        }

        //private void PreencherReceita(DataTable dttReceita)
        //{
        //    rptReceita.DataSource = dttReceita;
        //    rptReceita.DataBind();
        //}

        //protected DataTable PreencherIngredientesPorReceita()
        //{
        //    int idReceita = Convert.ToInt32(Request.QueryString["idReceita"]);
        //    DataTable dttIngredientes = ReceitaTransacao.ExibirIngredientesPorReceita(idReceita);
        //    return dttIngredientes;
        //}

        //private void PreencherIngredientes(DataTable dttIngredientes)
        //{
        //    rptIngredientes.DataSource = dttIngredientes;
        //    rptIngredientes.DataBind();
        //}

        //    #region ObterReceitas
        //    protected void ObterReceitas()
        //    {
        //        DataTable dttReceitas = ReceitaTransacao.ExibirReceitas();

        //        ViewState["dttReceitas"] = dttReceitas;

        //        PreencherReceitas(dttReceitas);
        //    }
        //    #endregion

        //    #region PreencherReceitas
        //    private void PreencherReceitas(DataTable dttReceitas)
        //    {
        //        rptReceita.DataSource = dttReceitas;
        //        rptReceita.DataBind();
        //    }
        //    #endregion
        //}
    }
}