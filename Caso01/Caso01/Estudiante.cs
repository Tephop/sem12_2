using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace Caso01
{
    internal class Estudiante
    {
        byte[] edades = new byte[0];
        int pos = 0;

        public void registrar()
        {
            byte ed;
            while (true)
            {
                Console.Write("\nIngrese una edad: ");
                if (byte.TryParse(Console.ReadLine(), out ed) & ed >= 14 & ed <= 120)
                    break;
                else Console.WriteLine("Ingrese una edad valida!\n");
            }
            Array.Resize(ref edades, edades.Length+1);
            edades[pos] = ed;
            pos++;
            Console.WriteLine("\nEdad registrada correctamente");
        }
        public void mostrar()
        {
            Console.Write("\nPOST\tEDAD\n");
            for (int i = 0; i < edades.Length; i++)
            {
                Console.Write(i + "\t" + edades[i]);
            }
        }
        public void eliminar()
        {
            Console.Write("\nIngrese la edad a eliminar: ");
            byte eli=byte.Parse(Console.ReadLine());

            int indice = -1;

            for(int i = 0;i < edades.Length;i++)
            {
                if (edades[i] == eli)
                    indice = 1;
            }
            if (indice != -1)
            {
                for(int j=indice; j< edades.Length-1; j++)
                {
                    edades[j] = edades[j + 1];
                }
                Array.Resize(ref edades, edades.Length - 1);
                pos--;
                Console.WriteLine("\nEdad eliminada correctamente");
            }
            else Console.WriteLine("No existe. No se puede eliminar\n");
        }
        public void ordenar()
        {
            for (int i = 0;i < edades.Length; i++)
            {
                for(int j=0; j<edades.Length-1-i; j++)
                {
                    if (edades[i] < edades[j+1])
                    {
                        byte temp = edades[i];
                        edades[j] = edades[j + 1];
                        edades[j+1] = temp;
                    }
                }
            }
            Console.WriteLine("\nSe ordeno corretcamente");
        }
    }
}
