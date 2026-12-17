namespace Parcial_FInal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblCodigo = new Label();
            lblCosto = new Label();
            lblProducto = new Label();
            lblMinimo = new Label();
            lblMovimiento = new Label();
            lblResumen = new Label();
            lblExistencia = new Label();
            txtCodigo = new TextBox();
            txtCosto = new TextBox();
            txtProducto = new TextBox();
            txtExistencia = new TextBox();
            txtMinimo = new TextBox();
            txtMovimiento = new TextBox();
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(38, 42);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(61, 20);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Codigo:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(38, 96);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(50, 20);
            lblCosto.TabIndex = 1;
            lblCosto.Text = "Costo:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(286, 51);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(72, 20);
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Producto:";
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(553, 96);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(63, 20);
            lblMinimo.TabIndex = 4;
            lblMinimo.Text = "Minimo:";
            // 
            // lblMovimiento
            // 
            lblMovimiento.AutoSize = true;
            lblMovimiento.Location = new Point(38, 155);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(92, 20);
            lblMovimiento.TabIndex = 5;
            lblMovimiento.Text = "Movimiento:";
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(38, 208);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(363, 20);
            lblResumen.TabIndex = 6;
            lblResumen.Text = "Existencia actual: 0  Valor del inventario: RD$ 0.00";
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Location = new Point(286, 96);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(77, 20);
            lblExistencia.TabIndex = 3;
            lblExistencia.Text = "Existencia:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(119, 42);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 7;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(119, 106);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(125, 27);
            txtCosto.TabIndex = 8;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(406, 48);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(357, 27);
            txtProducto.TabIndex = 9;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(406, 89);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(125, 27);
            txtExistencia.TabIndex = 10;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(638, 93);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(125, 27);
            txtMinimo.TabIndex = 11;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(136, 152);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(85, 27);
            txtMovimiento.TabIndex = 12;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Location = new Point(288, 167);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(81, 24);
            rbtEntrada.TabIndex = 13;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "Entrada";
            rbtEntrada.UseVisualStyleBackColor = true;
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(406, 167);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(71, 24);
            rbtSalida.TabIndex = 14;
            rbtSalida.TabStop = true;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(38, 284);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(134, 81);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(198, 284);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(118, 81);
            btnAplicar.TabIndex = 16;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(344, 284);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(123, 81);
            btnNuevo.TabIndex = 17;
            btnNuevo.Text = "Nuevo Producto";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(638, 284);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(141, 81);
            btnSalir.TabIndex = 18;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevo);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(txtMovimiento);
            Controls.Add(txtMinimo);
            Controls.Add(txtExistencia);
            Controls.Add(txtProducto);
            Controls.Add(txtCosto);
            Controls.Add(txtCodigo);
            Controls.Add(lblResumen);
            Controls.Add(lblMovimiento);
            Controls.Add(lblMinimo);
            Controls.Add(lblExistencia);
            Controls.Add(lblProducto);
            Controls.Add(lblCosto);
            Controls.Add(lblCodigo);
            Name = "Form1";
            Text = "Almacen La Economica - Inventario (frmInventario)";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblCosto;
        private Label lblProducto;
        private Label lblMinimo;
        private Label lblMovimiento;
        private Label lblResumen;
        private Label lblExistencia;
        private TextBox txtCodigo;
        private TextBox txtCosto;
        private TextBox txtProducto;
        private TextBox txtExistencia;
        private TextBox txtMinimo;
        private TextBox txtMovimiento;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
    }
}