# Manual de usuario de AFRISAN

Guía de uso por rol del sistema de gestión y trazabilidad de refrigerantes.
Versión del **29/11/2026**, escrita a partir de las pantallas de `Afrisan.Nuevo.Web`. Incluye la devolución,
la anulación y la recarga (migración 11), los códigos cortos, la foto en todo pesaje y los datos del pedido
(D-47 a D-49), los gráficos propios (D-51), la ayuda del QR para elegir cilindros (D-52) y la validación del RUT (DEF-08).
Pendiente de revisar con usuarios de AFRISAN en la sesión de aceptación (G09).

## 1. Conceptos básicos

- **Cilindro:** envase con código QR propio (`AF-00001`; los registrados antes del 16/11 conservan su código largo `AFR-…`), un solo tipo de gas, tara y capacidad en gramos.
- **Orden de trabajo (OT):** pedido de reemplazo o agregado de gas en una sucursal. Avanza así:
  `Asignada → EnProcesoDespacho → EnTerreno → PendienteBodega → PendienteRevision → Cerrada`.
  Bodega puede **devolver** la OT de `PendienteBodega` a `EnTerreno` con un motivo, y el
  Autorizador puede **anular** una OT `Asignada` que todavía no tiene retiros ni trabajos (`Anulada`).
- **Cilindro vacío:** el cilindro retirado de una sucursal vuelve a Bodega como «Vacío». No se
  entrega a otra OT hasta que Bodega registra su **recarga**.
- **Pesaje:** lectura bruta de la balanza en gramos (envase + gas), siempre con foto. Un pesaje confirmado no se borra ni se edita; si está mal, se pide una **rectificación**.
- **Roles:** Técnico, Bodega, Autorizador, Jefatura y Administrador. Cada pantalla muestra solo lo que el rol puede hacer.

## 2. Ingreso y sesión

1. Abrir la dirección de AFRISAN en el navegador del computador o del celular.
2. Escribir correo y contraseña, y pulsar **Entrar a AFRISAN →**.
3. La sesión dura **2 horas**. Para salir, usar **Salir** en la esquina superior.

Reglas de seguridad:

- Con 5 contraseñas incorrectas seguidas, la cuenta se bloquea 15 minutos.
- Si hay demasiados intentos desde la misma red, la API pide esperar un minuto.
- Si el Administrador cambia tu rol o tu contraseña, tu sesión se cierra y debes ingresar de nuevo.
- La cámara solo funciona si la dirección usa HTTPS. Si no está disponible, puedes subir una foto.

**Identificar un cilindro:** en *Identificar cilindro*, escanea el QR con la cámara, sube una foto de la etiqueta
o escribe el código (`AF-00001`, `AF-1` o `1`), el número de serie o la dirección de la ficha. Si la ficha se
abre desde el QR, indica cuánto tardó desde la lectura.

## 3. Técnico

Menú: **Mis órdenes de trabajo** e **Identificar cilindro**.

1. **Ver mis OT:** en *Mis órdenes de trabajo* aparecen solo las OT asignadas a ti.
2. **Retirar el cilindro de Bodega:** dentro de la OT, en *Retiro de bodega por el técnico*:
   - elige un cilindro disponible del gas pedido, de la lista o con **Escanear QR del cilindro**; pésalo y toma la foto de la balanza;
   - pulsa **Confirmar retiro e iniciar despacho**. El cilindro queda bajo tu custodia.
3. **Registrar el trabajo en la sucursal:** en *Cambios y agregados*, pulsa **+ Registrar trabajo físico**.
   - *Reemplazo:* indica el cilindro retirado de la sucursal y el instalado, con el peso bruto de ambos. Puedes elegirlos de la
     lista o con **Escanear QR del cilindro**: el QR no es obligatorio, pero evita elegir un envase equivocado (D-52).
   - *Agregado:* solo el cilindro instalado.
   - Adjunta al menos una foto del pesaje de cada cilindro. No se acepta la misma foto para dos envases.
   - **Guardar borrador local** guarda el trabajo en el celular. **Guardar y sincronizar borrador** lo envía a la API.
   - Revisa los datos y pulsa **Confirmar cambio con evidencias**. Después de confirmar ya no se edita.
   - El peso del cilindro instalado no puede diferir en más de **200 g** del peso con que salió de Bodega, y el retirado no puede pesar más de 200 g sobre su último peso registrado. Si la balanza marca otra cosa, revisa la lectura o registra una incidencia.
