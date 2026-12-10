using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP1_Recu_ZaidCasimiro
{
    class Configuracion
    {
        private int filas;
        private int columnas;
        private int velocidadBaseAsc;
        private int cantidadMaxBurbujas;

        public int Filas
        {
            set
            {
                filas = value;
            }

            get
            {
                return filas;
            }
        }

        public int Columnas
        {
            set
            {
                columnas = value;
            }

            get
            {
                return columnas;
            }
        }

        public int VelocidadBaseAsc
        {
            set
            {
                velocidadBaseAsc = value;
            }

            get
            {
                return velocidadBaseAsc;
            }
        }

        public int CantidadMaxBurbujas
        {
            set
            {
                cantidadMaxBurbujas = value;
            }

            get
            {
                return cantidadMaxBurbujas;
            }
        }
    }


    class Burbuja
    {
        private int x;
        private int y;
        private int velocidad;

        public int X
        {
            set
            {
                x = value;
            }

            get
            {
                return x;
            }
        }

        public int Y
        {
            set
            {
                y = value;
            }

            get
            {
                return y;
            }
        }

        public int Velocidad
        {
            set
            {
                velocidad = value;
            }

            get
            {
                return velocidad;
            }
        }

        public void mostrar()
        {
            Console.SetCursorPosition(x, y);
            Console.Write("o");
        }

        public void borrar()
        {
            Console.SetCursorPosition(x, y);
            Console.Write(" ");
        }

        public void mover(Random random, int columnas)
        {
            borrar();

            for (int i = 0; i < velocidad; i++)
            {
                if (y > 0)
                {
                    y--;
                }
            }

            int movimiento = random.Next(0, 3);

            if (movimiento == 1 && x > 0)
            {
                x--;
            }
            else if (movimiento == 2 && x < columnas - 1)
            {
                x++;
            }

            mostrar();
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Configuracion configuracion = new Configuracion();

            configuracion.Filas = 25;
            configuracion.Columnas = 60;
            configuracion.VelocidadBaseAsc = 1;
            configuracion.CantidadMaxBurbujas = 10;


            List<Burbuja> burbujas = new List<Burbuja>();

            Random random = new Random();

            Console.CursorVisible = false;


            for (int i = 0; i < configuracion.CantidadMaxBurbujas; i++)
            {
                Burbuja burbuja = new Burbuja();

                burbuja.X = random.Next(0, configuracion.Columnas);
                burbuja.Y = random.Next(1, configuracion.Filas);
                burbuja.Velocidad = random.Next(1, 4);

                bool posicionOcupada = false;

                for (int j = 0; j < burbujas.Count; j++)
                {
                    if (burbujas[j].X == burbuja.X &&
                        burbujas[j].Y == burbuja.Y)
                    {
                        posicionOcupada = true;
                    }
                }

                if (!posicionOcupada)
                {
                    burbujas.Add(burbuja);
                }
            }


            for (int i = 0; i < burbujas.Count; i++)
            {
                burbujas[i].mostrar();
            }


            while (true)
            {
                for (int i = 0; i < burbujas.Count; i++)
                {
                    burbujas[i].mover(random, configuracion.Columnas);
                }


                for (int i = burbujas.Count - 1; i >= 0; i--)
                {
                    if (burbujas[i].Y <= 0)
                    {
                        burbujas[i].borrar();
                        burbujas.RemoveAt(i);
                    }
                }


                if (burbujas.Count < configuracion.CantidadMaxBurbujas)
                {
                    int posibilidad = random.Next(0, 4);

                    if (posibilidad == 0)
                    {
                        Burbuja nuevaBurbuja = new Burbuja();

                        nuevaBurbuja.X = random.Next(0, configuracion.Columnas);
                        nuevaBurbuja.Y = configuracion.Filas - 1;
                        nuevaBurbuja.Velocidad = random.Next(1, 4);

                        bool posicionOcupada = false;

                        for (int i = 0; i < burbujas.Count; i++)
                        {
                            if (burbujas[i].X == nuevaBurbuja.X &&
                                burbujas[i].Y == nuevaBurbuja.Y)
                            {
                                posicionOcupada = true;
                            }
                        }

                        if (!posicionOcupada)
                        {
                            burbujas.Add(nuevaBurbuja);
                            nuevaBurbuja.mostrar();
                        }
                    }
                }


                System.Threading.Thread.Sleep(200);
            }
        }
    }
}