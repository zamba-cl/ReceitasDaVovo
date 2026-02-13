using System.Collections;
using System.Data;

namespace ReceitasDaVovo.Transacao
{
    public class ReceitaTransacao
    {
        #region ExibirReceitas
        public static DataTable ExibirReceitas()
        {
            AcessarDados dados = new AcessarDados();

            string sql = @"SELECT * FROM Receitas
                            ORDER BY nomeReceita;";

            return dados.ExecutarSelect(sql);
        }
        #endregion

        #region ExibirReceitaPorId
        public static DataTable ExibirReceitaPorId(int idReceita)
        {
            AcessarDados dados = new AcessarDados();

            Hashtable htParametros = new Hashtable();
            htParametros.Add("@idReceita", idReceita);

            string sql = @"SELECT * FROM Receitas 
                            WHERE idReceita = @idReceita;";

            return dados.ExecutarSelect(sql, htParametros);
        }
        #endregion

        #region ExibirIngredientesPorReceita
        public static DataTable ExibirIngredientesPorReceita(int idReceita)
        {
            AcessarDados dados = new AcessarDados();

            Hashtable htParametros = new Hashtable();
            htParametros.Add("@idReceita", idReceita);

            string sql = @"SELECT descricaoIngrediente FROM Ingredientes 
                            WHERE idReceita = @idReceita;";

            return dados.ExecutarSelect(sql, htParametros);
        }
        #endregion

        #region ExibirReceitasDoces
        public static DataTable ExibirReceitasDoces()
        {
            AcessarDados dados = new AcessarDados();

            string sql = @"SELECT * FROM Receitas
                            WHERE categoria = 1
                            ORDER BY nomeReceita;";

            return dados.ExecutarSelect(sql);
        }
        #endregion

        #region ExibirReceitasSalgadas
        public static DataTable ExibirReceitasSalgadas()
        {
            AcessarDados dados = new AcessarDados();

            string sql = @"SELECT * FROM Receitas
                            WHERE categoria = 0
                            ORDER BY nomeReceita;";

            return dados.ExecutarSelect(sql);
        }
        #endregion
    }
}