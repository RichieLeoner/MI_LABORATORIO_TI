using System;
using Xunit;

// ==========================================
// 33. TEST — CASO DE PRUEBA
// ==========================================

// Sintaxis C#:
// [Fact] public void Nombre_Prueba() { instrucciones; Assert.Equal(esperado, obtenido); }

// Ejemplo ejecutable:
public class CalculadoraTests
{
    [Fact]
    public void Sumar_DosNumeros_RetornaResultado()
    {
        int resultado = 10 + 5;
        Assert.Equal(15, resultado); // PASS
    }
}


// ==========================================
// 34. ASSERT — VERIFICAR RESULTADOS
// ==========================================

// Sintaxis C#:
// Assert.Equal(resultadoEsperado, resultadoObtenido);

// Ejemplo ejecutable:
public class AssertTests
{
    [Fact]
    public void Verificar_Suma()
    {
        int resultado = 10 + 5;
        Assert.Equal(15, resultado); // PASS
    }
}


// ==========================================
// 35. THEORY — PRUEBAS CON MÚLTIPLES DATOS
// ==========================================

// Sintaxis C#:
// [Theory] [InlineData(dato, esperado)] public void Nombre(tipo dato, tipo esperado) { Assert.Equal(esperado, resultado); }

// Ejemplo ejecutable:
public class TheoryTests
{
    [Theory]
    [InlineData(2, 4)]
    [InlineData(3, 6)]
    [InlineData(5, 10)]
    public void Duplicar_Numero(int numero, int esperado)
    {
        Assert.Equal(esperado, numero * 2); // PASS
    }
}


// ==========================================
// 36. SETUP — PREPARAR PRUEBAS (NUNIT)
// ==========================================

// Sintaxis C#:
// [SetUp] public void Preparar() { inicializacion; }

// Ejemplo ejecutable:
using NUnit.Framework;

[TestFixture]
public class SetupTests
{
    private int numero;

    [SetUp]
    public void Preparar()
    {
        numero = 10;
    }

    [Test]
    public void Verificar_Numero()
    {
        Assert.That(numero, Is.EqualTo(10)); // PASS
    }
}


// ==========================================
// 37. TEARDOWN — LIMPIAR PRUEBAS (NUNIT)
// ==========================================

// Sintaxis C#:
// [TearDown] public void Limpiar() { limpieza; }

// Ejemplo ejecutable:
[TestFixture]
public class TeardownTests
{
    private string dato;

    [SetUp]
    public void Preparar()
    {
        dato = "Prueba";
    }

    [TearDown]
    public void Limpiar()
    {
        dato = null;
    }

    [Test]
    public void Verificar_Dato()
    {
        Assert.That(dato, Is.EqualTo("Prueba")); // PASS
    }
}


// ==========================================
// 38. TEST CASE — CASOS CON DATOS (NUNIT)
// ==========================================

// Sintaxis C#:
// [TestCase(dato, esperado)] public void Nombre(tipo dato, tipo esperado) { Assert.That(resultado, Is.EqualTo(esperado)); }

// Ejemplo ejecutable:
[TestFixture]
public class TestCaseTests
{
    [TestCase(2, 4)]
    [TestCase(3, 6)]
    [TestCase(5, 10)]
    public void Duplicar_Numero(int numero, int esperado)
    {
        Assert.That(numero * 2, Is.EqualTo(esperado)); // PASS
    }
}


// ==========================================
// 39. MOCK — SIMULAR DEPENDENCIAS (MOQ)
// ==========================================

// Sintaxis C#:
// var mock = new Mock<INombre>();
// mock.Setup(x => x.Metodo()).Returns(resultado);

// Ejemplo ejecutable:
using Moq;

public interface IUsuario
{
    string ObtenerNombre();
}

public class MockTests
{
    [Fact]
    public void Obtener_Usuario_RetornaNombre()
    {
        var mock = new Mock<IUsuario>();
        mock.Setup(x => x.ObtenerNombre()).Returns("Ana");

        Assert.Equal("Ana", mock.Object.ObtenerNombre()); // PASS
    }
}


// ==========================================
// 40. TEST FIXTURE — GRUPO DE PRUEBAS (NUNIT)
// ==========================================

// Sintaxis C#:
// [TestFixture] public class NombreTests { [Test] public void Nombre() { Assert.That(resultado, Is.EqualTo(esperado)); } }

// Ejemplo ejecutable:
[TestFixture]
public class FixtureTests
{
    [Test]
    public void Sumar_DosNumeros()
    {
        Assert.That(10 + 5, Is.EqualTo(15)); // PASS
    }

    [Test]
    public void Multiplicar_DosNumeros()
    {
        Assert.That(10 * 5, Is.EqualTo(50)); // PASS
    }
}