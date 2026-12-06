# KIT FÍSICO DE PLANTILLAS DE PROGRAMACIÓN – C# SOLO SINTAXIS  
(Orden optimizado para uso como rompecabezas físico)

## 🟢 NIVEL 1 – BÁSICO (UNA SOLA HOJA)

### 1. Variables  
1. Plantilla base (NO modificar):  
```csharp
tipo variable = valor;
```  
2. Ejemplo completado:  
```csharp
int edad = 25;
```  
3. Campos editables (______):  
```csharp
______ ______ = ______;
```

### 2. Tipos de datos  
1. Plantilla base (NO modificar):  
```csharp
int entero = 10;
double flotante = 3.14;
string cadena = "texto";
bool booleano = true;
```  
2. Ejemplo completado:  
```csharp
int entero = 10;
double flotante = 3.14;
string cadena = "hola";
bool booleano = false;
```  
3. Campos editables (______):  
```csharp
______ ______ = ______;
______ ______ = ______;
______ ______ = ______;
______ ______ = ______;
```

### 3. Entrada de datos  
1. Plantilla base (NO modificar):  
```csharp
string variable = Console.ReadLine();
```  
2. Ejemplo completado:  
```csharp
string nombre = Console.ReadLine();
```  
3. Campos editables (______):  
```csharp
______ ______ = Console.ReadLine();
```

### 4. Salida de datos  
1. Plantilla base (NO modificar):  
```csharp
Console.WriteLine("mensaje");
Console.WriteLine(variable);
```  
2. Ejemplo completado:  
```csharp
Console.WriteLine("Hola mundo");
Console.WriteLine(edad);
```  
3. Campos editables (______):  
```csharp
Console.WriteLine("______");
Console.WriteLine(______);
```

### 5. Operadores  
1. Plantilla base (NO modificar):  
```csharp
int resultado = a + b;
bool resultado = a > b;
```  
2. Ejemplo completado:  
```csharp
int suma = 5 + 3;
bool mayor = 5 > 3;
```  
3. Campos editables (______):  
```csharp
______ ______ = ______ ______ ______;
______ ______ = ______ ______ ______;
```

### 6. Condicionales (if / else)  
1. Plantilla base (NO modificar):  
```csharp
if (condicion) {
    accion;
} else {
    otra_accion;
}
```  
2. Ejemplo completado:  
```csharp
if (edad > 18) {
    Console.WriteLine("Adulto");
} else {
    Console.WriteLine("Menor");
}
```  
3. Campos editables (______):  
```csharp
if (______) {
    ______;
} else {
    ______;
}
```

### 7. Bucles (for / while)  
1. Plantilla base (NO modificar):  
```csharp
for (int i = 0; i < 5; i++) {
    accion;
}
while (condicion) {
    accion;
}
```  
2. Ejemplo completado:  
```csharp
for (int i = 0; i < 5; i++) {
    Console.WriteLine(i);
}
while (edad < 30) {
    edad++;
}
```  
3. Campos editables (______):  
```csharp
for (int ______ = 0; ______ < ______; ______++) {
    ______;
}
while (______) {
    ______;
}
```

### 8. Funciones simples  
1. Plantilla base (NO modificar):  
```csharp
void NombreFuncion() {
    accion;
}
```  
2. Ejemplo completado:  
```csharp
void Saludar() {
    Console.WriteLine("Hola");
}
```  
3. Campos editables (______):  
```csharp
______ ______(__) {
    ______;
}
```

## 🔵 NIVEL 2 – AVANZADO (UNA SOLA HOJA)

### 1. Funciones con retorno  
1. Plantilla base (NO modificar):  
```csharp
tipo NombreFuncion(tipo parametro) {
    return valor;
}
```  
2. Ejemplo completado:  
```csharp
int Sumar(int a, int b) {
    return a + b;
}
```  
3. Campos editables (______):  
```csharp
______ ______(______ ______) {
    return ______;
}
```

