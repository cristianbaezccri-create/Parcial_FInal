using System;
using System.Globalization;
using System.Windows.Forms;

namespace Parcial_FInal
{
    public partial class Form1 : Form
    {
        private bool productoRegistrado = false;
        private string codigoActual = string.Empty;
        private string nombreProductoActual = string.Empty;
        private decimal costoUnitario = 0m;
        private int existenciaActual = 0;
        private int stockMinimo = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            rbtEntrada.Checked = true;
            EstablecerEstadoControles(registrado: false);
            ActualizarResumen();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            string codigo = txtCodigo.Text.Trim();
            string producto = txtProducto.Text.Trim();
            bool esValido = true;

            if (string.IsNullOrWhiteSpace(codigo))
            {
                errorProvider1.SetError(txtCodigo, "Ingrese el código del producto.");
                esValido = false;
            }
            else if (codigo.Length != 3 || !EsSoloDigitos(codigo))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 3 dígitos numéricos.");
                esValido = false;
            }

            if (string.IsNullOrWhiteSpace(producto))
            {
                errorProvider1.SetError(txtProducto, "Ingrese el nombre del producto.");
                esValido = false;
            }

            if (!IntentarLeerDecimal(txtCosto.Text, out decimal costo) || costo <= 0m)
            {
                errorProvider1.SetError(txtCosto, "Ingrese un costo válido mayor que 0.");
                esValido = false;
            }

            if (!int.TryParse(txtExistencia.Text.Trim(), out int existencia) || existencia < 0)
            {
                errorProvider1.SetError(txtExistencia, "Ingrese una existencia inicial válida (0 o mayor).");
                esValido = false;
            }

            if (!int.TryParse(txtMinimo.Text.Trim(), out int minimo) || minimo < 0)
            {
                errorProvider1.SetError(txtMinimo, "Ingrese un stock mínimo válido (0 o mayor).");
                esValido = false;
            }

            if (!esValido)
            {
                return;
            }

            codigoActual = codigo;
            nombreProductoActual = producto;
            costoUnitario = costo;
            existenciaActual = existencia;
            stockMinimo = minimo;
            productoRegistrado = true;

            EstablecerEstadoControles(registrado: true);
            ActualizarResumen();
            VerificarStockMinimo();

            MessageBox.Show(
                $"Producto '{nombreProductoActual}' registrado correctamente.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!productoRegistrado)
            {
                MessageBox.Show(
                    "Primero debe registrar un producto antes de aplicar movimientos.",
                    "Sin producto registrado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!rbtEntrada.Checked && !rbtSalida.Checked)
            {
                errorProvider1.SetError(rbtSalida, "Seleccione Entrada o Salida.");
                return;
            }

            if (!int.TryParse(txtMovimiento.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "Ingrese una cantidad de movimiento mayor que 0.");
                return;
            }

            if (rbtEntrada.Checked)
            {
                existenciaActual += cantidad;
            }
            else
            {
                if (cantidad > existenciaActual)
                {
                    errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia actual.");
                    MessageBox.Show(
                        $"No hay suficiente existencia. Disponible: {existenciaActual}.",
                        "Stock insuficiente",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                existenciaActual -= cantidad;
            }

            txtMovimiento.Clear();
            ActualizarResumen();
            VerificarStockMinimo();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            productoRegistrado = false;
            codigoActual = string.Empty;
            nombreProductoActual = string.Empty;
            costoUnitario = 0m;
            existenciaActual = 0;
            stockMinimo = 0;

            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();
            rbtEntrada.Checked = true;

            EstablecerEstadoControles(registrado: false);
            ActualizarResumen();
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void EstablecerEstadoControles(bool registrado)
        {
            txtCodigo.Enabled = !registrado;
            txtProducto.Enabled = !registrado;
            txtCosto.Enabled = !registrado;
            txtExistencia.Enabled = !registrado;
            txtMinimo.Enabled = !registrado;
            btnRegistrar.Enabled = !registrado;

            txtMovimiento.Enabled = registrado;
            rbtEntrada.Enabled = registrado;
            rbtSalida.Enabled = registrado;
            btnAplicar.Enabled = registrado;
        }

        private void ActualizarResumen()
        {
            decimal valorInventario = existenciaActual * costoUnitario;
            CultureInfo culturaRD = new CultureInfo("es-DO");

            if (!productoRegistrado)
            {
                lblResumen.Text = $"Existencia actual: 0  Valor del inventario: {0m.ToString("C2", culturaRD)}";
                return;
            }

            lblResumen.Text = $"Existencia actual: {existenciaActual}  Valor del inventario: {valorInventario.ToString("C2", culturaRD)}";
        }

        private void VerificarStockMinimo()
        {
            if (productoRegistrado && existenciaActual <= stockMinimo)
            {
                MessageBox.Show(
                    $"Alerta: el producto '{nombreProductoActual}' ({codigoActual}) está en o por debajo del stock mínimo ({stockMinimo}).",
                    "Alerta de stock mínimo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
            }
        }

        private static bool EsSoloDigitos(string texto)
        {
            foreach (char c in texto)
            {
                if (!char.IsDigit(c))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IntentarLeerDecimal(string texto, out decimal valor)
        {
            string limpio = texto.Trim();
            if (decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.CurrentCulture, out valor))
            {
                return true;
            }
            if (decimal.TryParse(limpio, NumberStyles.Number, CultureInfo.InvariantCulture, out valor))
            {
                return true;
            }
            valor = 0m;
            return false;
        }
    }
}