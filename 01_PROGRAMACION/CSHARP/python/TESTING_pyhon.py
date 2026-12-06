# ============================================================
# ESTRUCTURAS DE QA / TESTING EN PYTHON
# Framework: PYTEST
# Instalación: pip install pytest
# Ejecución: pytest -v
# ============================================================

# 33. TEST — CASO DE PRUEBA
# Sintaxis: def test_nombre(): assert condicion
def test_suma():
    resultado = 5 + 3
    assert resultado == 8

# 34. ASSERT — VALIDACIÓN / ASERCIÓN
# Sintaxis: assert resultado == esperado
def test_validar_resultado():
    resultado = 10 * 2
    assert resultado == 20

# 35. TEST PARAMETRIZADO — MÚLTIPLES DATOS
# Sintaxis: @pytest.mark.parametrize("entrada, esperado", [(dato, resultado)])
import pytest

@pytest.mark.parametrize("numero, esperado", [
    (2, 4),
    (3, 6),
    (5, 10)
])
def test_duplicar(numero, esperado):
    assert numero * 2 == esperado

# 36. FIXTURE — PREPARAR DATOS PARA PRUEBAS
# Sintaxis: @pytest.fixture; def nombre_fixture(): return valor
@pytest.fixture
def usuario():
    return {"nombre": "Ana", "edad": 25}

def test_usuario(usuario):
    assert usuario["nombre"] == "Ana"
    assert usuario["edad"] == 25

# 37. SETUP — PREPARACIÓN ANTES DE CADA PRUEBA
# Sintaxis: def setup_method(self): inicializacion
class TestCalculadora:
    def setup_method(self):
        self.resultado = 10

    def test_resultado_inicial(self):
        assert self.resultado == 10

# 38. TEARDOWN — LIMPIEZA DESPUÉS DE CADA PRUEBA
# Sintaxis: def teardown_method(self): limpieza
class TestDatos:
    def setup_method(self):
        self.datos = [10, 20, 30]

    def test_cantidad(self):
        assert len(self.datos) == 3

    def teardown_method(self):
        self.datos.clear()

# 39. MOCK — SIMULAR DEPENDENCIAS
# Sintaxis: mock = Mock(); mock.metodo.return_value = valor
from unittest.mock import Mock

def test_mock_usuario():
    servicio = Mock()
    servicio.obtener_nombre.return_value = "Ana"

    resultado = servicio.obtener_nombre()

    assert resultado == "Ana"
    servicio.obtener_nombre.assert_called_once()

# 40. TEST DE EXCEPCIONES — VALIDAR ERRORES ESPERADOS
# Sintaxis: with pytest.raises(TipoError): instruccion
def dividir(a, b):
    if b == 0:
        raise ZeroDivisionError("No se puede dividir entre cero")
    return a / b

def test_division_por_cero():
    with pytest.raises(ZeroDivisionError):
        dividir(10, 0)

# 41. TEST DE REGRESIÓN — COMPROBAR QUE ALGO SIGUE FUNCIONANDO
# Sintaxis: def test_funcionalidad_anterior(): assert resultado == esperado
def test_regresion_suma():
    assert sumar(5, 5) == 10

# 42. TEST DE INTEGRACIÓN — COMPROBAR COMPONENTES CONECTADOS
# Sintaxis: def test_integracion(): resultado = componente_a + componente_b
def obtener_precio():
    return 100

def calcular_total(cantidad):
    return obtener_precio() * cantidad

def test_integracion_total():
    assert calcular_total(3) == 300

# 43. TEST DE VALIDACIÓN — COMPROBAR DATOS DE ENTRADA
# Sintaxis: assert condicion_de_validacion
def validar_correo(correo):
    return "@" in correo and "." in correo

def test_correo_valido():
    assert validar_correo("ana@email.com") is True

def test_correo_invalido():
    assert validar_correo("anaemail") is False

# 44. TEST DE LÍMITES — VALORES MÍNIMOS Y MÁXIMOS
# Sintaxis: @pytest.mark.parametrize("valor", [minimo, maximo])
@pytest.mark.parametrize("edad", [0, 18, 100])
def test_limites_edad(edad):
    assert 0 <= edad <= 100

# 45. TEST DE TIPOS — COMPROBAR EL TIPO DE DATO
# Sintaxis: assert isinstance(valor, Tipo)
def test_tipo_dato():
    resultado = 25
    assert isinstance(resultado, int)

# 46. TEST DE CADENA — COMPROBAR TEXTO
# Sintaxis: assert texto == esperado
def test_nombre_usuario():
    nombre = "Ana"
    assert nombre == "Ana"
    assert isinstance(nombre, str)

# 47. TEST DE LISTAS — COMPROBAR COLECCIONES
# Sintaxis: assert elemento in lista; assert len(lista) == cantidad
def test_lista_productos():
    productos = ["Laptop", "Mouse", "Teclado"]
    assert "Mouse" in productos
    assert len(productos) == 3

# 48. TEST DE API — COMPROBAR RESPUESTA HTTP
# Sintaxis: assert respuesta.status_code == codigo
# Requiere: pip install requests
def test_api():
    import requests

    respuesta = requests.get("https://jsonplaceholder.typicode.com/posts/1", timeout=10)

    assert respuesta.status_code == 200
    assert respuesta.json()["id"] == 1

# 49. TEST DE TIEMPO — COMPROBAR DURACIÓN
# Sintaxis: @pytest.mark.timeout(segundos)
# Requiere: pip install pytest-timeout
# Ejecución: pytest --timeout=5 -v
def test_tiempo_ejecucion():
    import time

    inicio = time.perf_counter()
    time.sleep(0.1)
    duracion = time.perf_counter() - inicio

    assert duracion < 1

# 50. TEST DE COBERTURA — MEDIR CÓDIGO EJECUTADO
# Instalación: pip install pytest-cov
# Ejecución: pytest --cov=. --cov-report=term-missing
# La cobertura mide qué partes del código ejecutan las pruebas.

# 51. SKIP — OMITIR UNA PRUEBA
# Sintaxis: @pytest.mark.skip(reason="Motivo")
@pytest.mark.skip(reason="Prueba temporalmente desactivada")
def test_omitido():
    assert 2 + 2 == 4

# 52. XFAIL — PRUEBA CON FALLO ESPERADO
# Sintaxis: @pytest.mark.xfail(reason="Motivo")
@pytest.mark.xfail(reason="Error conocido")
def test_fallo_esperado():
    assert 2 + 2 == 5

# 53. TEST DE UNIDAD — COMPROBAR UNA FUNCIÓN AISLADA
# Sintaxis: def test_unidad(): assert funcion() == esperado
def calcular_descuento(precio, descuento):
    return precio - (precio * descuento / 100)

def test_calcular_descuento():
    assert calcular_descuento(100, 10) == 90

# 54. TEST DE SEGURIDAD BÁSICO — VALIDAR ENTRADAS
# Sintaxis: assert entrada_no_contiene_dato_peligroso
def test_entrada_segura():
    entrada = "usuario123"
    assert "<script>" not in entrada.lower()

# 55. TEST DE ORDEN — COMPROBAR SECUENCIA
# Sintaxis: assert lista == sorted(lista)
def test_orden_lista():
    numeros = [1, 2, 3, 4, 5]
    assert numeros == sorted(numeros)

# ============================================================
# FUNCIONES AUXILIARES PARA LOS EJEMPLOS
# ============================================================

def sumar(a, b):
    return a + b

# ============================================================
# FIN DE ESTRUCTURAS QA / TESTING
# ============================================================