### 2. Listas / Arrays  
1. Plantilla base (NO modificar):  
```csharp
List<tipo> lista = new List<tipo> { elemento1, elemento2 };
lista.Add(elemento);
```  
2. Ejemplo completado:  
```csharp
List<int> numeros = new List<int> { 1, 2 };
numeros.Add(3);
```  
3. Campos editables (______):  
```csharp
List<______> ______ = new List<______> { ______, ______ };
______.Add(______);
```

### 3. Diccionarios / Colecciones  
1. Plantilla base (NO modificar):  
```csharp
Dictionary<tipoClave, tipoValor> diccionario = new Dictionary<tipoClave, tipoValor> { {clave, valor} };
valor = diccionario[clave];
```  
2. Ejemplo completado:  
```csharp
Dictionary<string, string> persona = new Dictionary<string, string> { {"nombre", "Juan"} };
string nombre = persona["nombre"];
```  
3. Campos editables (______):  
```csharp
Dictionary<______, ______> ______ = new Dictionary<______, ______> { {______, ______} };
______ = ______[______];
```

### 4. Manejo de errores  
1. Plantilla base (NO modificar):  
```csharp
try {
    accion;
} catch (Exception e) {
    manejo;
}
```  
2. Ejemplo completado:  
```csharp
try {
    int x = 10 / 0;
} catch (DivideByZeroException e) {
    Console.WriteLine("Error");
}
```  
3. Campos editables (______):  
```csharp
try {
    ______;
} catch (______ ______) {
    ______;
}
```

### 5. Archivos (leer / escribir)  
1. Plantilla base (NO modificar):  
```csharp
using (StreamWriter sw = new StreamWriter("archivo.txt")) {
    sw.Write("contenido");
}
using (StreamReader sr = new StreamReader("archivo.txt")) {
    string contenido = sr.ReadToEnd();
}
```  
2. Ejemplo completado:  
```csharp
using (StreamWriter sw = new StreamWriter("datos.txt")) {
    sw.Write("Hola");
}
using (StreamReader sr = new StreamReader("datos.txt")) {
    string texto = sr.ReadToEnd();
}
```  
3. Campos editables (______):  
```csharp
using (StreamWriter ______ = new StreamWriter("______.txt")) {
    ______.Write("______");
}
using (StreamReader ______ = new StreamReader("______.txt")) {
    ______ ______ = ______.ReadToEnd();
}
```

### 6. Parámetros opcionales  
1. Plantilla base (NO modificar):  
```csharp
void Funcion(tipo param = valor_default) {
    accion;
}
```  
2. Ejemplo completado:  
```csharp
void Saludar(string nombre = "Mundo") {
    Console.WriteLine("Hola " + nombre);
}
```  
3. Campos editables (______):  
```csharp
______ ______(______ ______ = ______) {
    ______;
}
```

## 🔴 NIVEL 3 – PROFESIONAL (OOP) (UNA SOLA HOJA)

### 1. Clases  
1. Plantilla base (NO modificar):  
```csharp
class NombreClase {
    void Metodo() {
        accion;
    }
}
```  
2. Ejemplo completado:  
```csharp
class Persona {
    void Caminar() {
        Console.WriteLine("Caminando");
    }
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    ______ ______() {
        ______;
    }
}
```

### 2. Constructores  
1. Plantilla base (NO modificar):  
```csharp
class NombreClase {
    public NombreClase(tipo param) {
        atributo = param;
    }
}
```  
2. Ejemplo completado:  
```csharp
class Persona {
    public Persona(string nombre) {
        this.nombre = nombre;
    }
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    public ______(______ ______) {
        ______ = ______;
    }
}
```

### 3. Métodos  
1. Plantilla base (NO modificar):  
```csharp
class NombreClase {
    tipo Metodo(tipo param) {
        return valor;
    }
}
```  
2. Ejemplo completado:  
```csharp
class Calculadora {
    int Sumar(int a, int b) {
        return a + b;
    }
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    ______ ______(______ ______) {
        return ______;
    }
}
```

### 4. Atributos  
1. Plantilla base (NO modificar):  
```csharp
class NombreClase {
    tipo atributo;
}
```  
2. Ejemplo completado:  
```csharp
class Coche {
    string color = "rojo";
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    ______ ______;
}
```

