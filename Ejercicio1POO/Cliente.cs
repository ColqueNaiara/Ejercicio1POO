using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1POO
{
    public class Cliente
    {
        //Campos
        private int id;
        private string nombre;

        //Propiedades
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public decimal Credito {  get; set; }

        //Métodos
        public void Comprar(decimal monto)
        {
            this.Credito = monto;
        }
        public void Vender(decimal monto)
        {
            this.Credito += monto;
        }
    }
}
