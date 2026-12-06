// --------------------------------------------------
// 11. STACK (PILA)
// Úsala para: manejar elementos con orden LIFO.
// Último en entrar, primero en salir.
// --------------------------------------------------

Stack<int> pila = new Stack<int>();

pila.Push(10); // Agregar
pila.Push(20);
pila.Push(30);

Console.WriteLine(pila.Peek()); // Consultar cima

Console.WriteLine(pila.Pop()); // Extraer cima


