// --------------------------------------------------
// 17. FUNCIONES ASÍNCRONAS
// Úsalas para: ejecutar operaciones que pueden
// tardar sin bloquear el flujo normal del programa.
// --------------------------------------------------

static async Task<string> ObtenerMensajeAsync()
{
    await Task.Delay(1000);

    return "Operación terminada";
}

// Llamada desde un método async:
string respuesta = await ObtenerMensajeAsync();
Console.WriteLine(respuesta);