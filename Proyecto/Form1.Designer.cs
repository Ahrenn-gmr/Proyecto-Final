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
	partial class Form1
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			this.btnGesticru = new System.Windows.Forms.Button();
			this.btnAcerca = new System.Windows.Forms.Button();
			this.btnCerrarSes = new System.Windows.Forms.Button();
			this.btnSalir = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// btnGesticru
			// 
			this.btnGesticru.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGesticru.Image = ((System.Drawing.Image)(resources.GetObject("btnGesticru.Image")));
			this.btnGesticru.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnGesticru.Location = new System.Drawing.Point(3, 138);
			this.btnGesticru.Name = "btnGesticru";
			this.btnGesticru.Size = new System.Drawing.Size(192, 124);
			this.btnGesticru.TabIndex = 0;
			this.btnGesticru.Text = "Gestion/ CRUD";
			this.btnGesticru.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnGesticru.UseVisualStyleBackColor = true;
			this.btnGesticru.Click += new System.EventHandler(this.BtnGesticruClick);
			// 
			// btnAcerca
			// 
			this.btnAcerca.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAcerca.Image = ((System.Drawing.Image)(resources.GetObject("btnAcerca.Image")));
			this.btnAcerca.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnAcerca.Location = new System.Drawing.Point(215, 138);
			this.btnAcerca.Name = "btnAcerca";
			this.btnAcerca.Size = new System.Drawing.Size(192, 124);
			this.btnAcerca.TabIndex = 1;
			this.btnAcerca.Text = "Acerca de:";
			this.btnAcerca.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnAcerca.UseVisualStyleBackColor = true;
			this.btnAcerca.Click += new System.EventHandler(this.BtnAcercaClick);
			// 
			// btnCerrarSes
			// 
			this.btnCerrarSes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCerrarSes.Image = ((System.Drawing.Image)(resources.GetObject("btnCerrarSes.Image")));
			this.btnCerrarSes.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnCerrarSes.Location = new System.Drawing.Point(429, 138);
			this.btnCerrarSes.Name = "btnCerrarSes";
			this.btnCerrarSes.Size = new System.Drawing.Size(192, 124);
			this.btnCerrarSes.TabIndex = 2;
			this.btnCerrarSes.Text = "Cerrar Sesión";
			this.btnCerrarSes.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnCerrarSes.UseVisualStyleBackColor = true;
			this.btnCerrarSes.Click += new System.EventHandler(this.BtnCerrarSesClick);
			// 
			// btnSalir
			// 
			this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSalir.Image = ((System.Drawing.Image)(resources.GetObject("btnSalir.Image")));
			this.btnSalir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnSalir.Location = new System.Drawing.Point(636, 138);
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.Size = new System.Drawing.Size(192, 124);
			this.btnSalir.TabIndex = 3;
			this.btnSalir.Text = "Salir";
			this.btnSalir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnSalir.UseVisualStyleBackColor = true;
			this.btnSalir.Click += new System.EventHandler(this.BtnSalirClick);
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(332, 31);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(175, 79);
			this.label1.TabIndex = 4;
			this.label1.Text = "Menu";
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(18)))), ((int)(((byte)(18)))));
			this.ClientSize = new System.Drawing.Size(840, 457);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnSalir);
			this.Controls.Add(this.btnCerrarSes);
			this.Controls.Add(this.btnAcerca);
			this.Controls.Add(this.btnGesticru);
			this.Name = "Form1";
			this.Text = "Form1";
			//this.Load += new System.EventHandler(this.Form1Load);
			this.ResumeLayout(false);
		}
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button btnSalir;
		private System.Windows.Forms.Button btnCerrarSes;
		private System.Windows.Forms.Button btnAcerca;
		private System.Windows.Forms.Button btnGesticru;
	}
}
