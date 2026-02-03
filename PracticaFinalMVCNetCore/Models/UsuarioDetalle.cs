namespace PracticaFinalMVCNetCore.Models
{
    public class UsuarioDetalle
    {
        public int IDUSUARIO { get; set; }
        public string NOMBRE { get; set; }
        public string APELLIDOS { get; set; }
        public string EMAIL { get; set; }
        public string IMAGEN { get; set; }
        public string NOMBRE_CURSO { get; set; }
        public string NOMBRE_ACTIVIDAD { get; set; }
        public DateTime? FECHA_EVENTO { get; set; }
        public bool QUIERE_SER_CAPITAN { get; set; }
    }
}
