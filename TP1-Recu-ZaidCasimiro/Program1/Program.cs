using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

/*
Realizar un programa en consola que represente una simulación de vehículos circulando
por una autopista de varios carriles, utilizando el símbolo > (o =) para representar cada vehículo.

Definir una clase Configuracion con los parámetros de la simulación.
Definir una clase Vehiculo con posición, velocidad y métodos para mostrarse, borrarse y desplazarse.
Usar List<Vehiculo> para administrar los vehículos.
Evitar colisiones y permitir cambios de carril.
Generar vehículos con distintas velocidades.
Eliminar vehículos al llegar al final.
Generar nuevos vehículos aleatoriamente sin superposiciones.
Ejecutar la simulación continuamente con animación.
*/

namespace Program1
{
    public class Configuracion
    {
        public int Carriles;
        public int Largo;
        public int Velocidad;
        public int MaxVehiculos;

        public Configuracion(int carriles, int largo, int velocidad, int maxVehiculos)
        {
            Carriles = carriles;
            Largo = largo;
            Velocidad = velocidad;
            MaxVehiculos = maxVehiculos;
        }
    }

    public class Vehiculo
    {
        public int Carril;
        public int Columna;
        public int Velocidad;
        public int Contador;
        public string Simbolo = ">";

        public Vehiculo(int carril, int columna, int velocidad)
        {
            Carril = carril;
            Columna = columna;
            Velocidad = velocidad;
            Contador = 0;
        }

        public void Mostrar()
        {
            Console.SetCursorPosition(Columna, Carril);
            Console.Write(Simbolo);
        }

        public void Borrar()
        {
            Console.SetCursorPosition(Columna, Carril);
            Console.Write(' ');
        }

        public void DesplazarDerecha()
        {
            Columna++;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            Configuracion config = new Configuracion(4, 50, 80, 10);

            List<Vehiculo> vehiculos = new List<Vehiculo>();
            Random rnd = new Random();

            while (true)
            {
                if (vehiculos.Count < config.MaxVehiculos && rnd.Next(100) < 30)
                {
                    int carril = rnd.Next(config.Carriles);
                    int velocidad = rnd.Next(1, 4);
                    bool ocupado = false;

                    foreach (Vehiculo v in vehiculos)
                    {
                        if (v.Carril == carril && v.Columna == 0)
                        {
                            ocupado = true;
                        }
                    }

                    if (!ocupado)
                    {
                        vehiculos.Add(new Vehiculo(carril, 0, velocidad));
                    }
                }

                foreach (Vehiculo v in vehiculos)
                {
                    v.Borrar();
                }

                for (int i = 0; i < vehiculos.Count; i++)
                {
                    Vehiculo v = vehiculos[i];

                    if (v.Contador > 0)
                    {
                        v.Contador--;
                        continue;
                    }

                    if (v.Columna >= config.Largo - 1)
                    {
                        vehiculos.RemoveAt(i);
                        i--;
                        continue;
                    }

                    bool ocupado = false;

                    foreach (Vehiculo otro in vehiculos)
                    {
                        if (otro != v &&
                            otro.Carril == v.Carril &&
                            otro.Columna == v.Columna + 1)
                        {
                            ocupado = true;
                        }
                    }

                    if (!ocupado)
                    {
                        v.DesplazarDerecha();
                    }
                    else
                    {
                        bool cambio = false;

                        if (v.Carril > 0)
                        {
                            bool libre = true;

                            foreach (Vehiculo otro in vehiculos)
                            {
                                if (otro.Carril == v.Carril - 1 &&
                                    otro.Columna == v.Columna + 1)
                                {
                                    libre = false;
                                }
                            }

                            if (libre)
                            {
                                v.Carril--;
                                v.DesplazarDerecha();
                                cambio = true;
                            }
                        }

                        if (!cambio && v.Carril < config.Carriles - 1)
                        {
                            bool libre = true;

                            foreach (Vehiculo otro in vehiculos)
                            {
                                if (otro.Carril == v.Carril + 1 &&
                                    otro.Columna == v.Columna + 1)
                                {
                                    libre = false;
                                }
                            }

                            if (libre)
                            {
                                v.Carril++;
                                v.DesplazarDerecha();
                            }
                        }
                    }

                    v.Contador = 4 - v.Velocidad;
                }

                foreach (Vehiculo v in vehiculos)
                {
                    v.Mostrar();
                }

                Thread.Sleep(config.Velocidad);
            }
        }
    }
}
