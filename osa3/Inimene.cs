using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace osa3
{
    internal class Inimene
    {
        public string nimi;
        public int vanus;
        public Inimene() { }
        public Inimene(string nimi, int vanus)
        {
            this.nimi = nimi;
            this.vanus = vanus;
        }
    }
}
