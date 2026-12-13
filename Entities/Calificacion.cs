namespace GestionEstudiantes.Entities;

public enum TipoEvaluacion
{
    Examen,
    Practica
}

public class Calificacion
{
    public string Nombre { get; set; } = string.Empty;
    public TipoEvaluacion Tipo { get; set; }
    public double Nota { get; set; }

    public override string ToString()
    {
        //Big (O): O(1) - solo formatea los valores
        return $"{Tipo}: {Nombre} - Nota: {Nota:F2}";
    }
}
