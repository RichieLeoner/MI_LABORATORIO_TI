// --------------------------------------------------
// 10. QUEUE (COLA)
// Úsala para: manejar elementos con orden FIFO.
// Primero en entrar, primero en salir.
// --------------------------------------------------

Queue<string> cola = new Queue<string>();

cola.Enqueue("Ana");  // Agregar
cola.Enqueue("Luis");
cola.Enqueue("Pedro");

Console.WriteLine(cola.Peek()); // Consultar primero

Console.WriteLine(cola.Dequeue()); // Extraer primero


