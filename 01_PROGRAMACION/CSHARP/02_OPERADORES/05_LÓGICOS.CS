// --------------------------------------------------
// 5. OPERADORES LÓGICOS
// Úsalos para: combinar o negar condiciones.
// --------------------------------------------------

bool esMayor = true;
bool tieneLicencia = false;

Console.WriteLine(esMayor && tieneLicencia); // AND: false
Console.WriteLine(esMayor || tieneLicencia); // OR: true
Console.WriteLine(!esMayor);                 // NOT: false

// AND: ambas condiciones deben ser verdaderas.
// OR: al menos una condición debe ser verdadera.
// NOT: invierte el resultado lógico.