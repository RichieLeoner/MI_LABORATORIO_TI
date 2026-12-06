# # ============================================================
# # 32 ESTRUCTURAS FUNDAMENTALES DE PROGRAMACIÓN EN PYTHON
# # SOLO SINTAXIS
# # ============================================================

# # 01. SECUENCIA
# instruccion_1
# instruccion_2
# instruccion_3

# # 02. IF
# if condicion:
#     instrucciones

# # 03. IF / ELSE
# if condicion:
#     instrucciones
# else:
#     instrucciones

# # 04. IF / ELIF / ELSE
# if condicion_1:
#     instrucciones
# elif condicion_2:
#     instrucciones
# else:
#     instrucciones

# # 05. MATCH / CASE
# match valor:
#     case valor_1:
#         instrucciones
#     case valor_2:
#         instrucciones
#     case _:
#         instrucciones

# # 06. WHILE
# while condicion:
#     instrucciones

# # 07. DO / WHILE (SIMULACIÓN)
# while True:
#     instrucciones
#     if condicion:
#         break

# # 08. FOR
# for variable in iterable:
#     instrucciones

# # 09. FOREACH
# for elemento in coleccion:
#     instrucciones

# # 10. IF ANIDADO
# if condicion_1:
#     if condicion_2:
#         instrucciones

# # 11. BUCLES ANIDADOS
# for elemento_1 in iterable_1:
#     for elemento_2 in iterable_2:
#         instrucciones

# # 12. TRY / EXCEPT
# try:
#     instrucciones
# except TipoError:
#     instrucciones

# # 13. TRY / EXCEPT / FINALLY
# try:
#     instrucciones
# except TipoError:
#     instrucciones
# finally:
#     instrucciones

# # 14. FUNCIÓN
# def nombre_funcion(parametros):
#     instrucciones

# # 15. RETURN
# def nombre_funcion(parametros):
#     return valor

# # 16. CLASE
# class NombreClase:
#     instrucciones

# # 17. CONSTRUCTOR
# class NombreClase:
#     def __init__(self, parametros):
#         self.atributo = valor

# # 18. INTERFAZ (CLASE ABSTRACTA)
# from abc import ABC, abstractmethod

# class NombreInterfaz(ABC):
#     @abstractmethod
#     def nombre_metodo(self):
#         pass

# # 19. BREAK
# for elemento in iterable:
#     if condicion:
#         break

# # 20. CONTINUE
# for elemento in iterable:
#     if condicion:
#         continue

# # 21. RECURSIÓN
# def nombre_funcion(parametro):
#     if condicion_base:
#         return valor
#     return nombre_funcion(nuevo_parametro)

# # 22. ENCAPSULAMIENTO
# class NombreClase:
#     def __init__(self, valor):
#         self.__atributo = valor

#     def obtener_atributo(self):
#         return self.__atributo

# # 23. ABSTRACCIÓN
# from abc import ABC, abstractmethod

# class NombreClase(ABC):
#     @abstractmethod
#     def nombre_metodo(self):
#         pass

# # 24. HERENCIA
# class ClaseHija(ClasePadre):
#     instrucciones

# # 25. POLIMORFISMO
# class ClaseA:
#     def metodo(self):
#         return valor_a

# class ClaseB:
#     def metodo(self):
#         return valor_b

# for objeto in [ClaseA(), ClaseB()]:
#     objeto.metodo()

# # 26. SOBRECARGA (CON VALORES PREDETERMINADOS)
# def nombre_funcion(parametro_1, parametro_2=None):
#     instrucciones

# # 27. COMPOSICIÓN
# class Componente:
#     instrucciones

# class ClasePrincipal:
#     def __init__(self):
#         self.componente = Componente()

# # 28. ARRAY
# from array import array
# nombre_array = array("i", [valor_1, valor_2, valor_3])

# # 29. LIST
# nombre_lista = [valor_1, valor_2, valor_3]
# nombre_lista.append(nuevo_valor)

# # 30. TUPLE
# nombre_tupla = (valor_1, valor_2, valor_3)

# # 31. DICTIONARY
# nombre_diccionario = {
#     "clave_1": valor_1,
#     "clave_2": valor_2
# }

# # 32. SET / CONJUNTO
# nombre_conjunto = {valor_1, valor_2, valor_3}