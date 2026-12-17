# Almacén La Económica - Control de Inventario (Caso 4)

**Autor:** Cristian Oscar Baez Mota  
**Matrícula:** 2026-1169  
**Carrera:** Ingeniería de Software (3.er semestre) — Universidad Central del Este (UCE)

Aplicación de escritorio en **C# (Windows Forms)** desarrollada en Visual Studio para el registro de productos, control de entradas y salidas de inventario, cálculo del valor total en existencia y alertas de stock mínimo.

## Funcionalidades

- **Registro de productos:** valida código numérico de 3 dígitos, nombre del producto, costo unitario mayor que `0`, existencia inicial y stock mínimo.
- **Validación con `ErrorProvider`:** marca los campos con datos inválidos o faltantes mediante íconos y mensajes de error en el formulario.
- **Movimientos de inventario:** aplica **Entrada** o **Salida** sobre el producto registrado e impide salidas que superen la existencia disponible.
- **Resumen en tiempo real:** muestra la existencia actual y el valor total del inventario en formato moneda (`RD$`).
- **Alerta de stock mínimo:** avisa cuando la existencia actual llega a ser igual o menor que el stock mínimo establecido.
- **Control del flujo:** habilita o bloquea campos según el estado del registro, permite iniciar un **Nuevo Producto** y cerrar con **Salir**.

## Controles principales (`Form1`)

- **Datos del producto:** `txtCodigo`, `txtProducto`, `txtCosto`, `txtExistencia`, `txtMinimo`
- **Movimientos:** `txtMovimiento`, `rbtEntrada`, `rbtSalida`
- **Etiquetas:** `lblCodigo`, `lblProducto`, `lblCosto`, `lblExistencia`, `lblMinimo`, `lblMovimiento`, `lblResumen`
- **Botones:** `btnRegistrar`, `btnAplicar`, `btnNuevo`, `btnSalir`
- **Validación:** `errorProvider1`

## Cómo ejecutar

1. Abre el proyecto **`Parcial_FInal`** en **Visual Studio**.
2. Guarda todos los archivos (`Ctrl + Shift + S`).
3. Compila con `Ctrl + Shift + B` y ejecuta con `F5`.

<img width="812" height="497" alt="image" src="https://github.com/user-attachments/assets/d2eaf9ec-df11-4658-8c7d-57c4e76a1c39" />
<img width="807" height="485" alt="image" src="https://github.com/user-attachments/assets/bc2f366b-8c66-46d8-b4a3-206fdb0cb456" />
<img width="1135" height="640" alt="image" src="https://github.com/user-attachments/assets/beec5c02-ed78-4bd1-9ea9-1d9f916c44a7" />
<img width="833" height="522" alt="image" src="https://github.com/user-attachments/assets/fecaf1e7-dbf3-4234-a51b-60d30bd14f52" />
<img width="801" height="497" alt="image" src="https://github.com/user-attachments/assets/dfbd2859-2d3b-4400-8476-a0c1faa2b5ee" />
<img width="1098" height="598" alt="image" src="https://github.com/user-attachments/assets/8909b5a2-907d-4b16-8166-fda06d799a18" />
<img width="812" height="497" alt="image" src="https://github.com/user-attachments/assets/8fe39744-f6e5-4be9-b783-360b3b5cfc01" />