### 5. Encapsulación  
1. Plantilla base (NO modificar):  
```csharp
class NombreClase {
    private tipo _atributo;
    public tipo Atributo {
        get { return _atributo; }
        set { _atributo = value; }
    }
}
```  
2. Ejemplo completado:  
```csharp
class Cuenta {
    private int _saldo;
    public int Saldo {
        get { return _saldo; }
        set { _saldo = value; }
    }
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    private ______ ______;
    public ______ ______ {
        get { return ______; }
        set { ______ = value; }
    }
}
```

### 6. Herencia  
1. Plantilla base (NO modificar):  
```csharp
class Base {
    void Metodo() {
        accion;
    }
}
class Derivada : Base {
    void OtroMetodo() {
        accion;
    }
}
```  
2. Ejemplo completado:  
```csharp
class Animal {
    void Comer() {
        Console.WriteLine("Comiendo");
    }
}
class Perro : Animal {
    void Ladrar() {
        Console.WriteLine("Guau");
    }
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    ______ ______() {
        ______;
    }
}
class ______ : ______ {
    ______ ______() {
        ______;
    }
}
```

### 7. Polimorfismo  
1. Plantilla base (NO modificar):  
```csharp
class Base {
    virtual void Metodo() {
        accion_base;
    }
}
class Derivada : Base {
    override void Metodo() {
        accion_derivada;
    }
}
```  
2. Ejemplo completado:  
```csharp
class Forma {
    virtual int Area() {
        return 0;
    }
}
class Circulo : Forma {
    override int Area() {
        return (int)(3.14 * r * r);
    }
}
```  
3. Campos editables (______):  
```csharp
class ______ {
    virtual ______ ______() {
        ______;
    }
}
class ______ : ______ {
    override ______ ______() {
        ______;
    }
}
```

### 8. Interfaces / clases abstractas  
1. Plantilla base (NO modificar):  
```csharp
interface Interfaz {
    void Metodo();
}
abstract class Abstracta {
    abstract void Metodo();
}
```  
2. Ejemplo completado:  
```csharp
interface IVehiculo {
    void Mover();
}
abstract class Vehiculo {
    abstract void Mover();
}
```  
3. Campos editables (______):  
```csharp
interface ______ {
    ______ ______();
}
abstract class ______ {
    abstract ______ ______();
}
```

### 9. Módulos / namespaces  
1. Plantilla base (NO modificar):  
```csharp
using Namespace;
Namespace.Clase.Funcion();
```  
2. Ejemplo completado:  
```csharp
using System.Math;
Math.Sqrt(4);
```  
3. Campos editables (______):  
```csharp
using ______;
______.______.______();
```

¡Listo para imprimir y recortar! Este orden permite al estudiante ver primero la estructura fija, luego un ejemplo funcional y finalmente practicar rellenando los espacios en blanco.


<!-- ###########################################
-----------------otras--------------------------
########################################### -->

# KIT FÍSICO DE PLANTILLAS DE PROGRAMACIÓN – PYTHON  
(Orden optimizado para uso como rompecabezas físico)

## 🟢 NIVEL 1 – BÁSICO (UNA SOLA HOJA)

### 1. Variables  
1. Plantilla base (NO modificar):  
```python
variable = valor
```  
2. Ejemplo completado:  
```python
edad = 25
```  
3. Campos editables (______):  
```python
______ = ______
```

### 2. Tipos de datos  
1. Plantilla base (NO modificar):  
```python
entero = 10
flotante = 3.14
cadena = "texto"
booleano = True
```  
2. Ejemplo completado:  
```python
entero = 10
flotante = 3.14
cadena = "hola"
booleano = False
```  
3. Campos editables (______):  
```python
______ = ______
______ = ______
______ = ______
______ = ______
```

### 3. Entrada de datos  
1. Plantilla base (NO modificar):  
```python
variable = input("mensaje: ")
```  
2. Ejemplo completado:  
```python
nombre = input("Ingresa tu nombre: ")
```  
3. Campos editables (______):  
```python
______ = input("______: ")
```

