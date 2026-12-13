using System.Globalization;
using System.Text;
using GestionEstudiantes.Entities;

Console.OutputEncoding = Encoding.UTF8;

Docente docente = new() { Nombre = LeerTexto("Nombre del docente: ") };
bool salir = false;

while (!salir)
{
    if (Console.IsOutputRedirected)
        Console.WriteLine();
    else
        Console.Clear();

    Console.WriteLine("=== Gestión de estudiantes por asignatura ===");
    Console.WriteLine($"Docente: {docente.Nombre}");
    Console.WriteLine("1. Crear asignatura");
    Console.WriteLine("2. Crear grupo en una asignatura");
    Console.WriteLine("3. Agregar estudiante a un grupo");
    Console.WriteLine("4. Registrar calificación");
    Console.WriteLine("5. Mostrar listado de calificaciones por grupo");
    Console.WriteLine("6. Calcular porcentaje de aprobados por grupo");
    Console.WriteLine("0. Salir");
    Console.WriteLine();

    switch (LeerEntero("Seleccione una opción: ", 0, 6))
    {
        case 1:
            CrearAsignatura(docente);
            break;
        case 2:
            CrearGrupo(docente);
            break;
        case 3:
            AgregarEstudiante(docente);
            break;
        case 4:
            RegistrarCalificacion(docente);
            break;
        case 5:
            MostrarListado(docente);
            break;
        case 6:
            MostrarPorcentajeAprobados(docente);
            break;
        default:
            salir = true;
            break;
    }

    if (!salir && !Console.IsInputRedirected)
    {
        Console.WriteLine();
        Console.WriteLine("Presione una tecla para continuar...");
        Console.ReadKey(true);
    }
}

static void CrearAsignatura(Docente docente)
{
    string codigo = LeerTexto("Código de la asignatura: ");
    string nombre = LeerTexto("Nombre de la asignatura: ");

    OperationResult resultado = docente.AgregarAsignatura(new Asignatura
    {
        Codigo = codigo,
        Nombre = nombre
    });

    MostrarResultado(resultado);
}

static void CrearGrupo(Docente docente)
{
    Asignatura? asignatura = SeleccionarAsignatura(docente);
    if (asignatura is null)
        return;

    string nombre = LeerTexto("Nombre del grupo: ");
    MostrarResultado(asignatura.AgregarGrupo(nombre));
}

static void AgregarEstudiante(Docente docente)
{
    Asignatura? asignatura = SeleccionarAsignatura(docente);
    if (asignatura is null)
        return;

    Grupo? grupo = SeleccionarGrupo(asignatura);
    if (grupo is null)
        return;

    int tipo = LeerEntero("Tipo de estudiante (1 = Presencial, 2 = A distancia): ", 1, 2);
    string carnet = LeerTexto("Carnet: ");
    string nombre = LeerTexto("Nombre: ");
    string apellido = LeerTexto("Apellido: ");
    string identificacion = LeerTexto("Identificación: ");

    Estudiante estudiante = tipo == 1
        ? new EstudiantePresencial()
        : new EstudianteDistancia();

    estudiante.Carnet = carnet;
    estudiante.Nombre = nombre;
    estudiante.Apellido = apellido;
    estudiante.Identificacion = identificacion;

    MostrarResultado(grupo.AgregarEstudiante(estudiante));
}

static void RegistrarCalificacion(Docente docente)
{
    Asignatura? asignatura = SeleccionarAsignatura(docente);
    if (asignatura is null)
        return;

    Grupo? grupo = SeleccionarGrupo(asignatura);
    if (grupo is null)
        return;

    Estudiante? estudiante = SeleccionarEstudiante(grupo);
    if (estudiante is null)
        return;

    int tipo = LeerEntero("Tipo de evaluación (1 = Examen, 2 = Práctica): ", 1, 2);
    string nombre = LeerTexto("Nombre de la evaluación: ");
    double nota = LeerDouble("Nota (0 a 100): ", 0, 100);

    Calificacion calificacion = new()
    {
        Nombre = nombre,
        Tipo = tipo == 1 ? TipoEvaluacion.Examen : TipoEvaluacion.Practica,
        Nota = nota
    };

    MostrarResultado(estudiante.RegistrarCalificacion(calificacion));
}

