using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2._8
{
    internal class ColaArreglo
    {
        private int[] datos;
        private int frente;
        private int final;  
        private int capacidad; 
        private int count;
        public ColaArreglo(int maximo)
        {
            capacidad = maximo;
            datos = new int[capacidad];
            frente = 0;
            final = -1; 
            count = 0;
        }

        public bool EstaVacia()
        {
            return count == 0;
        }

        public bool EstaLlena()
        {
            return count == capacidad;
        }

        public void Insertar(int numero)
        {
            if (EstaLlena())
            {
                throw new Exception("Error: La cola está llena.");
            }

            final = (final + 1) % capacidad;
            datos[final] = numero;
            count++;
        }

        public int Eliminar()
        {
            if (EstaVacia())
            {
                throw new Exception("Error: La cola está vacía.");
            }

            int valorEliminado = datos[frente];
            datos[frente] = 0; 
            frente = (frente + 1) % capacidad;
            count--;

            return valorEliminado;
        }

        public string MostrarEstado()
        {
            if (EstaVacia())
            {
                return "[Cola Vacía]";
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("[ ");
            for (int i = 0; i < count; i++)
            {
                int indice = (frente + i) % capacidad;
                sb.Append(datos[indice]);
                if (i < count - 1)
                {
                    sb.Append(", ");
                }
            }
            sb.Append(" ]");

            return sb.ToString();
        }
    }
}
