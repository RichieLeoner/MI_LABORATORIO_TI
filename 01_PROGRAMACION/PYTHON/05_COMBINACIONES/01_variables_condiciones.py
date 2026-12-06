# ==================================================
# BLOQUE 1: VARIABLES Y TIPOS DE DATOS
# ==================================================
otro_nombre = input()                    # str
otro_edad = int(input())                 # conversión

minombre = "RICHY"
edad = 20
activo = False
from datetime import datetime
fecha = datetime.now()
precio = 1.50                            # float
descuento = 10.50                        # float (no hay decimal nativo exacto)
letra = 'A'

PI = 3.1416                              # constante (por convención MAYÚSCULAS)
MENSAJE = "Bienvenidos!"

variable = "cualquier tipo"              # tipado dinámico

print(f"{minombre} - {edad} - {fecha} - {descuento} - {precio} - {letra}")
print(f"Constantes: {PI} y {MENSAJE}")
print(f"Nombre: {otro_nombre}, Edad: {otro_edad}")


# ==================================================
# BLOQUE 2: OPERADORES
# ==================================================
a, b = 10, 3
print(a + b, a - b, a * b, a // b, a % b)   # // = división entera
print(10 / 3)                               # división flotante

x = 10
x += 5; x -= 3; x *= 2; x //= 4; x %= 4

contador = 5
contador += 1; contador -= 1                # no hay ++/--

edad = 20
print(edad == 20, edad != 18, edad > 18, edad < 25, edad >= 20, edad <= 20)

es_mayor, tiene_licencia = True, False
print(es_mayor and tiene_licencia, es_mayor or tiene_licencia, not es_mayor)

mensaje = "Mayor de edad" if edad >= 18 else "Menor de edad"

nombre = None
resultado = nombre or "Sin nombre"          # ~ ??
nombre = nombre or "Richy"                  # ~ ??=
print(nombre.upper() if nombre else None)   # ~ ?.

dato = "Hola"
print(isinstance(dato, str))
texto = dato if isinstance(dato, str) else None

n1, n2 = 5, 3
print(n1 & n2, n1 | n2, n1 ^ n2, ~n1, n1 << 1, n1 >> 1)


# ==================================================
# BLOQUE 3: CONDICIONALES
# ==================================================
edad_persona = 20
if edad_persona >= 18:
    print("Es mayor de edad")
elif edad_persona >= 13:
    print("Es adolescente")
else:
    print("Es menor de edad")

dia = 3
match dia:                                  # Python 3.10+
    case 1: print("Lunes")
    case 2: print("Martes")
    case 3: print("Miércoles")
    case 4: print("Jueves")
    case 5: print("Viernes")
    case 6: print("Sábado")
    case 7: print("Domingo")
    case _: print("Día inválido")


# ==================================================
# BLOQUE 4: CICLOS
# ==================================================
for i in range(1, 6):
    print(i)

j = 1
while j <= 5:
    print(j)
    j += 1

k = 1
while True:                                 # do-while simulado
    print(k)
    k += 1
    if k > 5: break

nombres = ["Ana", "Luis", "María", "Carlos"]
for nombre in nombres:
    print(nombre)


# ==================================================
# BLOQUE 5: CONTROL DE FLUJO
# ==================================================
for i in range(1, 11):
    if i == 5: continue
    if i == 8: break
    print(i)


# ==================================================
# BLOQUE 6: EXCEPCIONES
# ==================================================
try:
    numero = int(input())
    print(f"Número: {numero}")
except ValueError:
    print("Error: Debes ingresar un número válido.")
except Exception as e:
    print(f"Error: {e}")
finally:
    print("Fin del bloque try-except.")


# ==================================================
# BLOQUE 7: FUNCIONES
# ==================================================
def saludar():
    print("¡Hola!")

def saludar_persona(nombre):
    print(f"Hola, {nombre}")

def sumar(a, b):
    return a + b

def obtener_saludo(nombre, edad):
    return f"Hola {nombre}, tienes {edad} años."

# Sobrecarga no existe → usar valores por defecto o *args
def calcular(*args):
    return sum(args)

def registrar(nombre, edad=18):
    print(f"{nombre} - {edad}")

def aumentar(numero):                       # no hay ref/out reales
    return numero + 10

def sumar_varios(*numeros):
    return sum(numeros)

multiplicar = lambda a, b: a * b            # expression-bodied / lambda

def mostrar_dato(dato):                     # genérico por tipado dinámico
    print(dato)

def factorial(n):
    return 1 if n <= 1 else n * factorial(n - 1)

# Llamadas
saludar()
saludar_persona("Richy")
print(sumar(10, 5))
print(obtener_saludo("Richy", 34))
print(calcular(5, 3), calcular(2, 3, 4))
registrar("Ana"); registrar("Luis", 25)
cantidad = aumentar(5)
print(sumar_varios(1, 2, 3, 4, 5))
print(multiplicar(5, 4))
mostrar_dato(100); mostrar_dato("Richy")
print(factorial(5))


# ==================================================
# BLOQUE 8: ESTRUCTURAS DE DATOS
# ==================================================
numeros = [10, 20, 30, 40, 50]              # list (dinámica)
print(numeros[0], len(numeros))
numeros[0] = 100

frutas = ["Manzana", "Banana", "Naranja"]

matriz = [[1, 2, 3], [4, 5, 6]]             # listas anidadas
print(matriz[0][1])

grupos = [[1, 2], [3, 4, 5], [6]]           # jagged

nombres = ["Pedro", "Ana", "Luis"]
nombres.append("Carlos")
nombres.remove("Ana")
print(nombres[0], len(nombres))

valores = [30, 10, 50, 20]
valores.append(40)
valores.remove(10)
del valores[0]
print(50 in valores, valores.index(50))
valores.sort(); valores.reverse(); valores.clear()

edades = {"Carlos": 25, "María": 30}        # dict
edades["Carlos"] = 26
print("María" in edades)
edades.pop("María", None)
print(edades.get("Carlos"))

conjunto = {10, 20, 10}                     # set (únicos)
print(len(conjunto), 20 in conjunto)
conjunto.discard(10)

from collections import deque
cola = deque(["Ana", "Luis", "Pedro"])
print(cola[0]); cola.popleft()              # FIFO

pila = [10, 20, 30]                         # list como stack
print(pila[-1]); pila.pop()                 # LIFO

ciudades = ["Santo Domingo", "Santiago", "La Romana"]
for c in ciudades: print(c)

# Filtrar / ordenar / transformar (equivalente a LINQ)
edades_p = [15, 20, 30, 12, 25]
mayores = [e for e in edades_p if e >= 18]
ordenados = sorted(edades_p)
duplicados = [e * 2 for e in edades_p]


# ==================================================
# BLOQUE 9: POO
# ==================================================
class Persona:
    def __init__(self, nombre="Richy", edad=34):
        self.nombre = nombre
        self.edad = edad
    def saludar(self):
        print(f"Hola, soy {self.nombre}")

p = Persona()
print(p.nombre, p.edad); p.saludar()

class Producto:
    def __init__(self):
        self.nombre = "Laptop"
        self.precio = 0
        self.stock = 0

prod = Producto()
prod.precio = 25000; prod.stock = 10

class Calculadora:
    def sumar(self, a, b): return a + b
    def mostrar(self): print("Calculando...")

calc = Calculadora()
print(calc.sumar(10, 5)); calc.mostrar()

class Estudiante:
    def __init__(self, nombre, edad):
        self.nombre = nombre
        self.edad = edad

est = Estudiante("Richy", 34)

class CuentaBancaria:
    def __init__(self):
        self.__saldo = 0                    # encapsulación (name mangling)
    def consultar(self): return self.__saldo
    def depositar(self, cant):
        if cant > 0: self.__saldo += cant
    def retirar(self, cant):
        if 0 < cant <= self.__saldo:
            self.__saldo -= cant
            return True
        return False

cuenta = CuentaBancaria()
cuenta.depositar(1000); cuenta.retirar(200)
print(cuenta.consultar())

class Animal:
    def comer(self): print("El animal está comiendo")

class Perro(Animal):                        # herencia
    def ladrar(self): print("Guau guau")

perro = Perro(); perro.comer(); perro.ladrar()

class Figura:
    def dibujar(self): print("Dibujando figura")

class Circulo(Figura):
    def dibujar(self): print("Dibujando círculo")

class Cuadrado(Figura):
    def dibujar(self): print("Dibujando cuadrado")

fig1, fig2 = Circulo(), Cuadrado()          # polimorfismo
fig1.dibujar(); fig2.dibujar()

from abc import ABC, abstractmethod
class Vehiculo(ABC):
    @abstractmethod
    def arrancar(self): pass
    def detener(self): print("Vehículo detenido")

class Automovil(Vehiculo):
    def arrancar(self): print("Automóvil encendido")

auto = Automovil(); auto.arrancar(); auto.detener()

class INotificable(ABC):                    # interfaz (ABC)
    @abstractmethod
    def enviar(self, msg): pass

class Correo(INotificable):
    def enviar(self, msg): print(f"Correo: {msg}")

Correo().enviar("Hola Richy")

class Matematicas:                          # estático
    PI = 3.14159
    @staticmethod
    def cuadrado(n): return n * n

print(Matematicas.PI, Matematicas.cuadrado(5))

from enum import Enum
class EstadoPedido(Enum):
    Pendiente = 1
    EnProceso = 2
    Enviado = 3
    Entregado = 4
    Cancelado = 5

estado = EstadoPedido.Pendiente
print(estado)

from dataclasses import dataclass
@dataclass
class Cliente:                              # ~ record
    nombre: str
    edad: int

c1 = Cliente("Richy", 34)
c2 = Cliente("Richy", 34)
print(c1.nombre, c1 == c2)