using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telefon
{
    internal class OkosTelefon : NormalTelefon
    {
        public List<String> tudja;

        public OkosTelefon(int maxtoltottseg, int ar, int aktualistoltottseg, List<String> tudja) : base(maxtoltottseg, ar, aktualistoltottseg)
        {
            this.tudja = tudja;
        }


        public override bool tud(string tudas)
        {
            return tudja.Contains(tudas);
 
        }



    }
}
