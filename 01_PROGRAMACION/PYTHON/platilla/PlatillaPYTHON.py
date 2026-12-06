"""
PLANTILLA PYTHON DE CERO A AVANZADO - UNA SOLA HOJA
Contiene: Básico, Intermedio, Avanzado, POO, SQLite y más
"""

#=================== Nivel Básico ==================================
#1. VARIABLES Y TIPO DE DATOS 
nombre, edad, altura, estudiante = "Ana", 25, 1.65, True 
print(f"Hola {nombre}, edad: {edad}, altura: {altura}m, estudiante: {estudiante}")

print(type("123"), type(1000), type(3.1416), type(True)) 

entero = 10         # int
decimal = 3.14      # float
texto = "Python"    # str
booleano = True     # bool
nulo = None         # NoneType

# 2. Entrada y Salidad
dato = input("Ingrese algo: ")

dato1 = int(input("Ingrese algo:")) #float, bool:(True/False)

variable = input("¿Casado? (True/False): ") 
variable = variable == "True"  

print(f"Hola, {dato} tienes {dato1}") 
print("\n esto es un sato de linia");    

#3. Operadores comparación

a = 5                     # Aritméticos: +, -, *, /, %, //, **
b = 3                     # Comparación: ==, !=, <, >, <=, >=
print(a + b)              # Lógicos: and, or, not
print(a > b and b < 10)   # Asignación: =, +=, -=, *=, etc.

# Función básica
def saludar(nombre):
    return f"Hola, {nombre}!"

print(saludar("Mundo"))

# Función con parámetros opcionales
def potencia(base, exponente=2):
    return base ** exponente

print(potencia(3))      # 9 (3 al cuadrado)
print(potencia(3, 3))   # 27 (3 al cubo)

# Función con argumentos variables
def sumar(*args):
    return sum(args)

print(sumar(1, 2, 3, 4))  # 10

# Función con argumentos de palabras clave variables
def mostrar_info(**kwargs):
    for clave, valor in kwargs.items():
        print(f"{clave}: {valor}")

mostrar_info(nombre="Ana", edad=25, ciudad="Barcelona")

# Función lambda (anónima)
multiplicar = lambda x, y: x * y
print(multiplicar(5, 6))  # 30

#======================= Nivel Intermedio =============================

#4. condición (edad < 18) = (estructura que NO se cambia: if, elif, else)

if edad < 18:
    print("Menor de edad")
elif edad == 18:
    print("Recién mayor")
else:
    print("Adulto")

# 5. Match-case (solo desde Python 3.10+) NO cambies 'match' ni 'case'

opcion = input("Elige (A/B/C): ")
match opcion:
    case "A": 
        print("Opción A")
    case "B": 
        print("Opción B")
    case "C": 
        print("Opción inválida")

# ===========================================
# 6. ESTRUCTURAS DE CONTROL: BUCLES EN PYTHON
# ===========================================

# ===================
# BUCLE FOR
# ===================

# Recorriendo una lista
frutas = ["manzana", "banana", "cereza"]
for fruta in frutas:
    print("Fruta:", fruta)

# Recorriendo un rango de números
for i in range(5):  # 0 al 4
    print("Número:", i)

# Rango personalizado
for i in range(1, 6):  # 1 al 5
    print("Contando:", i)

# ===================
# BUCLE WHILE
# ===================

contador = 0
while contador < 5:
    print("Contador:", contador)
    contador += 1

# ===================
# USO DE BREAK
# ===================

for letra in "python":
    if letra == "h":
        break  # Sale del bucle cuando llega a 'h'
    print("Letra:", letra)

# ===================
# USO DE CONTINUE
# ===================

for letra in "python":
    if letra == "h":
        continue  # Salta la letra 'h'
    print("Letra:", letra)

# ===================
# BUCLE FOR CON ELSE
# ===================

for numero in range(3):
    print("Intento:", numero)
else:
    print("Bucle completado sin break")

# ===================
# WHILE CON ELSE
# ===================

x = 0
while x < 3:
    print("x vale:", x)
    x += 1
else:
    print("while completado sin break")

# ===================
# BUCLE ANIDADO
# ===================

for i in range(1, 4):
    for j in range(1, 4):
        print(f"i={i}, j={j}")

