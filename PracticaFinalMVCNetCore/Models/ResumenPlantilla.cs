namespace PracticaFinalMVCNetCore.Models
{
    public class ResumenPlantilla
    {
        public int MaximoSalario { get; set; }
        public int SumaSalarial { get; set; }
        public double MediaSalarial { get; set; }
        public List<Empleado> Empleados { get; set; }
    }
}
