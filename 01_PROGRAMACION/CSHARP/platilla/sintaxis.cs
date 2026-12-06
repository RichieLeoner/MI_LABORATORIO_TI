// Sintaxis C#: reconocer cómo se traduce esa estructura a C#.
// Ejemplo ejecutable: ver la estructura funcionando con un caso real, con datos, instrucciones y resultados.

// 01. SECUENCIA
instruccion1;
instruccion2;
instruccion3;

// ejemplo:
// aqui

// 02. IF
if (condicion)
{
    instrucciones;
}


// 03. IF / ELSE
if (condicion)
{
    instrucciones1;
}
else
{
    instrucciones2;
}


// 04. IF / ELSE IF / ELSE
if (condicion1)
{
    instrucciones1;
}
else if (condicion2)
{
    instrucciones2;
}
else
{
    instrucciones3;
}


// 05. SWITCH
switch (variable)
{
    case valor1:
        instrucciones1;
        break;

    case valor2:
        instrucciones2;
        break;

    default:
        instruccionesDefault;
        break;
}


// 06. WHILE
inicializacion;

while (condicion)
{
    instrucciones;
    actualizacion;
}


// 07. DO / WHILE
do
{
    instrucciones;
    actualizacion;
}
while (condicion);


// 08. FOR
for (inicializacion; condicion; actualizacion)
{
    instrucciones;
}


// 09. FOREACH
foreach (tipo elemento in coleccion)
{
    instrucciones;
}


// 10. IF ANIDADO
if (condicion1)
{
    if (condicion2)
    {
        instrucciones1;
    }
    else
    {
        instrucciones2;
    }
}
else
{
    instrucciones3;
}


// 11. BUCLES ANIDADOS
for (int i = 0; i < limite1; i++)
{
    for (int j = 0; j < limite2; j++)
    {
        instrucciones;
    }
}


// 12. TRY / CATCH
try
{
    instrucciones;
}
catch (Exception error)
{
    manejarError;
}


// 13. TRY / CATCH / FINALLY
try
{
    instrucciones;
}
catch (Exception error)
{
    manejarError;
}
finally
{
    limpieza;
}


// 14. MÉTODO
static void Metodo(tipo parametro)
{
    instrucciones;
}

Metodo(argumento);


// 15. RETURN
static tipo Metodo(tipo parametro)
{
    instrucciones;
    return resultado;
}

tipo resultado = Metodo(argumento);


// 16. CLASE
class NombreClase
{
    public tipo atributo;

    public void Metodo()
    {
        instrucciones;
    }
}

NombreClase objeto = new NombreClase();


// 17. CONSTRUCTOR
class NombreClase
{
    public tipo atributo;

    public NombreClase(tipo parametro)
    {
        atributo = parametro;
    }
}

NombreClase objeto = new NombreClase(valor);


// 18. INTERFAZ
interface INombre
{
    void Metodo1();
    void Metodo2();
}

class NombreClase : INombre
{
    public void Metodo1()
    {
        instrucciones;
    }

    public void Metodo2()
    {
        instrucciones;
    }
}


// 19. BREAK
while (condicion)
{
    if (condicionSalida)
    {
        break;
    }

    instrucciones;
}


// 20. CONTINUE
for (int i = 0; i < limite; i++)
{
    if (condicionSalto)
    {
        continue;
    }

    instrucciones;
}

// 28. ARRAY (ARREGLO)
tipo[] nombre = { valor1, valor2, valor3 };


// 29. LIST (LISTA DINÁMICA)
List<tipo> nombre = new List<tipo>();

nombre.Add(valor);
nombre.Remove(valor);
nombre[index];


// 30. TUPLE (TUPLA)
(tipo1, tipo2, tipo3) nombre = (valor1, valor2, valor3);

var (variable1, variable2, variable3) = nombre;


// 31. DICTIONARY (DICCIONARIO)
Dictionary<tipoClave, tipoValor> nombre = new Dictionary<tipoClave, tipoValor>();

nombre.Add(clave, valor);
nombre[clave];
nombre.Remove(clave);


// 32. SET (CONJUNTO ÚNICO)
HashSet<tipo> nombre = new HashSet<tipo>();

nombre.Add(valor);
nombre.Remove(valor);
nombre.Contains(valor);

// 21. RECURSIÓN
static tipo Metodo(tipo parametro)
{
    if (condicionBase)
    {
        return resultadoBase;
    }

    return Metodo(nuevoParametro);
}


// 22. ENCAPSULAMIENTO
class NombreClase
{
    private tipo atributo;

    public tipo Obtener()
    {
        return atributo;
    }

    public void Establecer(tipo valor)
    {
        atributo = valor;
    }
}


// 23. ABSTRACCIÓN
abstract class NombreClase
{
    protected tipo atributo;

    public abstract void Ejecutar();

    public void Metodo()
    {
        instrucciones;
    }
}


// 24. HERENCIA
class ClasePadre
{
    public void Metodo()
    {
        instrucciones;
    }
}

class ClaseHija : ClasePadre
{
    public void NuevoMetodo()
    {
        instrucciones;
    }
}


// 25. POLIMORFISMO
class ClasePadre
{
    public virtual void Ejecutar()
    {
        instrucciones;
    }
}

class ClaseHija : ClasePadre
{
    public override void Ejecutar()
    {
        instrucciones;
    }
}

ClasePadre objeto = new ClaseHija();
objeto.Ejecutar();


// 26. SOBRECARGA DE MÉTODOS
class NombreClase
{
    public void Calcular(tipo valor1)
    {
        instrucciones;
    }

    public void Calcular(tipo valor1, tipo valor2)
    {
        instrucciones;
    }

    public void Calcular(tipo valor1, tipo valor2, tipo valor3)
    {
        instrucciones;
    }
}


// 27. COMPOSICIÓN
class ClaseComponente
{
    public void Ejecutar()
    {
        instrucciones;
    }
}

class ClasePrincipal
{
    private ClaseComponente componente;

    public ClasePrincipal()
    {
        componente = new ClaseComponente();
    }

    public void Ejecutar()
    {
        componente.Ejecutar();
    }
}