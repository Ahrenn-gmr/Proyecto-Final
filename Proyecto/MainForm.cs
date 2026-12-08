/*
 * Creado por SharpDevelop.
 * Usuario: ahren
 * Fecha: 08/12/2026
 * Hora: 07:14 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace Proyecto
{
	/// <summary>
	/// Formulario de inicio de sesión conectado a SistemaDB.mdb.
	/// </summary>
	public partial class MainForm : Form
	{
		private string rutaDb;
		private string cadenaConexion;

		public MainForm()
		{
			InitializeComponent();
			rutaDb = Path.Combine(Application.StartupPath, "DataBase", "SistemaDB.mdb");
			cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + rutaDb + ";";
		}

		private void BtnIngresarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor, ingresa usuario y contraseña.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();

					// Ajusta el nombre de la tabla y las columnas si en tu .mdb se llaman distinto
					string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=? AND Contraseña=?";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						// En OleDb el orden de los parámetros debe coincidir con los signos ?
						cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@Contraseña", txtContraseña.Text.Trim());

						int coincidencias = Convert.ToInt32(cmd.ExecuteScalar());

						if (coincidencias > 0)
						{
							MessageBox.Show("¡Bienvenido al Sistema, " + txtUsuario.Text + "!", "Acceso Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

							// Cambia Form1 por el formulario destino al que quieras navegar
							Form1 menu = new Form1();
							menu.Show();
							this.Hide();
						}
						else
						{
							MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error de conexión con la base de datos:\n" + ex.Message, "Error crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	}
}