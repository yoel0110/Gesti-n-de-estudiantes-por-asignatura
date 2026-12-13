namespace GestionEstudiantes.Entities;

public abstract class Persona
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;

    public abstract string MostrarInformacion();
}
