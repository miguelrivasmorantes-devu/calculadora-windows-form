using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraForm
{
    internal enum Operacion { Sumar, Restar, Multiplicar, Dividir, CalcularPorcentaje };

    internal class Calculadora
    {
        internal decimal Buffer;
        internal enum Moneda { Euros, Dolares };

        internal uint NumeroDecimales = 2;

        private Operacion? operacionInterna;

        internal Operacion? OperacionActual
        {
            get { 
                return operacionInterna;
            }
            set {
                Limpiar();
                Operando1 = Buffer;
                operacionInterna = value;
            }
        }

        internal decimal Operando1;

        internal decimal Operando2;

        internal decimal Resultado;

        internal const decimal CambioEuro = 66.386m;

        internal void Calcular()
        {
        }

        internal void Calcular(Operacion op)
        {
            switch (op)
            {
                case Operacion.Sumar:
                    Console.WriteLine(Operando1 + Operando2);
                    break;

                case Operacion.Restar:
                    Console.WriteLine(Operando1 - Operando2);
                    break;

                case Operacion.Multiplicar:
                    Console.WriteLine(Operando1 * Operando2);
                    break;

                case Operacion.Dividir:
                    if (Operando2 == 0)
                    {
                        Console.WriteLine("No se puede dividir por cero.");
                    }
                    else
                    {
                        Console.WriteLine(Operando1 / Operando2);
                    }
                    break;

                case Operacion.CalcularPorcentaje:
                    Console.WriteLine((Operando1 * Operando2) / 100);
                    break;

                default:
                    Console.WriteLine("Operación no válida.");
                    break;
            }
        }

        internal void Limpiar()
        {
            this.Operando1 = 0;
            this.Operando2 = 0;
            this.operacionInterna = null;
        }
    }
}
