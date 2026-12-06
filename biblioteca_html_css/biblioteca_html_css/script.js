/* ==========================================================
   DEVLIBRARY - DATOS Y FUNCIONAMIENTO
   Para añadir recursos, duplica un objeto dentro de resources.
   ========================================================== */

const resources = [
  {
    id: 1, type: "HTML", category: "html-estructura", title: "Estructura básica HTML",
    description: "Es el esqueleto inicial de cualquier página web. Define el documento y conecta sus recursos.",
    when: "Al comenzar cualquier documento HTML.",
    tip: "Usa lang=\"es\" para indicar que el contenido está en español.",
    code: `<!DOCTYPE html>\n<html lang="es">\n<head>\n  <meta charset="UTF-8\">\n  <meta name="viewport" content="width=device-width, initial-scale=1.0\">\n  <title>Mi página</title>\n</head>\n<body>\n  <h1>Hola, mundo</h1>\n</body>\n</html>`,
    preview: "title"
  },
  {
    id: 2, type: "HTML", category: "html-texto", title: "Títulos y párrafos",
    description: "Los encabezados organizan el contenido y los párrafos contienen bloques de texto.",
    when: "Para estructurar artículos, páginas, secciones y descripciones.",
    tip: "Mantén una jerarquía lógica: h1, después h2, luego h3.",
    code: `<h1>Título principal</h1>\n<h2>Subtítulo</h2>\n<p>Este es un párrafo de ejemplo.</p>\n<strong>Texto importante</strong>\n<em>Texto enfatizado</em>`,
    preview: "title"
  },
  {
    id: 3, type: "HTML", category: "html-texto", title: "Enlaces",
    description: "La etiqueta a permite navegar a otra página, sección o recurso.",
    when: "Para crear menús, referencias, botones de navegación y enlaces externos.",
    tip: "Usa un texto que explique claramente a dónde lleva el enlace.",
    code: `<a href="https://developer.mozilla.org/">\n  Consultar documentación\n</a>`,
    preview: "link"
  },
  {
    id: 4, type: "HTML", category: "html-texto", title: "Imágenes",
    description: "La etiqueta img incorpora una imagen al contenido de la página.",
    when: "Para mostrar fotografías, ilustraciones, iconos o imágenes de productos.",
    tip: "El atributo alt describe la imagen para accesibilidad y cuando no carga.",
    code: `<img src="imagenes/foto.jpg"\n     alt="Descripción de la imagen"\n     width="300">`,
    preview: "image"
  },
  {
    id: 5, type: "HTML", category: "html-estructura", title: "Listas",
    description: "ul crea listas sin orden y ol crea listas numeradas. li representa cada elemento.",
    when: "Para menús, pasos, características o enumeraciones.",
    tip: "Cada elemento de la lista debe ir dentro de una etiqueta li.",
    code: `<ul>\n  <li>HTML</li>\n  <li>CSS</li>\n  <li>JavaScript</li>\n</ul>\n\n<ol>\n  <li>Diseñar</li>\n  <li>Programar</li>\n</ol>`,
    preview: "list"
  },
  {
    id: 6, type: "HTML", category: "html-formularios", title: "Campo de formulario",
    description: "input permite recibir datos del usuario, como texto, correo, números o contraseñas.",
    when: "En formularios de registro, inicio de sesión, búsqueda y contacto.",
    tip: "Asocia cada campo con una etiqueta label y define el type correcto.",
    code: `<label for="correo">Correo electrónico</label>\n<input\n  type="email"\n  id="correo"\n  name="correo"\n  placeholder="tu@correo.com"\n  required>`,
    preview: "input"
  },
  {
    id: 7, type: "HTML", category: "html-formularios", title: "Botón",
    description: "button crea un control que puede ejecutar una acción o enviar un formulario.",
    when: "Para acciones como guardar, enviar, buscar o abrir un menú.",
    tip: "Dentro de un formulario, especifica type=\"button\" si no quieres enviarlo.",
    code: `<button type="button">\n  Haz clic aquí\n</button>`,
    preview: "button"
  },
  {
    id: 8, type: "HTML", category: "html-semantica", title: "Etiquetas semánticas",
    description: "Dan significado a las distintas partes de la página, tanto al navegador como a las herramientas de accesibilidad.",
    when: "Para organizar cabecera, navegación, contenido principal y pie de página.",
    tip: "Usa main para el contenido principal y evita elegir etiquetas solo por su apariencia.",
    code: `<header>Cabecera</header>\n<nav>Menú de navegación</nav>\n<main>\n  <section>\n    <h2>Una sección</h2>\n    <article>Contenido</article>\n  </section>\n</main>\n<footer>Pie de página</footer>`,
    preview: "semantic"
  },
  {
    id: 9, type: "CSS", category: "css-selectores", title: "Selector de etiqueta",
    description: "Aplica estilos a todos los elementos HTML que tengan el nombre indicado.",
    when: "Cuando quieres establecer estilos generales para etiquetas como body, p o h1.",
    tip: "Un selector de etiqueta afecta a todos los elementos de ese tipo.",
    code: `/* Aplica el estilo a todos los párrafos */\np {\n  color: #344054;\n  font-size: 16px;\n}`,
    preview: "paragraph"
  },
  {
    id: 10, type: "CSS", category: "css-selectores", title: "Clases y selectores",
    description: "Una clase permite aplicar el mismo conjunto de estilos a varios elementos. En CSS se escribe con punto.",
    when: "Cuando quieres reutilizar un diseño en distintos elementos.",
    tip: "En HTML se usa class=\"nombre\" y en CSS se escribe .nombre.",
    code: `/* HTML: <p class="destacado">Hola</p> */\n.destacado {\n  color: #6254e8;\n  font-weight: bold;\n}`,
    preview: "class"
  },
  {
    id: 11, type: "CSS", category: "css-estilos", title: "Color de texto y fondo",
    description: "color cambia el color del texto y background-color cambia el fondo del elemento.",
    when: "Para definir la identidad visual y mejorar el contraste.",
    tip: "Comprueba que el texto se lea bien sobre el color de fondo.",
    code: `.aviso {\n  color: #ffffff;            /* Color del texto */\n  background-color: #6254e8; /* Color del fondo */\n  padding: 12px;\n}`,
    preview: "button"
  },
  {
    id: 12, type: "CSS", category: "css-estilos", title: "Tipografía",
    description: "Controla el tamaño, el grosor, la familia y la alineación del texto.",
    when: "Para establecer jerarquía y facilitar la lectura del contenido.",
    tip: "Usa tamaños consistentes y evita demasiadas familias tipográficas.",
    code: `h1 {\n  font-size: 32px;\n  font-weight: 700;\n  text-align: center;\n  line-height: 1.2;\n}`,
    preview: "title"
  },
  {
    id: 13, type: "CSS", category: "css-modelo", title: "Margin y padding",
    description: "Margin crea espacio exterior. Padding crea espacio interior entre el contenido y el borde.",
    when: "Para controlar la separación entre elementos y el espacio dentro de cajas.",
    tip: "Recuerda: padding está dentro del borde; margin está fuera.",
    code: `.caja {\n  margin: 20px;  /* Espacio exterior */\n  padding: 16px; /* Espacio interior */\n  border: 1px solid #6254e8;\n}`,
    preview: "box"
  },
  {
    id: 14, type: "CSS", category: "css-layout", title: "Display Flex",
    description: "Flexbox organiza elementos en una fila o columna y permite distribuir el espacio entre ellos.",
    when: "Para menús, barras de navegación, grupos de botones y alineación de componentes.",
    tip: "justify-content controla el eje principal y align-items el eje transversal.",
    code: `.contenedor {\n  display: flex;\n  justify-content: center;\n  align-items: center;\n  gap: 12px;\n}`,
    preview: "flex"
  },
  {
    id: 15, type: "CSS", category: "css-layout", title: "Display Grid",
    description: "CSS Grid crea diseños basados en filas y columnas.",
    when: "Para galerías, paneles, tarjetas y estructuras de página en dos dimensiones.",
    tip: "repeat() y minmax() ayudan a crear columnas adaptables.",
    code: `.contenedor {\n  display: grid;\n  grid-template-columns: repeat(3, 1fr);\n  gap: 16px;\n}`,
    preview: "grid"
  },
  {
    id: 16, type: "CSS", category: "css-efectos", title: "Cursor pointer",
    description: "Cambia el cursor a una mano para indicar que un elemento es interactivo.",
    when: "En botones, enlaces personalizados, tarjetas clicables y controles interactivos.",
    tip: "No convierte un elemento en botón: también necesitas una acción accesible, preferiblemente button o a.",
    code: `button {\n  cursor: pointer; /* Muestra la mano */\n}\n\n.tarjeta-clicable {\n  cursor: pointer;\n}`,
    preview: "pointer"
  },
  {
    id: 17, type: "CSS", category: "css-efectos", title: "Hover",
    description: "La pseudoclase :hover aplica estilos cuando el puntero pasa sobre un elemento.",
    when: "Para mostrar al usuario que un botón o enlace responde a la interacción.",
    tip: "No dependas solo de hover: también considera teclado y pantallas táctiles.",
    code: `.boton {\n  background: #6254e8;\n  color: white;\n  transition: background .2s;\n}\n\n.boton:hover {\n  background: #4438b8;\n}`,
    preview: "button"
  },
  {
    id: 18, type: "CSS", category: "css-efectos", title: "Border radius y sombra",
    description: "border-radius redondea las esquinas y box-shadow añade una sombra.",
    when: "Para tarjetas, botones, paneles y ventanas modales.",
    tip: "Usa sombras suaves para dar profundidad sin recargar el diseño.",
    code: `.tarjeta {\n  border-radius: 12px;\n  box-shadow: 0 4px 16px rgba(0,0,0,.10);\n}`,
    preview: "card"
  }
];

