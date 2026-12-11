using System;
using System.Collections.Generic;
using System.Text;

namespace IMC_MVVM_JFMR.Models
{
    public class combustible
    {
        public double Kilometros { get; set; }
        public double Litros { get; set; }

        public double CalcularRendimiento()
        {
            return Kilometros / Litros;
        }

    }
}