4. **Entregar el cilindro retirado:** de vuelta en Bodega, pulsa **Informar entrega del retirado en bodega**.
5. **Terminar:** pulsa **Enviar trabajo a revisión de Bodega**. Si quedó un retiro sin hacer, explica el motivo.
   - Si Bodega **devuelve** la OT, vuelve a `EnTerreno` con el aviso *Bodega devolvió esta OT al técnico* y su motivo. Corrige lo indicado (incidencia o rectificación de peso) y vuelve a enviarla.
6. **Problemas o pesos mal registrados:**
   - para avisar un problema, usa *Incidencia o solicitud de rectificación* y pulsa **Enviar para revisión**;
   - para corregir un pesaje ya confirmado de tu OT abierta, entra a **Revisar y rectificar pesajes confirmados**, propone el peso con motivo y foto, y pulsa **Enviar al Autorizador**.

### Sin conexión

- Los borradores y fotos quedan guardados en el navegador del celular, aunque cierres la pestaña.
- Al recuperar señal, abre *Mis órdenes de trabajo* y pulsa **Sincronizar pendientes**. Los reintentos no duplican registros.
- Si otra pestaña cambió el mismo borrador, la pantalla ofrece conservar tus datos o tomar la versión de la API.
- La sesión no se extiende sin conexión: si vencen las 2 horas, debes ingresar otra vez con señal. Los borradores se conservan.
- La solicitud de rectificación requiere conexión.

## 4. Bodega

Menú: **Resumen**, **Órdenes de trabajo**, **Inventario de cilindros**, **Refrigerantes**, **Identificar cilindro**, **Mantenedores** y **Límites por sucursal**.

- **Registrar cilindros:** en *Inventario de cilindros*, crea el cilindro con gas, tara y capacidad. Si registras su peso inicial, adjunta la foto de la balanza; también puedes pesarlo después, en su detalle, con su foto. Desde el detalle se descarga el QR para etiquetarlo.
- **Recibir un cilindro retirado:** cuando el técnico informa la entrega, en la OT, *Recepción oficial de bodega*: elige el cilindro (de la lista o con **Escanear QR del cilindro**), pésalo, escribe el peso bruto, adjunta la foto de la balanza y pulsa **Confirmar recepción física**. También se reciben aquí los cilindros despachados que no se usaron. El cilindro retirado de la sucursal queda «Vacío»; el despachado que no se usó vuelve «Disponible».
- **Registrar una recarga:** cuando un cilindro «Vacío» vuelve recargado, abre su detalle, en *Registrar recarga* escribe el peso bruto, adjunta la foto de la balanza y pulsa **Registrar recarga**. Queda «Disponible» para nuevas OT.
- **Aprobar la OT:** cuando el técnico la envía (`PendienteBodega`), revisa cilindros, pesos y fotos, marca la confirmación y pulsa **Aprobar y enviar al Autorizador**. No se puede aprobar mientras haya incidencias sin conclusión o rectificaciones pendientes.
- **Devolver la OT:** si algo no corresponde, en *Devolver al técnico* escribe el motivo (mínimo 5 caracteres) y pulsa **Devolver la OT al técnico**. La OT vuelve a `EnTerreno`.
- **Incidencias:** en *Incidencia o solicitud de rectificación*, describe el problema y pulsa **Enviar para revisión**.
- **Rectificar un pesaje confirmado:** en la OT, **Revisar y rectificar pesajes confirmados** → *Solicitar corrección*: peso propuesto, motivo y foto → **Enviar al Autorizador**.
- **Refrigerantes:** en *Mantenedores* puedes editar, desactivar o reactivar gases. No se desactiva un gas con OT abiertas.
- **Límites:** en *Límites por sucursal* defines límites semanales o mensuales por sucursal y gas, salvo que Jefatura haya bloqueado su edición.

## 5. Autorizador

Menú: **Resumen**, **Órdenes de trabajo**, **Inventario**, **Refrigerantes**, **Identificar cilindro** y **Límites por sucursal**.

1. **Crear una OT:** en *Órdenes de trabajo* → **+ Nueva OT**, completa sucursal, técnico, quién lo pidió en el cliente, la prioridad, la fecha programada (hoy o después), el pedido por refrigerante (gramos solicitados y autorizados) y los cilindros a retirar de la sucursal.
   - **Anular una OT:** mientras siga `Asignada` y sin retiros ni trabajos, en *Anular OT* escribe el motivo y pulsa **Anular OT**. Los cilindros previstos para retiro quedan libres.