// Referencias a los elementos de la página.
const resourceGrid = document.querySelector("#resourceGrid");
const searchInput = document.querySelector("#searchInput");
const typeFilter = document.querySelector("#typeFilter");
const resultCount = document.querySelector("#resultCount");
const totalCount = document.querySelector("#totalCount");
const sectionTitle = document.querySelector("#sectionTitle");
const emptyState = document.querySelector("#emptyState");
const dialog = document.querySelector("#detailDialog");

let currentCategory = "todos";
let currentResource = null;

// Traduce los nombres internos de categoría a títulos visibles.
const categoryNames = {
  todos: "Todo el contenido",
  "html-estructura": "HTML · Estructura",
  "html-texto": "HTML · Textos y enlaces",
  "html-formularios": "HTML · Formularios",
  "html-semantica": "HTML · Semántica",
  "css-selectores": "CSS · Selectores",
  "css-estilos": "CSS · Colores y texto",
  "css-modelo": "CSS · Modelo de caja",
  "css-layout": "CSS · Flexbox y Grid",
  "css-efectos": "CSS · Efectos y estados"
};

// Dibuja las tarjetas según la búsqueda, categoría y tecnología elegida.
function renderResources() {
  const search = searchInput.value.trim().toLowerCase();
  const selectedType = typeFilter.value;

  const filtered = resources.filter(item => {
    const matchesCategory = currentCategory === "todos" || item.category === currentCategory;
    const matchesType = selectedType === "todos" || item.type === selectedType;
    const searchableText = `${item.title} ${item.description} ${item.code} ${item.when}`.toLowerCase();
    return matchesCategory && matchesType && searchableText.includes(search);
  });

  resourceGrid.innerHTML = filtered.map(item => `
    <article class="resource-card" tabindex="0" role="button" data-id="${item.id}" aria-label="Abrir ${item.title}">
      <div class="card-top">
        <span class="tag ${item.type.toLowerCase()}">${item.type}</span>
        <span class="card-symbol">${item.type === "HTML" ? "‹ ›" : "{ }"}</span>
      </div>
      <h3>${item.title}</h3>
      <p>${item.description}</p>
      <div class="card-bottom">Ver explicación y ejemplo →</div>
    </article>
  `).join("");

  resultCount.textContent = `${filtered.length} ${filtered.length === 1 ? "resultado" : "resultados"}`;
  totalCount.textContent = resources.length;
  sectionTitle.textContent = categoryNames[currentCategory] || "Resultados";
  emptyState.classList.toggle("hidden", filtered.length !== 0);
}

