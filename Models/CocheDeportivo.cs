using MvcNetCoreLinqToSqlInjection.Interfaces;

namespace MvcNetCoreLinqToSqlInjection.Models
{
    public class CocheDeportivo : ICoche
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Imagen { get; set; }
        public int Velocidad { get; set; }
        public int VelocidadMaxima { get; set; }

        public CocheDeportivo()
        {
            this.Marca = "Shelby";
            this.Modelo = "GT500";
            this.Imagen = "gt500.png";
            this.Velocidad = 0;
            this.VelocidadMaxima = 290;
        }

        public void Acelerar()
        {
            this.Velocidad += 60;
            if (this.Velocidad >= this.VelocidadMaxima)
            {
                this.Velocidad = this.VelocidadMaxima;
            }
        }

        public void Frenar()
        {
            this.Velocidad -= 10;
            if (this.Velocidad <= 0)
            {
                this.Velocidad = 0;
            }
        }
    }
}
