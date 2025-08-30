using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesExamples
{
    
    public interface ISerHumano
    {
        void Comer();
        void Dormir();
    }

    public interface ITrabajador
    {
        void Trabajar();
    }

    public interface IProgramador : ISerHumano, ITrabajador
    {
        void Programar();
    }

    public interface IDiseñador : ISerHumano, ITrabajador
    {
        void Diseñar();
    }

    public class Programador : IProgramador
    {
        public void Comer() { Console.WriteLine("Programador comiendo"); }
        public void Dormir() { Console.WriteLine("Programador durmiendo"); }
        public void Trabajar() { Console.WriteLine("Programador trabajando"); }
        public void Programar() { Console.WriteLine("Programador programando"); }
    }

    public class Diseñador : IDiseñador
    {
        public void Comer() { Console.WriteLine("Diseñador comiendo"); }
        public void Dormir() { Console.WriteLine("Diseñador durmiendo"); }
        public void Trabajar() { Console.WriteLine("Diseñador trabajando"); }
        public void Diseñar() { Console.WriteLine("Diseñador diseñando"); }
    }
}