// Muestra un ejemplo visual sencillo según el recurso seleccionado.
function makePreview(type) {
  const previews = {
    title: '<h3 class="demo-title">Título de ejemplo</h3>',
    link: '<a href="#" onclick="event.preventDefault()">Enlace de ejemplo</a>',
    image: '<div class="demo-box">Aquí se mostraría la imagen</div>',
    list: '<ul><li>Primer elemento</li><li>Segundo elemento</li></ul>',
    input: '<input type="email" placeholder="Escribe tu correo">',
    button: '<button class="demo-button" type="button">Botón de ejemplo</button>',
    pointer: '<button class="demo-pointer" type="button">Pasa el cursor por aquí</button>',
    flex: '<div class="demo-flex"><span>Elemento 1</span><span>Elemento 2</span><span>Elemento 3</span></div>',
    grid: '<div class="demo-flex"><span>Columna 1</span><span>Columna 2</span><span>Columna 3</span></div>',
    box: '<div class="demo-box">Contenido de la caja</div>',
    card: '<div class="demo-card"><h4>Tarjeta</h4><p>Ejemplo de borde redondeado y sombra.</p></div>',
    paragraph: '<p>Este es un párrafo con estilo aplicado desde CSS.</p>',
    class: '<p style="color:#6254e8;font-weight:bold">Texto con una clase destacada</p>',
    semantic: '<div class="demo-card"><strong>header</strong><p>main · section · footer</p></div>'
  };
  return previews[type] || '<span>Vista previa disponible para este ejemplo.</span>';
}

