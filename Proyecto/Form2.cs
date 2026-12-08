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
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace Proyecto
{
	/// <summary>
	/// Description of Form2.
	/// </summary>
	public partial class Form2 : Form
	{
		private string cadenaConexion;
		private int idSeleccionado = -1;
		
		public Form2()
		{
			InitializeComponent();
			string rutaDb = Path.Combine(Application.StartupPath, "DataBase", "SistemaDB.mdb");
			cadenaConexion = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + rutaDb + ";";
			
			
			txtId.ReadOnly = true; // El Id es Autonumérico en Access
			CargarDatos();
		}
		
		private void CargarDatos(string filtro = "")
		{
			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "SELECT Id, Nombre, Edad, Carrera, Semestre, Promedio FROM TablaPrincipal";
					
					if (!string.IsNullOrWhiteSpace(filtro))
					{
						query += " WHERE Nombre LIKE ? OR Carrera LIKE ?";
					}

					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						if (!string.IsNullOrWhiteSpace(filtro))
						{
							string patron = "%" + filtro.Trim() + "%";
							cmd.Parameters.AddWithValue("@Nombre", patron);
							cmd.Parameters.AddWithValue("@Carrera", patron);
						}

						OleDbDataAdapter da = new OleDbDataAdapter(cmd);
						DataTable dt = new DataTable();
						da.Fill(dt);
						dgvAlumnos.DataSource = dt;
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al cargar alumnos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		
		void BtnSalirClick(object sender, EventArgs e)
		{
			this.Close();
		}
		
		void TxtBuscarTextChanged(object sender, EventArgs e)
		{
			CargarDatos(txtBuscar.Text);
		}
		// Validar campos vacíos 
		private bool ValidarCampos(out int edad, out int semestre, out double promedio)
		{
			edad = 0;
			semestre = 0;
			promedio = 0;

			if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
			    string.IsNullOrWhiteSpace(txtEdad.Text) ||
			    string.IsNullOrWhiteSpace(txtCarrera.Text) ||
			    string.IsNullOrWhiteSpace(txtSemestre.Text) ||
			    string.IsNullOrWhiteSpace(txtPromedio.Text))
			{
				MessageBox.Show("Por favor, completa todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return false;
			}

			if (!int.TryParse(txtEdad.Text.Trim(), out edad) || edad <= 0)
			{
				MessageBox.Show("Ingresa una edad válida (número entero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtEdad.Focus();
				return false;
			}

			if (!int.TryParse(txtSemestre.Text.Trim(), out semestre) || semestre <= 0)
			{
				MessageBox.Show("Ingresa un semestre válido (número entero).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtSemestre.Focus();
				return false;
			}

			if (!double.TryParse(txtPromedio.Text.Trim(), out promedio) || promedio < 0 || promedio > 10)
			{
				MessageBox.Show("Ingresa un promedio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtPromedio.Focus();
				return false;
			}

			return true;
		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			int edad, semestre;
			double promedio;

			if (!ValidarCampos(out edad, out semestre, out promedio))
				return;

			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();

					if (idSeleccionado == -1)
					{
						// CREATE (INSERT)
						string query = "INSERT INTO TablaPrincipal (Nombre, Edad, Carrera, Semestre, Promedio) VALUES (?, ?, ?, ?, ?)";
						using (OleDbCommand cmd = new OleDbCommand(query, conn))
						{
							cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
							cmd.Parameters.AddWithValue("@Edad", edad);
							cmd.Parameters.AddWithValue("@Carrera", txtCarrera.Text.Trim());
							cmd.Parameters.AddWithValue("@Semestre", semestre);
							cmd.Parameters.AddWithValue("@Promedio", promedio);

							cmd.ExecuteNonQuery();
							MessageBox.Show("Alumno registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}
					else
					{
						// UPDATE
						string query = "UPDATE TablaPrincipal SET Nombre = ?, Edad = ?, Carrera = ?, Semestre = ?, Promedio = ? WHERE Id = ?";
						using (OleDbCommand cmd = new OleDbCommand(query, conn))
						{
							cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
							cmd.Parameters.AddWithValue("@Edad", edad);
							cmd.Parameters.AddWithValue("@Carrera", txtCarrera.Text.Trim());
							cmd.Parameters.AddWithValue("@Semestre", semestre);
							cmd.Parameters.AddWithValue("@Promedio", promedio);
							cmd.Parameters.AddWithValue("@Id", idSeleccionado);

							cmd.ExecuteNonQuery();
							MessageBox.Show("Alumno actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						}
					}

					LimpiarCampos();
					CargarDatos(txtBuscar.Text);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al guardar los datos:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		
		void DgvAlumnpsCellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{
				DataGridViewRow fila = dgvAlumnos.Rows[e.RowIndex];
				idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);

				txtId.Text = fila.Cells["Id"].Value.ToString();
				txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
				txtEdad.Text = fila.Cells["Edad"].Value.ToString();
				txtCarrera.Text = fila.Cells["Carrera"].Value.ToString();
				txtSemestre.Text = fila.Cells["Semestre"].Value.ToString();
				txtPromedio.Text = fila.Cells["Promedio"].Value.ToString();
			}
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if (idSeleccionado == -1 || string.IsNullOrWhiteSpace(txtId.Text))
			{
				MessageBox.Show("Selecciona un alumno de la tabla primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			DialogResult confirmacion = MessageBox.Show(
				"¿Seguro que deseas eliminar a " + txtNombre.Text + "?",
				"Confirmar eliminación",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question
			);

			if (confirmacion != DialogResult.Yes)
				return;

			using (OleDbConnection conn = new OleDbConnection(cadenaConexion))
			{
				try
				{
					conn.Open();
					string query = "DELETE FROM TablaPrincipal WHERE Id = ?";
					using (OleDbCommand cmd = new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@Id", idSeleccionado);
						cmd.ExecuteNonQuery();

						MessageBox.Show("Alumno eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						LimpiarCampos();
						CargarDatos(txtBuscar.Text);
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al eliminar el registro:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		private void LimpiarCampos(){
			idSeleccionado = -1;
			txtId.Clear();
			txtNombre.Clear();
			txtEdad.Clear();
			txtCarrera.Clear();
			txtSemestre.Clear();
			txtPromedio.Clear();
			txtNombre.Focus();
		}
		
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			LimpiarCampos();
		}
	}
}
