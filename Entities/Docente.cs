namespace GestionEstudiantes.Entities;

public class Docente
{
    public string Nombre { get; set; } = string.Empty;
    public List<Asignatura> Asignaturas { get; } = new();

    public OperationResult AgregarAsignatura(Asignatura asignatura)
    {
        //Big (O): O(n) - verifica que el código no esté repetido
        if (Asignaturas.Any(a => a.Codigo.Equals(asignatura.Codigo, StringComparison.OrdinalIgnoreCase)))
            return OperationResult.Fail($"Ya existe una asignatura con el código {asignatura.Codigo}.");

        Asignaturas.Add(asignatura);
        return OperationResult.Ok("Asignatura creada correctamente.", asignatura);
    }

    public Asignatura? BuscarAsignatura(string codigo)
    {
        //Big (O): O(n) - búsqueda lineal por código
        return Asignaturas.FirstOrDefault(a => a.Codigo.Equals(codigo, StringComparison.OrdinalIgnoreCase));
    }
}
