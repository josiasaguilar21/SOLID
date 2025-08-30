using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesExamples
{
    
    public interface IForma
    {
        double CalcularArea();
    }

    public class Circulo : IForma
    {
        public double Radio { get; set; }

        public double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }
    }

    public class Cuadrado : IForma
    {
        public double Lado { get; set; }

        public double CalcularArea()
        {
            return Lado * Lado;
        }
    }

    public class CalculadoraArea
    {
        public double CalcularArea(IForma forma)
        {
            return forma.CalcularArea();
        }
    }
}
