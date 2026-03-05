namespace Laboratorio_de_repaso__2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageCliente = new System.Windows.Forms.TabPage();
            this.dataGridViewCliente = new System.Windows.Forms.DataGridView();
            this.buttonCliente = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBoxDireccion = new System.Windows.Forms.TextBox();
            this.textBoxNombre = new System.Windows.Forms.TextBox();
            this.textBoxNit = new System.Windows.Forms.TextBox();
            this.tabPageVehiculos = new System.Windows.Forms.TabPage();
            this.dataGridViewVehiculos = new System.Windows.Forms.DataGridView();
            this.buttonGuardarVehiculo = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDownPrecioKilometro = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxColor = new System.Windows.Forms.TextBox();
            this.textBoxModelo = new System.Windows.Forms.TextBox();
            this.textBoxMarca = new System.Windows.Forms.TextBox();
            this.textBoxPlaca = new System.Windows.Forms.TextBox();
            this.tabPageAlquileres = new System.Windows.Forms.TabPage();
            this.buttonRegistrarAlquiler = new System.Windows.Forms.Button();
            this.dateTimePickerFechaDevolucion = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.numericUpDownKmRecorrido = new System.Windows.Forms.NumericUpDown();
            this.dateTimePickerFechaAlquiler = new System.Windows.Forms.DateTimePicker();
            this.textBoxPlacaAlquiler = new System.Windows.Forms.TextBox();
            this.textBoxNitAlquiler = new System.Windows.Forms.TextBox();
            this.tabPageReporte = new System.Windows.Forms.TabPage();
            this.buttonReporte = new System.Windows.Forms.Button();
            this.labelMayorKm = new System.Windows.Forms.Label();
            this.dataGridViewReporte = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPageCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCliente)).BeginInit();
            this.tabPageVehiculos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVehiculos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPrecioKilometro)).BeginInit();
            this.tabPageAlquileres.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownKmRecorrido)).BeginInit();
            this.tabPageReporte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReporte)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.AllowDrop = true;
            this.tabControl1.Controls.Add(this.tabPageCliente);
            this.tabControl1.Controls.Add(this.tabPageVehiculos);
            this.tabControl1.Controls.Add(this.tabPageAlquileres);
            this.tabControl1.Controls.Add(this.tabPageReporte);
            this.tabControl1.Location = new System.Drawing.Point(6, 7);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(789, 436);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.Tag = "";
            // 
            // tabPageCliente
            // 
            this.tabPageCliente.Controls.Add(this.dataGridViewCliente);
            this.tabPageCliente.Controls.Add(this.buttonCliente);
            this.tabPageCliente.Controls.Add(this.label3);
            this.tabPageCliente.Controls.Add(this.label2);
            this.tabPageCliente.Controls.Add(this.label1);
            this.tabPageCliente.Controls.Add(this.textBoxDireccion);
            this.tabPageCliente.Controls.Add(this.textBoxNombre);
            this.tabPageCliente.Controls.Add(this.textBoxNit);
            this.tabPageCliente.Location = new System.Drawing.Point(4, 25);
            this.tabPageCliente.Name = "tabPageCliente";
            this.tabPageCliente.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCliente.Size = new System.Drawing.Size(781, 407);
            this.tabPageCliente.TabIndex = 0;
            this.tabPageCliente.Text = "Cliente";
            this.tabPageCliente.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCliente
            // 
            this.dataGridViewCliente.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewCliente.Location = new System.Drawing.Point(354, 31);
            this.dataGridViewCliente.Name = "dataGridViewCliente";
            this.dataGridViewCliente.RowHeadersWidth = 51;
            this.dataGridViewCliente.RowTemplate.Height = 24;
            this.dataGridViewCliente.Size = new System.Drawing.Size(421, 300);
            this.dataGridViewCliente.TabIndex = 7;
            // 
            // buttonCliente
            // 
            this.buttonCliente.Location = new System.Drawing.Point(159, 237);
            this.buttonCliente.Name = "buttonCliente";
            this.buttonCliente.Size = new System.Drawing.Size(150, 41);
            this.buttonCliente.TabIndex = 6;
            this.buttonCliente.Text = "Guardar";
            this.buttonCliente.UseVisualStyleBackColor = true;
            this.buttonCliente.Click += new System.EventHandler(this.buttonCliente_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(87, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Direccion";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(87, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nombre";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Nit";
            // 
            // textBoxDireccion
            // 
            this.textBoxDireccion.Location = new System.Drawing.Point(159, 176);
            this.textBoxDireccion.Name = "textBoxDireccion";
            this.textBoxDireccion.Size = new System.Drawing.Size(168, 22);
            this.textBoxDireccion.TabIndex = 2;
            // 
            // textBoxNombre
            // 
            this.textBoxNombre.Location = new System.Drawing.Point(159, 109);
            this.textBoxNombre.Name = "textBoxNombre";
            this.textBoxNombre.Size = new System.Drawing.Size(168, 22);
            this.textBoxNombre.TabIndex = 1;
            // 
            // textBoxNit
            // 
            this.textBoxNit.Location = new System.Drawing.Point(159, 42);
            this.textBoxNit.Name = "textBoxNit";
            this.textBoxNit.Size = new System.Drawing.Size(168, 22);
            this.textBoxNit.TabIndex = 0;
            // 
            // tabPageVehiculos
            // 
            this.tabPageVehiculos.Controls.Add(this.dataGridViewVehiculos);
            this.tabPageVehiculos.Controls.Add(this.buttonGuardarVehiculo);
            this.tabPageVehiculos.Controls.Add(this.label8);
            this.tabPageVehiculos.Controls.Add(this.numericUpDownPrecioKilometro);
            this.tabPageVehiculos.Controls.Add(this.label7);
            this.tabPageVehiculos.Controls.Add(this.label6);
            this.tabPageVehiculos.Controls.Add(this.label5);
            this.tabPageVehiculos.Controls.Add(this.label4);
            this.tabPageVehiculos.Controls.Add(this.textBoxColor);
            this.tabPageVehiculos.Controls.Add(this.textBoxModelo);
            this.tabPageVehiculos.Controls.Add(this.textBoxMarca);
            this.tabPageVehiculos.Controls.Add(this.textBoxPlaca);
            this.tabPageVehiculos.Location = new System.Drawing.Point(4, 25);
            this.tabPageVehiculos.Name = "tabPageVehiculos";
            this.tabPageVehiculos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageVehiculos.Size = new System.Drawing.Size(781, 407);
            this.tabPageVehiculos.TabIndex = 1;
            this.tabPageVehiculos.Text = "Vehiculos";
            this.tabPageVehiculos.UseVisualStyleBackColor = true;
            // 
            // dataGridViewVehiculos
            // 
            this.dataGridViewVehiculos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewVehiculos.Location = new System.Drawing.Point(312, 24);
            this.dataGridViewVehiculos.Name = "dataGridViewVehiculos";
            this.dataGridViewVehiculos.RowHeadersWidth = 51;
            this.dataGridViewVehiculos.RowTemplate.Height = 24;
            this.dataGridViewVehiculos.Size = new System.Drawing.Size(463, 258);
            this.dataGridViewVehiculos.TabIndex = 12;
            // 
            // buttonGuardarVehiculo
            // 
            this.buttonGuardarVehiculo.Location = new System.Drawing.Point(157, 345);
            this.buttonGuardarVehiculo.Name = "buttonGuardarVehiculo";
            this.buttonGuardarVehiculo.Size = new System.Drawing.Size(138, 43);
            this.buttonGuardarVehiculo.TabIndex = 11;
            this.buttonGuardarVehiculo.Text = "Guardar";
            this.buttonGuardarVehiculo.UseVisualStyleBackColor = true;
            this.buttonGuardarVehiculo.Click += new System.EventHandler(this.buttonGuardarVehiculo_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 307);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(128, 16);
            this.label8.TabIndex = 10;
            this.label8.Text = "Precio por Kilometro";
            // 
            // numericUpDownPrecioKilometro
            // 
            this.numericUpDownPrecioKilometro.Location = new System.Drawing.Point(157, 301);
            this.numericUpDownPrecioKilometro.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownPrecioKilometro.Name = "numericUpDownPrecioKilometro";
            this.numericUpDownPrecioKilometro.Size = new System.Drawing.Size(160, 22);
            this.numericUpDownPrecioKilometro.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(57, 251);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 16);
            this.label7.TabIndex = 8;
            this.label7.Text = "Color";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(52, 184);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 16);
            this.label6.TabIndex = 7;
            this.label6.Text = "Modelo";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(58, 119);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 16);
            this.label5.TabIndex = 6;
            this.label5.Text = "Marca";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(57, 58);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Placa";
            // 
            // textBoxColor
            // 
            this.textBoxColor.Location = new System.Drawing.Point(122, 245);
            this.textBoxColor.Name = "textBoxColor";
            this.textBoxColor.Size = new System.Drawing.Size(160, 22);
            this.textBoxColor.TabIndex = 3;
            // 
            // textBoxModelo
            // 
            this.textBoxModelo.Location = new System.Drawing.Point(122, 182);
            this.textBoxModelo.Name = "textBoxModelo";
            this.textBoxModelo.Size = new System.Drawing.Size(160, 22);
            this.textBoxModelo.TabIndex = 2;
            // 
            // textBoxMarca
            // 
            this.textBoxMarca.Location = new System.Drawing.Point(123, 118);
            this.textBoxMarca.Name = "textBoxMarca";
            this.textBoxMarca.Size = new System.Drawing.Size(160, 22);
            this.textBoxMarca.TabIndex = 1;
            // 
            // textBoxPlaca
            // 
            this.textBoxPlaca.Location = new System.Drawing.Point(123, 55);
            this.textBoxPlaca.Name = "textBoxPlaca";
            this.textBoxPlaca.Size = new System.Drawing.Size(161, 22);
            this.textBoxPlaca.TabIndex = 0;
            // 
            // tabPageAlquileres
            // 
            this.tabPageAlquileres.Controls.Add(this.buttonRegistrarAlquiler);
            this.tabPageAlquileres.Controls.Add(this.dateTimePickerFechaDevolucion);
            this.tabPageAlquileres.Controls.Add(this.label13);
            this.tabPageAlquileres.Controls.Add(this.label12);
            this.tabPageAlquileres.Controls.Add(this.label11);
            this.tabPageAlquileres.Controls.Add(this.label10);
            this.tabPageAlquileres.Controls.Add(this.label9);
            this.tabPageAlquileres.Controls.Add(this.numericUpDownKmRecorrido);
            this.tabPageAlquileres.Controls.Add(this.dateTimePickerFechaAlquiler);
            this.tabPageAlquileres.Controls.Add(this.textBoxPlacaAlquiler);
            this.tabPageAlquileres.Controls.Add(this.textBoxNitAlquiler);
            this.tabPageAlquileres.Location = new System.Drawing.Point(4, 25);
            this.tabPageAlquileres.Name = "tabPageAlquileres";
            this.tabPageAlquileres.Size = new System.Drawing.Size(781, 407);
            this.tabPageAlquileres.TabIndex = 2;
            this.tabPageAlquileres.Text = "Alquileres";
            this.tabPageAlquileres.UseVisualStyleBackColor = true;
            // 
            // buttonRegistrarAlquiler
            // 
            this.buttonRegistrarAlquiler.Location = new System.Drawing.Point(175, 333);
            this.buttonRegistrarAlquiler.Name = "buttonRegistrarAlquiler";
            this.buttonRegistrarAlquiler.Size = new System.Drawing.Size(163, 35);
            this.buttonRegistrarAlquiler.TabIndex = 12;
            this.buttonRegistrarAlquiler.Text = "Registrar";
            this.buttonRegistrarAlquiler.UseVisualStyleBackColor = true;
            this.buttonRegistrarAlquiler.Click += new System.EventHandler(this.buttonRegistrarAlquiler_Click);
            // 
            // dateTimePickerFechaDevolucion
            // 
            this.dateTimePickerFechaDevolucion.Location = new System.Drawing.Point(191, 229);
            this.dateTimePickerFechaDevolucion.Name = "dateTimePickerFechaDevolucion";
            this.dateTimePickerFechaDevolucion.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerFechaDevolucion.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(36, 284);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(140, 16);
            this.label13.TabIndex = 9;
            this.label13.Text = "Kilometros Recorridos";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(36, 229);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(116, 16);
            this.label12.TabIndex = 8;
            this.label12.Text = "Fecha Devolucion";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(36, 171);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 16);
            this.label11.TabIndex = 7;
            this.label11.Text = "Fecha de Alquiler";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(36, 117);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(97, 16);
            this.label10.TabIndex = 6;
            this.label10.Text = "Placa Vehiculo";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(53, 51);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 16);
            this.label9.TabIndex = 5;
            this.label9.Text = "Nit Cliente";
            // 
            // numericUpDownKmRecorrido
            // 
            this.numericUpDownKmRecorrido.Location = new System.Drawing.Point(190, 282);
            this.numericUpDownKmRecorrido.Name = "numericUpDownKmRecorrido";
            this.numericUpDownKmRecorrido.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownKmRecorrido.TabIndex = 4;
            // 
            // dateTimePickerFechaAlquiler
            // 
            this.dateTimePickerFechaAlquiler.Location = new System.Drawing.Point(190, 166);
            this.dateTimePickerFechaAlquiler.Name = "dateTimePickerFechaAlquiler";
            this.dateTimePickerFechaAlquiler.Size = new System.Drawing.Size(200, 22);
            this.dateTimePickerFechaAlquiler.TabIndex = 2;
            // 
            // textBoxPlacaAlquiler
            // 
            this.textBoxPlacaAlquiler.Location = new System.Drawing.Point(190, 111);
            this.textBoxPlacaAlquiler.Name = "textBoxPlacaAlquiler";
            this.textBoxPlacaAlquiler.Size = new System.Drawing.Size(122, 22);
            this.textBoxPlacaAlquiler.TabIndex = 1;
            // 
            // textBoxNitAlquiler
            // 
            this.textBoxNitAlquiler.Location = new System.Drawing.Point(191, 45);
            this.textBoxNitAlquiler.Name = "textBoxNitAlquiler";
            this.textBoxNitAlquiler.Size = new System.Drawing.Size(121, 22);
            this.textBoxNitAlquiler.TabIndex = 0;
            // 
            // tabPageReporte
            // 
            this.tabPageReporte.Controls.Add(this.buttonReporte);
            this.tabPageReporte.Controls.Add(this.labelMayorKm);
            this.tabPageReporte.Controls.Add(this.dataGridViewReporte);
            this.tabPageReporte.Location = new System.Drawing.Point(4, 25);
            this.tabPageReporte.Name = "tabPageReporte";
            this.tabPageReporte.Size = new System.Drawing.Size(781, 407);
            this.tabPageReporte.TabIndex = 3;
            this.tabPageReporte.Text = "Reporte";
            this.tabPageReporte.UseVisualStyleBackColor = true;
            // 
            // buttonReporte
            // 
            this.buttonReporte.Location = new System.Drawing.Point(358, 360);
            this.buttonReporte.Name = "buttonReporte";
            this.buttonReporte.Size = new System.Drawing.Size(158, 35);
            this.buttonReporte.TabIndex = 2;
            this.buttonReporte.Text = "Generar Reporte";
            this.buttonReporte.UseVisualStyleBackColor = true;
            this.buttonReporte.Click += new System.EventHandler(this.buttonReporte_Click);
            // 
            // labelMayorKm
            // 
            this.labelMayorKm.AutoSize = true;
            this.labelMayorKm.Location = new System.Drawing.Point(219, 369);
            this.labelMayorKm.Name = "labelMayorKm";
            this.labelMayorKm.Size = new System.Drawing.Size(115, 16);
            this.labelMayorKm.TabIndex = 1;
            this.labelMayorKm.Text = "Mayor Kilometraje";
            // 
            // dataGridViewReporte
            // 
            this.dataGridViewReporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewReporte.Location = new System.Drawing.Point(3, 3);
            this.dataGridViewReporte.Name = "dataGridViewReporte";
            this.dataGridViewReporte.RowHeadersWidth = 51;
            this.dataGridViewReporte.RowTemplate.Height = 24;
            this.dataGridViewReporte.Size = new System.Drawing.Size(775, 347);
            this.dataGridViewReporte.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(868, 473);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageCliente.ResumeLayout(false);
            this.tabPageCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCliente)).EndInit();
            this.tabPageVehiculos.ResumeLayout(false);
            this.tabPageVehiculos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewVehiculos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPrecioKilometro)).EndInit();
            this.tabPageAlquileres.ResumeLayout(false);
            this.tabPageAlquileres.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownKmRecorrido)).EndInit();
            this.tabPageReporte.ResumeLayout(false);
            this.tabPageReporte.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewReporte)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageCliente;
        private System.Windows.Forms.TabPage tabPageVehiculos;
        private System.Windows.Forms.TabPage tabPageAlquileres;
        private System.Windows.Forms.TextBox textBoxNit;
        private System.Windows.Forms.DataGridView dataGridViewCliente;
        private System.Windows.Forms.Button buttonCliente;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxDireccion;
        private System.Windows.Forms.TextBox textBoxNombre;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxColor;
        private System.Windows.Forms.TextBox textBoxModelo;
        private System.Windows.Forms.TextBox textBoxMarca;
        private System.Windows.Forms.TextBox textBoxPlaca;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDownPrecioKilometro;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridViewVehiculos;
        private System.Windows.Forms.Button buttonGuardarVehiculo;
        private System.Windows.Forms.NumericUpDown numericUpDownKmRecorrido;
        private System.Windows.Forms.DateTimePicker dateTimePickerFechaAlquiler;
        private System.Windows.Forms.TextBox textBoxPlacaAlquiler;
        private System.Windows.Forms.TextBox textBoxNitAlquiler;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button buttonRegistrarAlquiler;
        private System.Windows.Forms.DateTimePicker dateTimePickerFechaDevolucion;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TabPage tabPageReporte;
        private System.Windows.Forms.Label labelMayorKm;
        private System.Windows.Forms.DataGridView dataGridViewReporte;
        private System.Windows.Forms.Button buttonReporte;
    }
}

