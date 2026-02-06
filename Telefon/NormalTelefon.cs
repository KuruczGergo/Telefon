using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Telefon
{
    internal class NormalTelefon : Telefon
    {
        public int maxtoltottseg;
        public int ar;
        public int aktualistoltottseg;

        public NormalTelefon(int maxtoltottseg, int ar, int aktualistoltottseg)
        {
            this.maxtoltottseg = maxtoltottseg;
            this.ar = ar;
            this.aktualistoltottseg = aktualistoltottseg;
        }

        public virtual bool tud(string tudas)
        {
            if (tudas == "Hívás")
            {
                return true;
            }
            else if (tudas == "SMS")
                return true;
            else return false;
        }

        public int meddigBirja()
        {
            return maxtoltottseg - aktualistoltottseg;
        }
            
    }
}
