using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaBancario
{
    internal class Program
    {

        // 2 clases que representan la entidad Cliente y Cuenta

        class Cliente
        {
            // atributos de un cliente
            private string nombre;
            private string apellido;
            private string documento;
            private int edad;
            private string direccion;

            // constructor
            //public Cliente() // constructor vacio
            //{

            //}

            public Cliente(string _nombre, string _apellido, string _documento, int _edad, string _direccion = "N/A")
            {
                nombre = _nombre;
                apellido = _apellido;
                documento = _documento;
                edad = _edad;
                direccion = _direccion; // self -> __init__ en Python; this -> constructor en C#
            }

            // comportamientos

            public void MostrarInformacion()
            {
                Console.WriteLine($"Nombre: {nombre}\nApellido: {apellido}\nEdad: {edad}");
            }

            // getter and setter


        }

        class Cuenta
        {

        }

        static void Main(string[] args)
        {
            Cliente cliente = new Cliente("Juan", "Jimenez", "00509850-1", 19);

            cliente.MostrarInformacion();   
        }
    }
}
