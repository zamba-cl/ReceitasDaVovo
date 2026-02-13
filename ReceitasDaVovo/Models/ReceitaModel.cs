using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ReceitasDaVovo.Models
{
    public class ReceitaModel
    {
        public int idReceita { get; set; }
        public string nomeReceita { get; set; }
        public string ingredientes { get; set; }
        public string modoPreparo { get; set; }
        public int categoria { get; set; } 
    }
}