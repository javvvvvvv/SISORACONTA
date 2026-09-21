# Especificación: Chat Interno Estilo 2012 y Sistema de Notificaciones

## 1. Interfaz de Chat (Estilo Facebook Retro 2012)
- **Layout Global**: El chat no debe ser una página completa de enrutamiento. Debe operar mediante ventanas flotantes (docked windows) ancladas a la parte inferior derecha de la pantalla (bottom-right edge).
- **Comportamiento de Ventanas**: 
  - El usuario puede tener múltiples ventanitas de chat abiertas simultáneamente para hablar con distintos colaboradores.
  - Al hacer clic en un contacto de la barra lateral derecha (Sidebar de contactos del despacho), se abre una ventana emergente en la base de la pantalla.
  - Las ventanas deben poder minimizarse (quedando solo la barra de título con el nombre del usuario).
  - UI de las ventanas: Cabecera limpia en azul, área de mensajes con globos de diálogo (burbujas claras para el receptor, azules para el emisor) y una caja de texto en la parte inferior para escribir.
- **Backend (SignalR)**: Conexión persistente mediante el Hub de SignalR en `.NET`. El historial se guarda en la tabla `MensajeChatInterno`.

## 2. Reparación del Centro de Notificaciones (La Campanita)
- **Componente Bell UI**: El ícono de la campanita en el Header superior (Top Bar) debe mostrar un "badge" numérico real.
- **Lógica de Estado**: 
  - Al recibir un evento por SignalR (ej. nueva tarea asignada, comentario, mención `@`), el contador incrementa automáticamente.
  - Al hacer clic en la campanita, se abre un Dropdown menu mostrando la lista de las últimas 10 notificaciones no leídas con estilo limpio y enlaces profundos.
  - Se debe poder marcar como leída (`is_read = true`) al hacer clic en una notificación específica, descontando el contador.