2. **Revisar incidencias:** en cualquier etapa abierta de la OT, escribe la conclusión y pulsa **Registrar conclusión**. Bodega no puede aprobar hasta que respondas las incidencias.
3. **Revisar fotos y cerrar:** las fotos se habilitan después de la aprobación de Bodega. Compáralas con los registros, pulsa **Aprobar fotos y registro** y luego **Verificar y cerrar OT**.
4. **Rectificaciones:** en *Revisar y rectificar pesajes confirmados*, abre **Ver evidencia de la corrección** y elige **Aprobar peso propuesto** o **Rechazar solicitud** con una conclusión. Una OT con solicitudes pendientes no se puede cerrar.
5. **Límites:** consultar el avance del período y guardar mediciones.

## 6. Jefatura

Menú: **Resumen**, **Órdenes de trabajo**, **Inventario**, **Refrigerantes**, **Identificar cilindro**, **Gráficos**, **Mantenedores**, **Precios y costos** y **Límites por sucursal**.

- **Gráficos:** indicadores y gráficos de inventario, órdenes de trabajo, trabajo en terreno, consumo por sucursal y valoración del refrigerante. Elige el período (o un atajo: 7, 30 o 90 días, 12 meses), la sucursal, el gas o el técnico y pulsa **Aplicar filtros**: los filtros valen para todos los gráficos. En *Actividad en el período* eliges qué medir y si agrupar por día, semana o mes; al pasar el puntero o tocar una columna se ve su valor, y **Ver tabla de datos** muestra todos los valores. Las reglas de cada indicador están en [GRAFICOS.md](GRAFICOS.md).
- **Precios y costos:** consultar precios por gramo y valoraciones guardadas. Solo el Administrador las registra.
- **Límites:** definir límites, bloquear o habilitar la edición por Bodega y registrar la conclusión cuando una medición supera el límite (**Revisar exceso**).

## 7. Administrador

Menú: todas las pantallas de consulta, más **Administración**, **Mantenedores**, **Bajas de cilindros**, **Precios y costos** y **Gráficos**.

- **Usuarios (`/administracion`):**
  - crea una cuenta con correo, rol y una contraseña inicial de al menos 12 caracteres;
  - en **Gestionar** puedes activar o desactivar la cuenta, cambiar el rol o restablecer la contraseña;
  - no puedes modificar tu propia cuenta;
  - no se desactiva ni se cambia de rol a un técnico con OT abiertas o cilindros en custodia.
- **Clientes y sucursales:** se crean en *Administración* y se editan o desactivan en *Mantenedores*. El RUT del cliente se valida con su dígito verificador y se guarda sin puntos (`76123456-0`). No se desactiva un cliente o una sucursal con OT abiertas o cilindros instalados.
- **Bajas de cilindros:** registra la baja como *Chatarra* o *Inactivo* con un motivo. La baja queda en el historial y la aplicación no permite revertirla.
- **Precios y costos:**
  - registra el precio por gramo en CLP, EUR, USD o UF, con su fecha de vigencia;
  - para otras monedas, ingresa el valor manual de CLP por unidad;
  - para valorar una operación confirmada, elige el precio de su gas y escribe los gramos que se valoran.
- **Gráficos:** los mismos de Jefatura. Las valoraciones que registras en *Precios y costos* se suman al costo del refrigerante.

## 8. Mensajes frecuentes

| Situación | Qué hacer |
| --- | --- |
| *Credenciales incorrectas, cuenta inactiva o temporalmente bloqueada* | Revisar el correo y la contraseña. Tras 5 errores, esperar 15 minutos o pedir al Administrador que restablezca la contraseña. |
| Demasiados intentos de inicio de sesión | Esperar un minuto. |
| *Tu rol no puede realizar esta acción* | La acción corresponde a otro rol. |
| Peso rechazado por estar fuera de rango | Revisar la lectura: va en gramos, incluye el envase y debe estar entre la tara y la tara más la capacidad. |
| Foto rechazada por repetida o por formato | Tomar una foto distinta para cada cilindro, en JPEG, PNG o WebP de hasta 4 MiB. |
| Conflicto de versión del borrador | Elegir si se conservan tus datos o la versión de la API. |
| *El peso instalado difiere en más de 200 g…* | El gas no se consume antes de instalar: revisar la lectura de la balanza. Si el peso de salida estaba mal, pedir una rectificación. |
| El cilindro no aparece para retirar | Puede estar «Vacío»: Bodega debe registrar su recarga primero. |
| *El cilindro leído (…) no está en la lista de esta pantalla* | El QR es de otro envase: revisar el cilindro o elegirlo de la lista. |
| *Ingresa un RUT válido, con su dígito verificador* | Revisar el RUT; se acepta con o sin puntos (`76.123.456-0`). |
| Bodega no puede aprobar: *Incidencias sin revisar* o rectificación pendiente | El Autorizador debe responder la incidencia o resolver la rectificación; si el error es del técnico, Bodega devuelve la OT. |
