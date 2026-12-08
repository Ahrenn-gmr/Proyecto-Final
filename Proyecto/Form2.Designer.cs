/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 08/12/2026
 * Hora: 07:14 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Proyecto
{
	partial class Form2
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.txtBuscar = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.txtId = new System.Windows.Forms.TextBox();
			this.txtNombre = new System.Windows.Forms.TextBox();
			this.txtEdad = new System.Windows.Forms.TextBox();
			this.txtCarrera = new System.Windows.Forms.TextBox();
			this.txtSemestre = new System.Windows.Forms.TextBox();
			this.txtPromedio = new System.Windows.Forms.TextBox();
			this.btnGuardar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnLimpiar = new System.Windows.Forms.Button();
			this.btnSalir = new System.Windows.Forms.Button();
			this.dgvAlumnos = new System.Windows.Forms.DataGridView();
			this.label3 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.label11 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvAlumnos)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(27, 41);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(121, 32);
			this.label1.TabIndex = 0;
			this.label1.Text = "Buscar:";
			//this.label1.Click += new System.EventHandler(this.Label1Click);
			// 
			// txtBuscar
			// 
			this.txtBuscar.Location = new System.Drawing.Point(154, 41);
			this.txtBuscar.Multiline = true;
			this.txtBuscar.Name = "txtBuscar";
			this.txtBuscar.Size = new System.Drawing.Size(209, 32);
			this.txtBuscar.TabIndex = 1;
			this.txtBuscar.TextChanged += new System.EventHandler(this.TxtBuscarTextChanged);
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(27, 106);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(90, 28);
			this.label2.TabIndex = 2;
			this.label2.Text = "Id:";
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(662, 106);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(121, 28);
			this.label4.TabIndex = 4;
			this.label4.Text = "Promedio:";
			// 
			// label5
			// 
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.Color.White;
			this.label5.Location = new System.Drawing.Point(535, 106);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(121, 28);
			this.label5.TabIndex = 5;
			this.label5.Text = "Semestre:";
			//this.label5.Click += new System.EventHandler(this.Label5Click);
			// 
			// label6
			// 
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.Color.White;
			this.label6.Location = new System.Drawing.Point(397, 106);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(121, 28);
			this.label6.TabIndex = 6;
			this.label6.Text = "Carrera:";
			// 
			// label7
			// 
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.Color.White;
			this.label7.Location = new System.Drawing.Point(270, 106);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(121, 28);
			this.label7.TabIndex = 7;
			this.label7.Text = "Edad:";
			// 
			// label8
			// 
			this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.Color.White;
			this.label8.Location = new System.Drawing.Point(143, 106);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(121, 28);
			this.label8.TabIndex = 8;
			this.label8.Text = "Nombre:";
			// 
			// txtId
			// 
			this.txtId.Location = new System.Drawing.Point(27, 150);
			this.txtId.Multiline = true;
			this.txtId.Name = "txtId";
			this.txtId.Size = new System.Drawing.Size(78, 30);
			this.txtId.TabIndex = 9;
			// 
			// txtNombre
			// 
			this.txtNombre.Location = new System.Drawing.Point(132, 150);
			this.txtNombre.Multiline = true;
			this.txtNombre.Name = "txtNombre";
			this.txtNombre.Size = new System.Drawing.Size(118, 30);
			this.txtNombre.TabIndex = 10;
			// 
			// txtEdad
			// 
			this.txtEdad.Location = new System.Drawing.Point(273, 150);
			this.txtEdad.Multiline = true;
			this.txtEdad.Name = "txtEdad";
			this.txtEdad.Size = new System.Drawing.Size(90, 30);
			this.txtEdad.TabIndex = 11;
			// 
			// txtCarrera
			// 
			this.txtCarrera.Location = new System.Drawing.Point(407, 150);
			this.txtCarrera.Multiline = true;
			this.txtCarrera.Name = "txtCarrera";
			this.txtCarrera.Size = new System.Drawing.Size(121, 30);
			this.txtCarrera.TabIndex = 12;
			// 
			// txtSemestre
			// 
			this.txtSemestre.Location = new System.Drawing.Point(564, 150);
			this.txtSemestre.Multiline = true;
			this.txtSemestre.Name = "txtSemestre";
			this.txtSemestre.Size = new System.Drawing.Size(74, 30);
			this.txtSemestre.TabIndex = 13;
			// 
			// txtPromedio
			// 
			this.txtPromedio.Location = new System.Drawing.Point(689, 150);
			this.txtPromedio.Multiline = true;
			this.txtPromedio.Name = "txtPromedio";
			this.txtPromedio.Size = new System.Drawing.Size(71, 30);
			this.txtPromedio.TabIndex = 14;
			// 
			// btnGuardar
			// 
			this.btnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGuardar.Location = new System.Drawing.Point(37, 222);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(121, 43);
			this.btnGuardar.TabIndex = 15;
			this.btnGuardar.Text = "Guardar";
			this.btnGuardar.UseVisualStyleBackColor = true;
			this.btnGuardar.Click += new System.EventHandler(this.BtnGuardarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnEliminar.Location = new System.Drawing.Point(226, 222);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(121, 43);
			this.btnEliminar.TabIndex = 16;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = true;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLimpiar.Location = new System.Drawing.Point(433, 222);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(121, 43);
			this.btnLimpiar.TabIndex = 17;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = true;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// btnSalir
			// 
			this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSalir.Location = new System.Drawing.Point(629, 222);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(121, 43);
			this.btnSalir.TabIndex = 18;
			this.btnSalir.Text = "Salir";
			this.btnSalir.UseVisualStyleBackColor = true;
			this.btnSalir.Click += new System.EventHandler(this.BtnSalirClick);
			// 
			// dgvAlumnos
			// 
			this.dgvAlumnos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvAlumnos.Location = new System.Drawing.Point(27, 295);
			this.dgvAlumnos.Name = "dgvAlumnos";
			this.dgvAlumnos.RowTemplate.Height = 24;
			this.dgvAlumnos.Size = new System.Drawing.Size(723, 187);
			this.dgvAlumnos.TabIndex = 19;
			this.dgvAlumnos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvAlumnpsCellContentClick);
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(37, 106);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(90, 28);
			this.label3.TabIndex = 2;
			this.label3.Text = "Id:";
			// 
			// label9
			// 
			this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label9.ForeColor = System.Drawing.Color.White;
			this.label9.Location = new System.Drawing.Point(672, 106);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(121, 28);
			this.label9.TabIndex = 4;
			this.label9.Text = "Promedio:";
			// 
			// label10
			// 
			this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label10.ForeColor = System.Drawing.Color.White;
			this.label10.Location = new System.Drawing.Point(545, 106);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(121, 28);
			this.label10.TabIndex = 5;
			this.label10.Text = "Semestre:";
			//this.label10.Click += new System.EventHandler(this.Label5Click);
			// 
			// label11
			// 
			this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label11.ForeColor = System.Drawing.Color.White;
			this.label11.Location = new System.Drawing.Point(407, 106);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(121, 28);
			this.label11.TabIndex = 6;
			this.label11.Text = "Carrera:";
			// 
			// label12
			// 
			this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label12.ForeColor = System.Drawing.Color.White;
			this.label12.Location = new System.Drawing.Point(280, 106);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(121, 28);
			this.label12.TabIndex = 7;
			this.label12.Text = "Edad:";
			// 
			// label13
			// 
			this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label13.ForeColor = System.Drawing.Color.White;
			this.label13.Location = new System.Drawing.Point(153, 106);
			this.label13.Name = "label13";
			this.label13.Size = new System.Drawing.Size(121, 28);
			this.label13.TabIndex = 8;
			this.label13.Text = "Nombre:";
			// 
			// textBox1
			// 
			this.textBox1.Location = new System.Drawing.Point(37, 150);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(78, 30);
			this.textBox1.TabIndex = 9;
			// 
			// textBox2
			// 
			this.textBox2.Location = new System.Drawing.Point(142, 150);
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(118, 30);
			this.textBox2.TabIndex = 10;
			// 
			// textBox3
			// 
			this.textBox3.Location = new System.Drawing.Point(283, 150);
			this.textBox3.Multiline = true;
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(90, 30);
			this.textBox3.TabIndex = 11;
			// 
			// Form2
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
			this.ClientSize = new System.Drawing.Size(813, 504);
			this.Controls.Add(this.dgvAlumnos);
			this.Controls.Add(this.btnSalir);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnGuardar);
			this.Controls.Add(this.txtPromedio);
			this.Controls.Add(this.txtSemestre);
			this.Controls.Add(this.txtCarrera);
			this.Controls.Add(this.textBox3);
			this.Controls.Add(this.txtEdad);
			this.Controls.Add(this.textBox2);
			this.Controls.Add(this.txtNombre);
			this.Controls.Add(this.textBox1);
			this.Controls.Add(this.txtId);
			this.Controls.Add(this.label13);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.label12);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.label11);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label9);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtBuscar);
			this.Controls.Add(this.label1);
			this.Name = "Form2";
			this.Text = "Gestion de alumnos(CRUD)";
			((System.ComponentModel.ISupportInitialize)(this.dgvAlumnos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox textBox3;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.DataGridView dgvAlumnos;
		private System.Windows.Forms.Button btnSalir;
		private System.Windows.Forms.Button btnLimpiar;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnGuardar;
		private System.Windows.Forms.TextBox txtPromedio;
		private System.Windows.Forms.TextBox txtSemestre;
		private System.Windows.Forms.TextBox txtCarrera;
		private System.Windows.Forms.TextBox txtEdad;
		private System.Windows.Forms.TextBox txtNombre;
		private System.Windows.Forms.TextBox txtId;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtBuscar;
		private System.Windows.Forms.Label label1;
	}
}
