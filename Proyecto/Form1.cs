/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 08/12/2026
 * Hora: 07:14 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Proyecto
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		public Form1()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		private void BtnGesticruClick(object sender, EventArgs e)
		{
		    this.Hide();
		    Form2 frm2 = new Form2();
		    frm2.ShowDialog();
		    this.Show();
		}
		
		private void BtnAcercaClick(object sender, EventArgs e)
		{
		    this.Hide();
		    Form3 frm3 = new Form3();
		    frm3.ShowDialog();
		    this.Show();
		}
		
		private void BtnCerrarSesClick(object sender, EventArgs e)
		{
		    this.Hide();
		    MainForm main = new MainForm();
		    main.ShowDialog();
		    this.Close();
		}
		
		private void BtnSalirClick(object sender, EventArgs e)
		{
		    Application.Exit();
		}
	}
}
