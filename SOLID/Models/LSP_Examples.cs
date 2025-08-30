using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesExamples
{
    
    public interface IAve
    {
        void Comer();
    }

    public interface IAveVoladora : IAve
    {
        void Volar();
    }

    public interface IAveNadadora : IAve
    {
        void Nadar();
    }

    public class Pato : IAveVoladora, IAveNadadora
    {
        public void Comer()
        {
            Console.WriteLine("El pato está comiendo");
        }

        public void Volar()
        {
            Console.WriteLine("El pato está volando");
        }

        public void Nadar()
        {
            Console.WriteLine("El pato está nadando");
        }
    }

    public class Pinguino : IAveNadadora
    {
        public void Comer()
        {
            Console.WriteLine("El pingüino está comiendo");
        }

        public void Nadar()
        {
            Console.WriteLine("El pingüino está nadando");
        }
    }

    public class ProgramaAves
    {
        public void HacerVolar(IAveVoladora ave)
        {
            ave.Volar();
        }

        public void HacerNadar(IAveNadadora ave)
        {
            ave.Nadar();
        }
    }
}
