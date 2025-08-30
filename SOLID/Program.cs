// See https://aka.ms/new-console-template for more information
using System.IO;
using System;

namespace SolidPrinciplesExamples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== PRINCIPIOS SOLID EJEMPLOS ===");

            // SRP Ejemplo
            Console.WriteLine("\n1. PRINCIPIO DE RESPONSABILIDAD ÚNICA:");
            var usuario = new Usuario { Nombre = "Juan", Email = "juan@email.com" };
            var usuarioRepository = new UsuarioRepository();
            var emailService = new EmailService();

            usuarioRepository.GuardarUsuario(usuario);
            emailService.EnviarEmail(usuario.Email, "Bienvenido!");

            // OCP Ejemplo
            Console.WriteLine("\n2. PRINCIPIO ABIERTO/CERRADO:");
            var calculadora = new CalculadoraArea();
            var circulo = new Circulo { Radio = 5 };
            var cuadrado = new Cuadrado { Lado = 4 };

            Console.WriteLine($"Área círculo: {calculadora.CalcularArea(circulo)}");
            Console.WriteLine($"Área cuadrado: {calculadora.CalcularArea(cuadrado)}");

            // LSP Ejemplo
            Console.WriteLine("\n3. PRINCIPIO DE SUSTITUCIÓN DE LISKOV:");
            var programaAves = new ProgramaAves();
            var pato = new Pato();

            programaAves.HacerNadar(pato);

            var pingüino = new Pinguino();
            programaAves.HacerNadar(pingüino);

            // ISP Ejemplo
            Console.WriteLine("\n4. PRINCIPIO DE SEGREGACIÓN DE INTERFACES:");
            var programador = new Programador();
            programador.Programar();

            var diseñador = new Diseñador();
            diseñador.Diseñar();

            // DIP Ejemplo
            Console.WriteLine("\n5. PRINCIPIO DE INVERSIÓN DE DEPENDENCIAS:");
            var repositorio = new RepositorioBaseDatos();
            var servicio = new ServicioDatos(repositorio);
            servicio.ProcesarDatos("Información importante");

            Console.WriteLine("\nEjecución completada!");
        }
    }
}