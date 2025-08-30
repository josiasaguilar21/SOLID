using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesExamples
{
    
    public interface IRepositorio
    {
        void Guardar(string datos);
        string Leer();
    }

    public class RepositorioBaseDatos : IRepositorio
    {
        public void Guardar(string datos)
        {
            Console.WriteLine($"Guardando en base de datos: {datos}");
        }

        public string Leer()
        {
            Console.WriteLine("Leyendo de base de datos");
            return "Datos de BD";
        }
    }

    public class ServicioDatos
    {
        private readonly IRepositorio _repositorio;

        public ServicioDatos(IRepositorio repositorio)
        {
            _repositorio = repositorio;
        }

        public void ProcesarDatos(string datos)
        {
            _repositorio.Guardar(datos);
            var datosLeidos = _repositorio.Leer();
            Console.WriteLine($"Datos procesados: {datosLeidos}");
        }
    }
}
