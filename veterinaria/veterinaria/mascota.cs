using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace veterinaria
{
    internal class Mascota
    {
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public virtual void RealizarExamen()
        {
            Console.WriteLine($"realizando chequeo general a {Nombre}...");
        }
    }

    public class Perro : Mascota
    {
        public bool EsEntrenado {  get; set; }

        public override void RealizarExamen()
        {
            Console.WriteLine($"[Canino] Revisando articulaciones y vacunas de {Nombre}");
        }
    }

    public class Gato : Mascota 
    {
        public override void RealizarExamen()
        {
            Console.WriteLine($"[Felino] revisando reflejos y pelaje de {Nombre}");
        }
    }




}

