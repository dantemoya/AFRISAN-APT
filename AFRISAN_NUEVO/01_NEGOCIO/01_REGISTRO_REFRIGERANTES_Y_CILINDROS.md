# PN-01 · Registro de refrigerantes y cilindros

## Estado y objetivo

**Primer proceso a programar, según instrucción de Dante.** La secuencia general
está acordada; el detalle de ingreso, responsables y pesaje inicial sigue en revisión.

Actualización del 29/11/2026 (implementación vigente): el registro funciona sobre
PostgreSQL en Supabase; la primera versión en memoria quedó como antecedente.
Administrador, Bodega y Jefatura mantienen el catálogo de refrigerantes; Administrador y
Bodega registran cilindros con su gas, tara y capacidad, y la base les asigna el código
`AF-00001` (D-47). El pesaje inicial se registra con el alta o después, una sola vez, y
como todo pesaje exige foto de la balanza (D-48). La recarga del mismo envase es un
pesaje `Recarga` con foto que deja el cilindro «Disponible» (D-43). Estas reglas las
definió el responsable del proyecto y falta validarlas con AFRISAN (D-36). Permisos por
ruta en la [especificación de la API](../03_CODIGO/API.md).

Objetivo: comenzar el monitoreo con un catálogo de refrigerantes y un registro
individual de cada cilindro, su gas y su cantidad inicial conocida.

## Actores

- Usuario autorizado para mantener el catálogo: rol exacto pendiente.
- Usuario de bodega que registra el envase y su pesaje: asignación propuesta,
  pendiente de confirmar permisos y posibles autorizaciones.

## Entradas

1. Código/nombre del refrigerante.
2. Identificación del cilindro y número de serie, cuando corresponda.
3. Refrigerante contenido: uno por cilindro.
4. Capacidad máxima de gas y tara del envase.
5. Peso bruto inicial, si se obtiene mediante balanza.

GWP y precios no son necesarios para identificar un cilindro; su fuente,
vigencia y uso en reportes se revisarán en los procesos correspondientes.

## Secuencia propuesta

1. Consultar si el tipo de refrigerante ya está registrado.
2. Si no existe, registrarlo mediante el usuario autorizado; no duplicarlo por
   diferencias de mayúsculas o espacios.
3. Iniciar el registro del cilindro físico.
4. Asignarle el único refrigerante que contiene.
5. Registrar capacidad y tara, distinguiendo sus unidades.
6. Registrar u obtener su identificador único y generar la etiqueta QR.
7. Registrar el primer pesaje con fecha y usuario, cuando se confirme cómo se
   realiza el ingreso. Ese pesaje no debe confundirse con un despacho.
8. Calcular el contenido como peso bruto menos tara, si hay una lectura válida.
9. Confirmar el alta y mostrar el cilindro en la consulta de inventario.

## Reglas propuestas para validar

- Un código identifica un único cilindro.
- Un cilindro contiene un único tipo de refrigerante.
- Capacidad y tara deben ser positivas.
- Un pesaje bruto válido no debe ser menor que la tara ni mayor que tara más capacidad.
- Capacidad máxima no se usa como sustituto del contenido real.
- No inventar peso cero cuando no existe pesaje.
- El contenido no se altera editando un número libre: los registros operativos
  deben explicar sus variaciones.
- Las correcciones y cambios de características con historial necesitan un
  procedimiento específico; no asumir que se puede reemplazar el pasado.

## Resultado esperado

El cilindro queda identificado, asociado a su refrigerante y consultable.
Su disponibilidad operativa y habilitación para despacho dependen de confirmar
las condiciones del ingreso y su estado inicial.

## Pendientes antes de programar

Las preguntas 2, 3, 5 y 6 tienen una respuesta provisional en la implementación (ver la
actualización del 29/11 al inicio); 1 y 4 siguen abiertas.

1. ¿Se reciben cilindros nuevos, recargados o ambos?
2. ¿Se pesa cada cilindro al recibirlo? ¿Quién lo registra?
3. ¿El pesaje inicial exige foto o documento de recepción?
4. ¿Se permite crear un cilindro sin pesarlo y bloquear su despacho hasta pesarlo?
5. ¿Cómo se registra una recarga del mismo envase?
6. ¿Qué rol crea/modifica refrigerantes y qué rol registra cilindros?

## Impacto sobre el esquema SQL existente

Actualización del 29/11/2026: el esquema vigente `afrisan` (`05` a `12`) guarda el
pesaje inicial y la recarga en `Pesaje`, con `Tipo` `Inicial` o `Recarga` y sin OT, y sus
fotos en `EvidenciaPesaje`; así el ingreso no se representa como una salida ficticia.
Detalle en el [diccionario de datos](../02_BASE_DATOS/DICCIONARIO_ESQUEMA_AFRISAN.md).
El modelo anterior guardaba salidas y retornos en `Movimientos`, sin un proceso de ingreso.
