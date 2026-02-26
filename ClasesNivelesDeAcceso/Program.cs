using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesNivelesDeAcceso
{
    internal class Program
    {
        // crear una clase Coche
        class Coche
        {
            // atributo público
            public string Marca;

            public string Modelo;

            // atributo privado
            private string Placa;
        }

        class Animal
        {
            // atributo publico
            public string nombre;

            public int edad;

            // atributo protegido
            protected string Especie;
        }

        // clase hija
        class Perro : Animal // aplica la herencia
        {
            // atributos
            public string raza;

            // constructor -> __init__
            public Perro()
            {
                base.Especie = "Canis lupus familiaris";
            }                       

            public void MostrarEspecie()
            {
                // mostrar la propiedad protegida de la clase padre
                Console.WriteLine($"El perro {base.nombre} es de la especie {base.Especie} y su raza es {raza}");
            }

        }

        class Gato : Animal
        {
            // atributos
            public string raza;

            // constructor -> __init__
            public Gato()
            {
                base.Especie = "Felis catus";
            }

            public void MostrarEspecie()
            {
                // mostrar la propiedad protegida de la clase padre
                Console.WriteLine($"El gato {base.nombre} es de la especie {base.Especie} y su raza es {raza}");
            }
        }


        static void Main(string[] args)
        {
            ImplementacionClaseCoche();
            ImplementacionClasePerro();
        }

        static void ImplementacionClasePerro()
        {
            // instancia de mi clase Perro
            Perro perro = new Perro();

            Console.WriteLine("Ingrese un nombre para el perro: ");
            string nombrePerro = Console.ReadLine();

            Console.WriteLine("Ingrese la edad del perro: ");
            int edadPerro = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese la raza del perro: ");
            string razaPerro = Console.ReadLine();

            perro.nombre = nombrePerro;
            perro.edad = edadPerro;
            //perro.Especie = especiePerro; // es un atributo protegido
            perro.raza = razaPerro;

            perro.MostrarEspecie();

        }

        static void ImplementacionClaseCoche()
        {
            // crear un objeto coche

            Coche coche = new Coche(); // una instancia, un objeto

            Console.WriteLine("Ingrese una marca: ");
            string marca = Console.ReadLine();

            Console.WriteLine("Ingrese un modelo: ");
            string modelo = Console.ReadLine();

            Console.WriteLine("Ingrese el numero de placa: ");
            string placa = Console.ReadLine();

            // asignar los valores a sus respetivos atributos

            coche.Marca = marca;
            coche.Modelo = modelo;
            // coche.Placa = placa; // no es accesible ya que es un atributo privado


            Console.WriteLine($"Marca: {coche.Marca}\nModelo: {coche.Modelo}");
        }
    }
}
