# ============================================================
# 32 ESTRUCTURAS FUNDAMENTALES DE PROGRAMACIÓN EN PYTHON
# ============================================================

# 01. SECUENCIA
# Sintaxis: instruccion_1; instruccion_2
nombre = "Ana"
edad = 25
print(nombre, edad)  # Ana 25

# 02. IF
# Sintaxis: if condicion:
numero = 10
if numero > 0:
    print("Positivo")  # Positivo

# 03. IF / ELSE
# Sintaxis: if condicion: ... else: ...
edad = 20
if edad >= 18:
    print("Mayor de edad")  # Mayor de edad
else:
    print("Menor de edad")

# 04. IF / ELIF / ELSE
# Sintaxis: if condicion: ... elif condicion: ... else: ...
nota = 85
if nota >= 90:
    print("Excelente")
elif nota >= 70:
    print("Aprobado")  # Aprobado
else:
    print("Reprobado")

# 05. MATCH / CASE (equivalente moderno a SWITCH)
# Sintaxis: match valor: case valor: ...
opcion = 2
match opcion:
    case 1:
        print("Inicio")
    case 2:
        print("Configuración")  # Configuración
    case _:
        print("Opción no válida")

# 06. WHILE
# Sintaxis: while condicion:
contador = 1
while contador <= 3:
    print(contador)  # 1, 2, 3
    contador += 1

# 07. DO / WHILE (simulado en Python)
# Sintaxis: while True: ... if condicion: break
contador = 1
while True:
    print(contador)  # 1
    contador += 1
    if contador > 1:
        break

# 08. FOR
# Sintaxis: for variable in iterable:
for numero in range(1, 4):
    print(numero)  # 1, 2, 3

# 09. FOREACH (for de Python)
# Sintaxis: for elemento in coleccion:
frutas = ["Manzana", "Pera", "Uva"]
for fruta in frutas:
    print(fruta)  # Manzana, Pera, Uva

# 10. IF ANIDADO
# Sintaxis: if condicion: if otra_condicion:
edad = 25
tiene_identificacion = True
if edad >= 18:
    if tiene_identificacion:
        print("Puede entrar")  # Puede entrar

# 11. BUCLES ANIDADOS
# Sintaxis: for variable in iterable: for variable in iterable:
for fila in range(1, 3):
    for columna in range(1, 3):
        print(fila, columna)  # (1,1), (1,2), (2,1), (2,2)

# 12. TRY / EXCEPT
# Sintaxis: try: ... except TipoError:
try:
    resultado = 10 / 0
except ZeroDivisionError:
    print("No se puede dividir entre cero")  # Mensaje de error

# 13. TRY / EXCEPT / FINALLY
# Sintaxis: try: ... except: ... finally:
try:
    resultado = int("25")
except ValueError:
    print("Dato inválido")
finally:
    print("Proceso terminado")  # Proceso terminado

# 14. FUNCIÓN (método independiente)
# Sintaxis: def nombre(parametros):
def saludar(nombre):
    print(f"Hola, {nombre}")
saludar("Ana")  # Hola, Ana

# 15. RETURN
# Sintaxis: def nombre(): return valor
def sumar(a, b):
    return a + b
print(sumar(5, 3))  # 8

# 16. CLASE
# Sintaxis: class NombreClase:
class Persona:
    def presentar(self):
        print("Soy una persona")
persona = Persona()
persona.presentar()  # Soy una persona

# 17. CONSTRUCTOR
# Sintaxis: def __init__(self, parametros):
class Producto:
    def __init__(self, nombre):
        self.nombre = nombre
producto = Producto("Laptop")
print(producto.nombre)  # Laptop

# 18. INTERFAZ (simulada mediante clase abstracta)
# Sintaxis: class Nombre(ABC): @abstractmethod
from abc import ABC, abstractmethod

class Figura(ABC):
    @abstractmethod
    def calcular_area(self):
        pass

class Cuadrado(Figura):
    def calcular_area(self):
        return 5 * 5

figura = Cuadrado()
print(figura.calcular_area())  # 25

# 19. BREAK
# Sintaxis: break
for numero in range(1, 6):
    if numero == 3:
        break
    print(numero)  # 1, 2

# 20. CONTINUE
# Sintaxis: continue
for numero in range(1, 5):
    if numero == 3:
        continue
    print(numero)  # 1, 2, 4

# 21. RECURSIÓN
# Sintaxis: def funcion(): return funcion()
def factorial(numero):
    if numero <= 1:
        return 1
    return numero * factorial(numero - 1)
print(factorial(5))  # 120

# 22. ENCAPSULAMIENTO
# Sintaxis: self.__atributo
class Cuenta:
    def __init__(self, saldo):
        self.__saldo = saldo

    def consultar_saldo(self):
        return self.__saldo

cuenta = Cuenta(1000)
print(cuenta.consultar_saldo())  # 1000

# 23. ABSTRACCIÓN
# Sintaxis: class Nombre(ABC): @abstractmethod
class Vehiculo(ABC):
    @abstractmethod
    def arrancar(self):
        pass

class Auto(Vehiculo):
    def arrancar(self):
        return "Auto encendido"

auto = Auto()
print(auto.arrancar())  # Auto encendido

# 24. HERENCIA
# Sintaxis: class Hija(Padre):
class Animal:
    def comer(self):
        return "Está comiendo"

class Perro(Animal):
    pass

perro = Perro()
print(perro.comer())  # Está comiendo

# 25. POLIMORFISMO
# Sintaxis: mismo_metodo() en diferentes clases
class Gato:
    def sonido(self):
        return "Miau"

class PerroSonido:
    def sonido(self):
        return "Guau"

for animal in [Gato(), PerroSonido()]:
    print(animal.sonido())  # Miau, Guau

# 26. SOBRECARGA DE MÉTODOS (simulada con valores predeterminados)
# Sintaxis: def metodo(self, parametro=None):
class Calculadora:
    def sumar(self, a, b=0):
        return a + b

calculadora = Calculadora()
print(calculadora.sumar(5))     # 5
print(calculadora.sumar(5, 3))  # 8

# 27. COMPOSICIÓN
# Sintaxis: self.objeto = OtraClase()
class Motor:
    def encender(self):
        return "Motor encendido"

class Automovil:
    def __init__(self):
        self.motor = Motor()

automovil = Automovil()
print(automovil.motor.encender())  # Motor encendido

# 28. ARRAY (array de tipo fijo)
# Sintaxis: from array import array; array(tipo, valores)
from array import array

numeros_array = array("i", [10, 20, 30])
print(numeros_array[0])  # 10

# 29. LIST
# Sintaxis: lista = [elementos]
lista = [10, 20, 30]
lista.append(40)
print(lista)  # [10, 20, 30, 40]

# 30. TUPLE
# Sintaxis: tupla = (elementos)
tupla = (10, 20, 30)
print(tupla[0])  # 10

# 31. DICTIONARY
# Sintaxis: diccionario = {clave: valor}
diccionario = {"nombre": "Ana", "edad": 25}
print(diccionario["nombre"])  # Ana

# 32. SET / CONJUNTO
# Sintaxis: conjunto = {elementos}
conjunto = {10, 20, 20, 30}
print(sorted(conjunto))  # [10, 20, 30]