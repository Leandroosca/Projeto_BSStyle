using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BSStyle
{
    internal class clsPassaDados
    {

        private static string _valor = "";
        public static string Valor
        {
            get { return _valor; }
            set { _valor = value; }
        }
    }   
}