namespace ProyectoIntegrador.Modelos
{
    public class Usuario
    {
        public string NombreUsuario { get; set; } = "";
        public string Hash { get; set; } = "";
        public string Salt { get; set; } = "";
        public int Iteraciones { get; set; } = 600000;
        public int IntentosFallidos { get; set; }
        public DateTime? BloqueadoHasta { get; set; }
        public string HashRecuperacion { get; set; } = "";
        public int IntentosRecuperacion { get; set; }
        public DateTime? RecuperacionBloqueadaHasta { get; set; }
    }
}