# ===================
# RESUMEN DE USO
# ===================
# for: cuando sabes cuántas veces repetir.
# while: cuando repites hasta que se cumpla algo.
# break: para salir del bucle.
# continue: para saltar una iteración.
# else: se ejecuta si no hubo break.


#============== Nivel Avanzado ======================================

#=========================================
# Programación Orientada a Objetos en Python
# Por Richie Rosario - Explicación paso a paso
#=========================================

# 🔹 1. Clase y Objeto
class Persona:
    def __init__(self, nombre, edad):  # Constructor de la clase
        self.nombre = nombre           # Atributo nombre
        self.edad = edad               # Atributo edad

    def saludar(self):  # Método de la clase
        print(f"Hola, soy {self.nombre} y tengo {self.edad} años.")

# Crear objeto (instancia)
persona1 = Persona("Juan", 25)
persona1.saludar()  # Llamamos al método saludar

# 🔹 2. Herencia (una clase hereda de otra)
class Animal:
    def __init__(self, nombre):
        self.nombre = nombre

    def hablar(self):
        print("Hace un sonido")

# Clase Perro hereda de Animal
class Perro(Animal):
    def hablar(self):  # Sobrescribe el método hablar
        print("Guau")

# Crear objeto
mi_perro = Perro("Firulais")
mi_perro.hablar()  # Llama al nuevo método hablar

# 🔹 3. Encapsulamiento (proteger datos)
class CuentaBancaria:
    def __init__(self, saldo):
        self.__saldo = saldo  # Atributo privado (con doble guión bajo)

    def mostrar_saldo(self):
        print(f"Saldo actual: {self.__saldo}")

    def depositar(self, monto):
        if monto > 0:
            self.__saldo += monto

# Crear cuenta
cuenta = CuentaBancaria(100)
cuenta.depositar(50)
cuenta.mostrar_saldo()

# 🔹 4. Polimorfismo (mismo método, diferentes clases)
class Gato:
    def sonido(self):
        return "Miau"

class Perro:
    def sonido(self):
        return "Guau"

# Función que recibe cualquier objeto con método sonido()
def hacer_sonido(animal):
    print(animal.sonido())

hacer_sonido(Gato())   # Imprime "Miau"
hacer_sonido(Perro())  # Imprime "Guau"

# 🔹 5. Abstracción (clases base con métodos obligatorios)
from abc import ABC, abstractmethod  # Importar para clase abstracta

# Clase abstracta
class Figura(ABC):
    @abstractmethod
    def area(self):  # Método abstracto, obligatorio en clases hijas
        pass

# Clase Cuadrado que hereda y completa el método
class Cuadrado(Figura):
    def __init__(self, lado):
        self.lado = lado

    def area(self):
        return self.lado * self.lado

# Usar clase concreta
figura = Cuadrado(4)
print("Área del cuadrado:", figura.area())

#=========================================
# RESUMEN FINAL:
# class => Define una clase
# __init__ => Método constructor
# self => Se refiere al objeto mismo
# Herencia => class Hija(Padre)
# Encapsulamiento => __atributo (privado)
# Polimorfismo => Mismo método, diferentes comportamientos
# Abstracción => Clase base con métodos que deben implementarse
#=========================================

# =====================================
# Hecho por Richie Rosario - 2014-1648
# Base de datos con SQLite paso a paso
# =====================================

import sqlite3  # 1. Importar el módulo

# 2. Conexión a la base de datos (se crea si no existe)
conexion = sqlite3.connect("mi_base.db")  # Crea o abre 'mi_base.db'

# 3. Crear un cursor para ejecutar comandos SQL
cursor = conexion.cursor()

# 4. Crear una tabla (si no existe)
cursor.execute("""
CREATE TABLE IF NOT EXISTS personas (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nombre TEXT NOT NULL,
    edad INTEGER NOT NULL
)
""")

# 5. Insertar un dato (ejemplo)
cursor.execute("INSERT INTO personas (nombre, edad) VALUES (?, ?)", ("Carlos", 25))

# 6. Confirmar cambios
conexion.commit()

# 7. Leer datos y mostrarlos
cursor.execute("SELECT * FROM personas")
registros = cursor.fetchall()

print("\n--- Lista de personas registradas ---")
for persona in registros:
    print(f"ID: {persona[0]}, Nombre: {persona[1]}, Edad: {persona[2]}")

# 8. Cerrar conexión (muy importante)
conexion.close()
