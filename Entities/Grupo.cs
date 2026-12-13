namespace GestionEstudiantes.Entities;

public class Grupo
{
    public string Nombre { get; set; } = string.Empty;
    public List<Estudiante> Estudiantes { get; } = new();

    public OperationResult AgregarEstudiante(Estudiante estudiante)
    {
        //Big (O): O(n) - verifica si el carnet ya existe en el grupo
        if (Estudiantes.Any(e => e.Carnet.Equals(estudiante.Carnet, StringComparison.OrdinalIgnoreCase)))
            return OperationResult.Fail($"Ya existe un estudiante con el carnet {estudiante.Carnet} en el grupo.");

        Estudiantes.Add(estudiante);
        return OperationResult.Ok("Estudiante agregado al grupo.", estudiante);
    }

    public Estudiante? BuscarEstudiante(string carnet)
    {
        //Big (O): O(n) - búsqueda lineal por carnet
        return Estudiantes.FirstOrDefault(e => e.Carnet.Equals(carnet, StringComparison.OrdinalIgnoreCase));
    }

    public List<Estudiante> ObtenerListado()
    {
        //Big (O): O(1) - devuelve la lista existente
        return Estudiantes;
    }

    public OperationResult PorcentajeAprobados()
    {
        //Big (O): O(n * m) - por cada estudiante recorre sus calificaciones
        if (Estudiantes.Count == 0)
            return OperationResult.Fail("El grupo no tiene estudiantes.");

        int aprobados = 0;
        foreach (Estudiante estudiante in Estudiantes)
        {
            if (estudiante.EstaAprobado())
                aprobados++;
        }

        double porcentaje = aprobados * 100.0 / Estudiantes.Count;
        return OperationResult.Ok(
            $"Porcentaje de aprobados: {porcentaje:F2}% ({aprobados} de {Estudiantes.Count}).",
            porcentaje);
    }
}