// Abre la ficha completa del recurso.
function openDetail(id) {
  const item = resources.find(resource => resource.id === Number(id));
  if (!item) return;
  currentResource = item;
  document.querySelector("#detailTag").textContent = item.type;
  document.querySelector("#detailTag").className = `tag ${item.type.toLowerCase()}`;
  document.querySelector("#detailTitle").textContent = item.title;
  document.querySelector("#detailDescription").textContent = item.description;
  document.querySelector("#detailWhen").textContent = item.when;
  document.querySelector("#detailTip").textContent = item.tip;
  document.querySelector("#detailCode").textContent = item.code;
  document.querySelector("#detailPreview").innerHTML = makePreview(item.preview);
  dialog.showModal();
}

// Eventos de los filtros y del menú.
document.querySelectorAll(".nav-item").forEach(button => {
  button.addEventListener("click", () => {
    document.querySelectorAll(".nav-item").forEach(item => item.classList.remove("active"));
    button.classList.add("active");
    currentCategory = button.dataset.category;
    renderResources();
  });
});

searchInput.addEventListener("input", renderResources);
typeFilter.addEventListener("change", renderResources);

// Delegación de eventos: permite abrir las tarjetas creadas dinámicamente.
resourceGrid.addEventListener("click", event => {
  const card = event.target.closest(".resource-card");
  if (card) openDetail(card.dataset.id);
});
resourceGrid.addEventListener("keydown", event => {
  if (event.key === "Enter" || event.key === " ") {
    const card = event.target.closest(".resource-card");
    if (card) { event.preventDefault(); openDetail(card.dataset.id); }
  }
});

// Cerrar la ventana de detalles.
document.querySelector("#closeDialog").addEventListener("click", () => dialog.close());
dialog.addEventListener("click", event => {
  if (event.target === dialog) dialog.close();
});

// Copiar el código de la ficha al portapapeles.
document.querySelector("#copyDetail").addEventListener("click", async () => {
  if (!currentResource) return;
  const button = document.querySelector("#copyDetail");
  try {
    await navigator.clipboard.writeText(currentResource.code);
    button.textContent = "¡Copiado!";
  } catch {
    button.textContent = "No se pudo copiar";
  }
  setTimeout(() => { button.textContent = "Copiar código"; }, 1600);
});

// Atajo Ctrl + K para ir directamente al buscador.
document.addEventListener("keydown", event => {
  if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "k") {
    event.preventDefault();
    searchInput.focus();
  }
});

// Carga inicial.
renderResources();
