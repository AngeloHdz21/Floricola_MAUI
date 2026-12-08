namespace ExamenAppsMoviles_HernandezAngelo.Models
{
    public class Variedad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public double LongitudMinCm { get; set; }
        public double LongitudMaxCm { get; set; }

        public string DescripcionRango => $"{Nombre} ({Color}) [{LongitudMinCm}-{LongitudMaxCm} cm]";
    }
}