### 4. Salida de datos  
1. Plantilla base (NO modificar):  
```python
print("mensaje")
print(variable)
```  
2. Ejemplo completado:  
```python
print("Hola mundo")
print(edad)
```  
3. Campos editables (______):  
```python
print("______")
print(______)
```

### 5. Operadores  
1. Plantilla base (NO modificar):  
```python
resultado = a + b
resultado = a > b
```  
2. Ejemplo completado:  
```python
suma = 5 + 3
mayor = 5 > 3
```  
3. Campos editables (______):  
```python
______ = ______ ______ ______
______ = ______ ______ ______
```

### 6. Condicionales (if / else)  
1. Plantilla base (NO modificar):  
```python
if condicion:
    accion
else:
    otra_accion
```  
2. Ejemplo completado:  
```python
if edad > 18:
    print("Adulto")
else:
    print("Menor")
```  
3. Campos editables (______):  
```python
if ______:
    ______
else:
    ______
```

### 7. Bucles (for / while)  
1. Plantilla base (NO modificar):  
```python
for i in range(5):
    accion
while condicion:
    accion
```  
2. Ejemplo completado:  
```python
for i in range(5):
    print(i)
while edad < 30:
    edad += 1
```  
3. Campos editables (______):  
```python
for ______ in range(______):
    ______
while ______:
    ______
```

### 8. Funciones simples  
1. Plantilla base (NO modificar):  
```python
def nombre_funcion():
    accion
```  
2. Ejemplo completado:  
```python
def saludar():
    print("Hola")
```  
3. Campos editables (______):  
```python
def ______():
    ______
```

## 🔵 NIVEL 2 – AVANZADO (UNA SOLA HOJA)

### 1. Funciones con retorno  
1. Plantilla base (NO modificar):  
```python
def nombre_funcion(parametro):
    return valor
```  
2. Ejemplo completado:  
```python
def sumar(a, b):
    return a + b
```  
3. Campos editables (______):  
```python
def ______(______):
    return ______
```

### 2. Listas  
1. Plantilla base (NO modificar):  
```python
lista = [elemento1, elemento2]
lista.append(elemento)
```  
2. Ejemplo completado:  
```python
numeros = [1, 2]
numeros.append(3)
```  
3. Campos editables (______):  
```python
______ = [______, ______]
______.append(______)
```

### 3. Diccionarios  
1. Plantilla base (NO modificar):  
```python
diccionario = {"clave": valor}
valor = diccionario["clave"]
```  
2. Ejemplo completado:  
```python
persona = {"nombre": "Juan"}
nombre = persona["nombre"]
```  
3. Campos editables (______):  
```python
______ = {"______": ______}
______ = ______["______"]
```

### 4. Manejo de errores  
1. Plantilla base (NO modificar):  
```python
try:
    accion
except Exception as e:
    manejo
```  
2. Ejemplo completado:  
```python
try:
    10 / 0
except ZeroDivisionError as e:
    print("Error")
```  
3. Campos editables (______):  
```python
try:
    ______
except ______ as ______:
    ______
```

### 5. Archivos (leer / escribir)  
1. Plantilla base (NO modificar):  
```python
with open("archivo.txt", "w") as f:
    f.write("contenido")
with open("archivo.txt", "r") as f:
    contenido = f.read()
```  
2. Ejemplo completado:  
```python
with open("datos.txt", "w") as f:
    f.write("Hola")
with open("datos.txt", "r") as f:
    texto = f.read()
```  
3. Campos editables (______):  
```python
with open("______.txt", "w") as ______:
    ______.write("______")
with open("______.txt", "r") as ______:
    ______ = ______.read()
```

### 6. Parámetros opcionales  
1. Plantilla base (NO modificar):  
```python
def funcion(param=valor_default):
    accion
```  
2. Ejemplo completado:  
```python
def saludar(nombre="Mundo"):
    print("Hola", nombre)
```  
3. Campos editables (______):  
```python
def ______(______=______):
    ______
```

## 🔴 NIVEL 3 – PROFESIONAL (OOP) (UNA SOLA HOJA)

