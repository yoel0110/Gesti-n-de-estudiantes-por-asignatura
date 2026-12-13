namespace GestionEstudiantes.Entities;

public class EstudianteDistancia : Estudiante
{
    public override string TipoEstudiante => "A distancia";

    public override string MostrarInformacion()
    {
        //Big (O): O(n) - calcula la nota final para mostrar el estado
        return $"Carnet: {Carnet} | {Nombre} {Apellido} | Tipo: {TipoEstudiante} | " +
               $"Nota final: {CalcularNotaFinal():F2} | Estado: {ObtenerEstado()}";
    }
}
