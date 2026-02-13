using System;
using System.Web.UI;

namespace ReceitasDaVovo
{
    public partial class SiteMaster : MasterPage
    {
        #region Page_Load
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MarcarPaginaAtiva();
            }
        }
        #endregion

        #region MarcarPaginaAtiva
        private void MarcarPaginaAtiva()
        {
            string paginaAtual = System.IO.Path.GetFileName(Request.Url.AbsolutePath).ToLower();

            if (paginaAtual == "frminicio") AtivarMenu(lnkInicio);
            else if (paginaAtual == "frmdoces") AtivarMenu(lnkDoces);
            else if (paginaAtual == "frmsalgados") AtivarMenu(lnkSalgados);
            
        }
        #endregion

        #region AtivarMenu
        private void AtivarMenu(System.Web.UI.HtmlControls.HtmlAnchor link)
        {
            if (link != null)
            {
                link.Attributes["class"] = "nav-link active";                
            }
        }
        #endregion
    }
}