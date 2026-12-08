namespace ExamenAppsMoviles_HernandezAngelo.Models
{
    public class BoncheDetalle : Bonche
    {
        public string VariedadNombre { get; set; } = string.Empty;
        public string VariedadColor { get; set; } = string.Empty;
        public string CodigoEtiqueta { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;

        public string EstadoTexto => Rechazado ? $"Rechazado: {CausaRechazo}" : "Aprobado";
    }
}
