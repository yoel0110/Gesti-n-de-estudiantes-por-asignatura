namespace GestionEstudiantes.Entities;

public class OperationResult
{
    public string Message { get; set; } = string.Empty;
    public bool Success { get; set; }
    public dynamic? Data { get; set; }

    public static OperationResult Ok(string message, dynamic? data = null)
    {
        //Big (O): O(1) - solo crea el objeto de respuesta
        return new OperationResult { Message = message, Success = true, Data = data };
    }

    public static OperationResult Fail(string message)
    {
        //Big (O): O(1) - solo crea el objeto de respuesta
        return new OperationResult { Message = message, Success = false };
    }
}
