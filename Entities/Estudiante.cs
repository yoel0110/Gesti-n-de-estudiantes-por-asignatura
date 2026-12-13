namespace GestionEstudiantes.Entities;

public abstract class Estudiante : Persona
{
    public string Carnet { get; set; } = string.Empty;
    public List<Calificacion> Calificaciones { get; } = new();

    public abstract string TipoEstudiante { get; }

    public virtual double CalcularNotaFinal()
    {
        //Big (O): O(n) - recorre todas las calificaciones del estudiante
        if (Calificaciones.Count == 0)
            return 0;

        double suma = 0;
        foreach (Calificacion calificacion in Calificaciones)
            suma += calificacion.Nota;

        return suma / Calificaciones.Count;
    }

    public OperationResult RegistrarCalificacion(Calificacion calificacion)
    {
        //Big (O): O(1) - agrega la calificación al final de la lista
        if (calificacion.Nota < 0 || calificacion.Nota > 100)
            return OperationResult.Fail("La nota debe estar entre 0 y 100.");

        Calificaciones.Add(calificacion);
        return OperationResult.Ok("Calificación registrada correctamente.", calificacion);
    }

    public bool EstaAprobado()
    {
        //Big (O): O(n) - depende del cálculo de la nota final
        return CalcularNotaFinal() >= 70;
    }

    public string ObtenerEstado()
    {
        //Big (O): O(n) - depende del cálculo de la nota final
        return EstaAprobado() ? "Aprobado" : "Reprobado";
    }
}