### 1. Clases  
1. Plantilla base (NO modificar):  
```python
class NombreClase:
    def metodo(self):
        accion
```  
2. Ejemplo completado:  
```python
class Persona:
    def caminar(self):
        print("Caminando")
```  
3. Campos editables (______):  
```python
class ______:
    def ______(self):
        ______
```

### 2. Constructores  
1. Plantilla base (NO modificar):  
```python
class NombreClase:
    def __init__(self, param):
        self.atributo = param
```  
2. Ejemplo completado:  
```python
class Persona:
    def __init__(self, nombre):
        self.nombre = nombre
```  
3. Campos editables (______):  
```python
class ______:
    def __init__(self, ______):
        self.______ = ______
```

### 3. Métodos  
1. Plantilla base (NO modificar):  
```python
class NombreClase:
    def metodo(self, param):
        return valor
```  
2. Ejemplo completado:  
```python
class Calculadora:
    def sumar(self, a, b):
        return a + b
```  
3. Campos editables (______):  
```python
class ______:
    def ______(self, ______):
        return ______
```

### 4. Atributos  
1. Plantilla base (NO modificar):  
```python
class NombreClase:
    def __init__(self):
        self.atributo = valor
```  
2. Ejemplo completado:  
```python
class Coche:
    def __init__(self):
        self.color = "rojo"
```  
3. Campos editables (______):  
```python
class ______:
    def __init__(self):
        self.______ = ______
```

### 5. Encapsulación  
1. Plantilla base (NO modificar):  
```python
class NombreClase:
    def __init__(self):
        self._atributo = valor
    def get_atributo(self):
        return self._atributo
    def set_atributo(self, valor):
        self._atributo = valor
```  
2. Ejemplo completado:  
```python
class Cuenta:
    def __init__(self):
        self._saldo = 0
    def get_saldo(self):
        return self._saldo
    def set_saldo(self, monto):
        self._saldo = monto
```  
3. Campos editables (______):  
```python
class ______:
    def __init__(self):
        self._______ = ______
    def get_______(self):
        return self._______
    def set_______(self, ______):
        self._______ = ______
```

### 6. Herencia  
1. Plantilla base (NO modificar):  
```python
class Base:
    def metodo(self):
        accion
class Derivada(Base):
    def otro_metodo(self):
        accion
```  
2. Ejemplo completado:  
```python
class Animal:
    def comer(self):
        print("Comiendo")
class Perro(Animal):
    def ladrar(self):
        print("Guau")
```  
3. Campos editables (______):  
```python
class ______:
    def ______(self):
        ______
class ______(______):
    def ______(self):
        ______
```

### 7. Polimorfismo  
1. Plantilla base (NO modificar):  
```python
class Base:
    def metodo(self):
        accion_base
class Derivada(Base):
    def metodo(self):
        accion_derivada
```  
2. Ejemplo completado:  
```python
class Forma:
    def area(self):
        return 0
class Circulo(Forma):
    def area(self):
        return 3.14 * r ** 2
```  
3. Campos editables (______):  
```python
class ______:
    def ______(self):
        ______
class ______(______):
    def ______(self):
        ______
```

### 8. Clases abstractas  
1. Plantilla base (NO modificar):  
```python
from abc import ABC, abstractmethod
class Abstracta(ABC):
    @abstractmethod
    def metodo(self):
        pass
```  
2. Ejemplo completado:  
```python
from abc import ABC, abstractmethod
class Vehiculo(ABC):
    @abstractmethod
    def mover(self):
        pass
```  
3. Campos editables (______):  
```python
from abc import ABC, abstractmethod
class ______(ABC):
    @abstractmethod
    def ______(self):
        pass
```

### 9. Módulos  
1. Plantilla base (NO modificar):  
```python
import modulo
modulo.funcion()
```  
2. Ejemplo completado:  
```python
import math
math.sqrt(4)
```  
3. Campos editables (______):  
```python
import ______
______.______()
```

¡Listo para imprimir, recortar y usar como tarjetas físicas! Cada plantilla es independiente y perfecta para estudiar sin computadora, armando código como un rompecabezas.