// 28. CASO DE PRUEBA (TEST CASE)
[Test]
public void NombreDelCaso()
{
    // Ejecutar prueba
}

// 29. PREPARACIÓN (ARRANGE)
var objeto = new NombreClase();

// 30. EJECUCIÓN (ACT)
var resultado = objeto.Metodo();

// 31. VERIFICACIÓN (ASSERT)
Assert.AreEqual(valorEsperado, resultado);

// 32. PRUEBA DE EXCEPCIÓN
Assert.Throws<Exception>(() => objeto.Metodo());

// 33. PRUEBA DE VALORES MÚLTIPLES (PARAMETRIZADA)
[TestCase(2, 4)]
[TestCase(3, 6)]
public void NombreDelCaso(int entrada, int esperado)
{
    var resultado = objeto.Metodo(entrada);
    Assert.AreEqual(esperado, resultado);
}

// 34. PRUEBA DE LÍMITES (BOUNDARY)
[TestCase(0)]
[TestCase(1)]
[TestCase(100)]
public void ProbarLimites(int valor)
{
    Assert.That(objeto.Metodo(valor), Is.EqualTo(esperado));
}

// 35. CONFIGURACIÓN INICIAL (SETUP)
[SetUp]
public void Configurar()
{
    // Preparar entorno
}

// 36. LIMPIEZA FINAL (TEARDOWN)
[TearDown]
public void Limpiar()
{
    // Liberar recursos
}