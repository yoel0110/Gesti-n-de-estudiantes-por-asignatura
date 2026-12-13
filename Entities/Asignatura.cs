namespace GestionEstudiantes.Entities;

public class Asignatura
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public List<Grupo> Grupos { get; } = new();

    public OperationResult AgregarGrupo(string nombre)
    {
        //Big (O): O(n) - verifica que el grupo no exista en la asignatura
        if (Grupos.Any(g => g.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            return OperationResult.Fail($"El grupo {nombre} ya existe en la asignatura.");

        Grupo grupo = new() { Nombre = nombre };
        Grupos.Add(grupo);
        return OperationResult.Ok("Grupo creado correctamente.", grupo);
    }

    public Grupo? BuscarGrupo(string nombre)
    {
        //Big (O): O(n) - búsqueda lineal por nombre
        return Grupos.FirstOrDefault(g => g.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    }
}
