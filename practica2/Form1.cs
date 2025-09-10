using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace practica2
{
    public partial class Form1 : Form
    {
        // Lista general de tareas
        private List<Tarea> listaTareas = new List<Tarea>();

        public Form1()
        {
            InitializeComponent();
        }

        // Clase interna Tarea
        public class Tarea
        {
            public string Codigo { get; set; }
            public string Nombre { get; set; }
            public string Descripcion { get; set; }
            public DateTime Fecha { get; set; }
            public string Lugar { get; set; }
            public string Estado { get; set; }
        }

        // Método para actualizar el DataGridView
        private void ActualizarGrid()
        {
            dgvTareas.DataSource = null;
            dgvTareas.DataSource = listaTareas;
        }

        // Botón Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || cmbEstado.SelectedItem == null)
            {
                MessageBox.Show("Complete los campos obligatorios.");
                return;
            }

            Tarea nueva = new Tarea()
            {
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                Fecha = dtpFecha.Value,
                Lugar = txtLugar.Text,
                Estado = cmbEstado.SelectedItem.ToString()
            };

            listaTareas.Add(nueva);
            ActualizarGrid();
            MessageBox.Show("Tarea agregada correctamente.");
            LimpiarCampos();
        }

        // Botón Editar
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;

                listaTareas[index].Codigo = txtCodigo.Text;
                listaTareas[index].Nombre = txtNombre.Text;
                listaTareas[index].Descripcion = txtDescripcion.Text;
                listaTareas[index].Fecha = dtpFecha.Value;
                listaTareas[index].Lugar = txtLugar.Text;
                listaTareas[index].Estado = cmbEstado.SelectedItem.ToString();

                ActualizarGrid();
                MessageBox.Show("Tarea editada correctamente.");
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Seleccione una tarea para editar.");
            }
        }

        // Botón Eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTareas.SelectedRows.Count > 0)
            {
                int index = dgvTareas.SelectedRows[0].Index;
                listaTareas.RemoveAt(index);
                ActualizarGrid();
                MessageBox.Show("Tarea eliminada correctamente.");
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Seleccione una tarea para eliminar.");
            }
        }

        // Click en celda del DataGridView
        private void dgvTareas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCodigo.Text = dgvTareas.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtNombre.Text = dgvTareas.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtDescripcion.Text = dgvTareas.Rows[e.RowIndex].Cells[2].Value.ToString();
                dtpFecha.Value = (DateTime)dgvTareas.Rows[e.RowIndex].Cells[3].Value;
                txtLugar.Text = dgvTareas.Rows[e.RowIndex].Cells[4].Value.ToString();
                cmbEstado.SelectedItem = dgvTareas.Rows[e.RowIndex].Cells[5].Value.ToString();
            }
        }

        // Limpiar campos de entrada
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtLugar.Clear();
            cmbEstado.SelectedIndex = -1;
        }

        // Evento de prueba en txtNombre
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
        }

        // Evento de prueba en dgvTareas
        private void dgvTareas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        // Búsqueda por código (ejemplo)
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigoBuscado = Btnbuscarcodigo.Text.Trim();

            if (string.IsNullOrEmpty(codigoBuscado))
            {
                MessageBox.Show("Ingrese un código para buscar.");
                return;
            }

            var resultado = listaTareas
                .Where(t => t.Codigo.Equals(codigoBuscado, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (resultado.Count > 0)
            {
                dgvTareas.DataSource = null;
                dgvTareas.DataSource = resultado;
            }
            else
            {
                MessageBox.Show("No se encontró ninguna tarea con ese código.");
            }
        }

        // Mostrar todas las tareas después de una búsqueda
        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void Btnestado_Click(object sender, EventArgs e)
        {
            


        }


        private void Btnbuscarcodigo_Click(object sender, EventArgs e)
        {



            string codigoIngresado = Btncodigo.Text.Trim(); // caja de texto en la pestaña de búsqueda

            if (string.IsNullOrEmpty(codigoIngresado))
            {
                MessageBox.Show("Ingrese un código para buscar.");
                return;
            }

            // Filtrar de la lista la tarea con el código ingresado
            var resultado = listaTareas
                .Where(t => t.Codigo.Equals(codigoIngresado, StringComparison.OrdinalIgnoreCase))
                .Select(t => new
                {
                    Nombre = t.Nombre,
                    Descripción = t.Descripcion,
                    Estado = t.Estado,
                    Lugar = t.Lugar,
                    Fecha = t.Fecha.ToString("dd/MM/yyyy") // mostrar fecha legible
                })
                .ToList();

            if (resultado.Any())
            {
                // Mostrar solo esa tarea en DtaBusqueda
                dgvTareas.DataSource = null;
                dgvTareas.DataSource = resultado;
            }
            else
            {
                MessageBox.Show("No se encontró ninguna tarea con ese código.");
                dgvTareas.DataSource = null; // limpiar el grid si no encontró nada
            }
        }

        private void btBFecha_Click(object sender, EventArgs e)
        {

        }

        private void btnBuscarCodigo_Click(object sender, EventArgs e)
        {


        }
        private void Cmdbusquedacodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmdbuscarestado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Btnbuscarestado_Click(object sender, EventArgs e)
        {
            string EstadoIngresado = cmdbuscaresatado.Text.Trim(); // caja de texto en la pestaña de búsqueda



            if (string.IsNullOrEmpty(EstadoIngresado))
            {
                MessageBox.Show("Ingrese un Estado para buscar.");
                return;
            }

            // Filtrar de la lista la tarea con el código ingresado
            var resultado = listaTareas
                .Where(t => t.Estado.Equals(EstadoIngresado, StringComparison.OrdinalIgnoreCase))
                .Select(t => new
                {
                    Nombre = t.Nombre,
                    Descripción = t.Descripcion,
                    Estado = t.Estado,
                    Lugar = t.Lugar,
                    Fecha = t.Fecha.ToString("dd/MM/yyyy") // mostrar fecha legible
                })
                .ToList();

            if (resultado.Any())
            {
                // Mostrar solo esa tarea en DtaBusqueda
                dgvTareas.DataSource = null;
                dgvTareas.DataSource = resultado;
            }
            else
            {
                MessageBox.Show("No se encontró ninguna tarea con ese código.");
                dgvTareas.DataSource = null; // limpiar el grid si no encontró nada
            }
        }

        private void cmdbusquedafecha_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Btnfecha_Click(object sender, EventArgs e)
        {
            // Tomar las fechas de los DateTimePicker
            DateTime fechaInicio = cmdbusquedafecha.Value.Date;
            DateTime fechaFin = cmbbusqeda3.Value.Date;

            // Validar que la fecha inicio no sea mayor a la fecha fin
            if (fechaInicio > fechaFin)
            {
                MessageBox.Show("La fecha de inicio no puede ser mayor que la fecha de fin.");
                return;
            }

            // Filtrar la lista de tareas por rango de fechas
            var resultado = listaTareas
                .Where(t => t.Fecha.Date >= fechaInicio && t.Fecha.Date <= fechaFin)
                .Select(t => new
                {
                    Nombre = t.Nombre,
                    Descripcion = t.Descripcion,
                    Estado = t.Estado,
                    Lugar = t.Lugar,
                    Fecha = t.Fecha.ToString("dd/MM/yyyy")
                })
                .ToList();
            // Mostrar resultados
            if (resultado.Any())
            {
                dgvTareas.DataSource = null;
                dgvTareas.DataSource = resultado;
            }
            else
            {
                MessageBox.Show("No se encontraron tareas en ese rango de fechas.");
                dgvTareas.DataSource = null;
            }

        }
    }
}

