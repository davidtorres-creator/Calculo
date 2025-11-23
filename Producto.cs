using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculo
{
    
    public class Producto
    {
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public Producto(string nombre, decimal precio)
        {
            Nombre = nombre;
            Precio = precio;
        }

        public virtual decimal CalcularDescuento()
        {
            return Precio * 0.05m; 
        }

        public decimal ObtenerPrecioFinal()
        {
            return Precio - CalcularDescuento();
        }
    }


    public class ProductoTecnologia : Producto
    {
        public ProductoTecnologia(string nombre, decimal precio) : base(nombre, precio)
        {
        }

       
        public override decimal CalcularDescuento()
        {
            return Precio * 0.10m;
        }
    }

 
    public class ProductoAlimento : Producto
    {
        public ProductoAlimento(string nombre, decimal precio) : base(nombre, precio)
        {
        }

      
        public override decimal CalcularDescuento()
        {
            return Precio * 0.02m;
        }
    }
}