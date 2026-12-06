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