static void MostrarListado(Docente docente)
{
    Asignatura? asignatura = SeleccionarAsignatura(docente);
    if (asignatura is null)
        return;

    Grupo? grupo = SeleccionarGrupo(asignatura);
    if (grupo is null)
        return;

    Console.WriteLine();
    Console.WriteLine($"Asignatura: {asignatura.Nombre} | Grupo: {grupo.Nombre}");
    Console.WriteLine(new string('-', 80));

    if (grupo.Estudiantes.Count == 0)
    {
        Console.WriteLine("El grupo no tiene estudiantes.");
        return;
    }

    //Big (O): O(n * m) - recorre los estudiantes del grupo y sus calificaciones
    foreach (Estudiante estudiante in grupo.ObtenerListado())
    {
        Console.WriteLine(estudiante.MostrarInformacion());

        if (estudiante.Calificaciones.Count == 0)
        {
            Console.WriteLine("   Sin calificaciones registradas.");
            continue;
        }

        foreach (Calificacion calificacion in estudiante.Calificaciones)
            Console.WriteLine($"   {calificacion}");
    }
}

static void MostrarPorcentajeAprobados(Docente docente)
{
    Asignatura? asignatura = SeleccionarAsignatura(docente);
    if (asignatura is null)
        return;

    Grupo? grupo = SeleccionarGrupo(asignatura);
    if (grupo is null)
        return;

    MostrarResultado(grupo.PorcentajeAprobados());
}

static Asignatura? SeleccionarAsignatura(Docente docente)
{
    if (docente.Asignaturas.Count == 0)
    {
        Console.WriteLine("No hay asignaturas registradas.");
        return null;
    }

    Console.WriteLine("Asignaturas registradas:");
    foreach (Asignatura asignatura in docente.Asignaturas)
        Console.WriteLine($"  {asignatura.Codigo} - {asignatura.Nombre}");

    string codigo = LeerTexto("Código de la asignatura: ");
    Asignatura? seleccionada = docente.BuscarAsignatura(codigo);

    if (seleccionada is null)
        Console.WriteLine("No se encontró una asignatura con ese código.");

    return seleccionada;
}

static Grupo? SeleccionarGrupo(Asignatura asignatura)
{
    if (asignatura.Grupos.Count == 0)
    {
        Console.WriteLine("La asignatura no tiene grupos registrados.");
        return null;
    }

    Console.WriteLine("Grupos registrados:");
    foreach (Grupo grupo in asignatura.Grupos)
        Console.WriteLine($"  {grupo.Nombre} ({grupo.Estudiantes.Count} estudiantes)");

    string nombre = LeerTexto("Nombre del grupo: ");
    Grupo? seleccionado = asignatura.BuscarGrupo(nombre);

    if (seleccionado is null)
        Console.WriteLine("No se encontró un grupo con ese nombre.");

    return seleccionado;
}

static Estudiante? SeleccionarEstudiante(Grupo grupo)
{
    if (grupo.Estudiantes.Count == 0)
    {
        Console.WriteLine("El grupo no tiene estudiantes.");
        return null;
    }

    string carnet = LeerTexto("Carnet del estudiante: ");
    Estudiante? estudiante = grupo.BuscarEstudiante(carnet);

    if (estudiante is null)
        Console.WriteLine("No se encontró un estudiante con ese carnet en el grupo.");

    return estudiante;
}

static void MostrarResultado(OperationResult resultado)
{
    Console.ForegroundColor = resultado.Success ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine(resultado.Message);
    Console.ResetColor();
}

static string LeerTexto(string mensaje)
{
    while (true)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(texto))
            return texto.Trim();

        Console.WriteLine("El valor no puede estar vacío.");
    }
}

static int LeerEntero(string mensaje, int minimo, int maximo)
{
    while (true)
    {
        Console.Write(mensaje);
        string texto = Console.ReadLine() ?? string.Empty;

        if (int.TryParse(texto, out int valor) && valor >= minimo && valor <= maximo)
            return valor;

        Console.WriteLine($"Ingrese un número entre {minimo} y {maximo}.");
    }
}

static double LeerDouble(string mensaje, double minimo, double maximo)
{
    while (true)
    {
        Console.Write(mensaje);
        string texto = (Console.ReadLine() ?? string.Empty).Replace(',', '.');

        if (double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor)
            && valor >= minimo && valor <= maximo)
            return valor;

        Console.WriteLine($"Ingrese un número entre {minimo} y {maximo}.");
    }
}
