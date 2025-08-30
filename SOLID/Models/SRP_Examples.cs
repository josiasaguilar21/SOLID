using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciplesExamples
{
    
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Email { get; set; }
    }

    public class UsuarioRepository
    {
        public void GuardarUsuario(Usuario usuario)
        {
            Console.WriteLine($"Usuario {usuario.Nombre} guardado en BD");
        }
    }

    public class EmailService
    {
        public void EnviarEmail(string email, string mensaje)
        {
            Console.WriteLine($"Email enviado a {email}: {mensaje}");
        }
    }
}
