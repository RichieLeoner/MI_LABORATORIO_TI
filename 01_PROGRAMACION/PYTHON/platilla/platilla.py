"""
PLANTILLA PYTHON DE CERO A AVANZADO - UNA SOLA HOJA
Contiene: Básico, Intermedio, Avanzado, POO, SQLite y más
"""

# ==================== NIVEL BÁSICO ====================

# 1. VARIABLES Y TIPOS DE DATOS
nombre = "Ana"           # str (texto)
edad = 25                # int (entero)
altura = 1.65            # float (decimal)
estudiante = True        # bool (True/False)
nulo = None              # NoneType (valor nulo)
print(f"{nombre}, {edad} años, {altura}m, ¿estudiante? {estudiante}")

# 2. ENTRADA/SALIDA
nombre = input("Nombre: ")
edad = int(input("Edad: "))
print(f"Hola {nombre}, en 10 años tendrás {edad + 10} años")

# 3. OPERADORES
a, b = 10, 3
print(f"Suma: {a + b}, División: {a / b:.2f}, Potencia: {a ** b}")  # 13, 3.33, 1000
print(f"¿a > b? {a > b}, ¿a == 10? {a == 10}")  # True, True

# 4. FUNCIONES
def saludar(nombre="Mundo"):
    """Función con parámetro opcional"""
    return f"Hola, {nombre}!"
print(saludar("Juan"))  # Hola, Juan!

# ==================== NIVEL INTERMEDIO ====================

# 5. CONDICIONALES
if edad < 18:
    print("Menor de edad")
elif edad == 18:
    print("Recién mayor")
else:
    print("Adulto")

# 6. MATCH-CASE (Python 3.10+)
opcion = input("Elige (A/B/C): ").upper()
match opcion:
    case "A": print("Opción A")
    case "B": print("Opción B")
    case _: print("Opción inválida")

# 7. COLECCIONES
# Listas (mutables)
frutas = ["manzana", "banana", "cereza"]
frutas.append("naranja")
print(frutas[0])  # manzana

# Diccionarios (clave-valor)
persona = {"nombre": "Ana", "edad": 25}
print(persona["nombre"])  # Ana

# 8. BUCLES
for i in range(3): print(f"Bucle for: {i}")  # 0, 1, 2

contador = 0
while contador < 2:
    print(f"Bucle while: {contador}")
    contador += 1

# ==================== NIVEL AVANZADO ====================

# 9. PROGRAMACIÓN ORIENTADA A OBJETOS
class Animal:
    def __init__(self, nombre):
        self.nombre = nombre
    
    def hablar(self):
        return "Sonido genérico"

class Perro(Animal):
    def hablar(self):  # Polimorfismo
        return "Guau!"

mi_perro = Perro("Firulais")
print(f"{mi_perro.nombre} dice: {mi_perro.hablar()}")

# 10. MANEJO DE ERRORES
try:
    resultado = 10 / 0
except ZeroDivisionError:
    print("Error: División por cero")
finally:
    print("Bloque finally siempre se ejecuta")

# 11. BASE DE DATOS SQLite
import sqlite3
conexion = sqlite3.connect("ejemplo.db")
cursor = conexion.cursor()
cursor.execute("CREATE TABLE IF NOT EXISTS usuarios (id INTEGER PRIMARY KEY, nombre TEXT)")
cursor.execute("INSERT INTO usuarios (nombre) VALUES (?)", ("Ana",))
conexion.commit()
cursor.execute("SELECT * FROM usuarios")
print("Usuarios:", cursor.fetchall())
conexion.close()

# 12. EXPRESIONES LAMBDA
cuadrado = lambda x: x ** 2
print(f"Cuadrado de 5: {cuadrado(5)}")  # 25

# 13. COMPRENSIÓN DE LISTAS
pares = [x for x in range(10) if x % 2 == 0]
print(f"Números pares: {pares}")  # [0, 2, 4, 6, 8]

# 14. MANEJO DE ARCHIVOS
with open("ejemplo.txt", "w") as archivo:
    archivo.write("Línea 1\nLínea 2")

with open("ejemplo.txt", "r") as archivo:
    print("Contenido archivo:", archivo.read())

# 15. MÓDULOS
import math
print(f"Raíz cuadrada de 16: {math.sqrt(16)}")  # 4.0

# ==================== EJEMPLO INTEGRADO ====================

# Mini-sistema de tareas
class Tarea:
    def __init__(self, descripcion):
        self.descripcion = descripcion
        self.completada = False
    
    def __str__(self):
        estado = "✓" if self.completada else "✗"
        return f"{estado} {self.descripcion}"

def sistema_tareas():
    tareas = []
    while True:
        print("\n1. Agregar tarea\n2. Mostrar tareas\n3. Salir")
        opcion = input("Opción: ")
        if opcion == "1":
            tarea = Tarea(input("Descripción: "))
            tareas.append(tarea)
        elif opcion == "2":
            for i, tarea in enumerate(tareas, 1):
                print(f"{i}. {tarea}")
        elif opcion == "3":
            print("¡Adiós!")
            break
        else:
            print("Opción inválida")

# Descomentar para ejecutar:
# sistema_tareas()

"""
CONSEJOS FINALES:
1. Practica modificando cada sección
2. Crea pequeños proyectos
3. Usa documentación oficial (docs.python.org)
4. Explora librerías populares como requests, pandas, etc.
"""