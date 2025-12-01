using CapaEntidad;
using CapaLogica;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmaciaSANET
{
    public partial class MantenedorCliente : Form
    {
        public MantenedorCliente()
        {
            InitializeComponent();
            ListarClientes();
            EstadoInicio();
        }
        private void EstadoInicio()
        {
            btnAgregar.Enabled = false;
            btnModificar.Enabled = false;
            gbDatosCliente.Enabled = false;
            txtCliente.Enabled = false;
            dtpFechaCliente.Enabled = false;
            cbEstado.Enabled = false;

            Limpiar();
        }
        private void Limpiar()
        {
            txtCliente.Clear();
            txtDNI.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            dtpFechaCliente.Value = DateTime.Now;
            cbEstado.Checked = true;
        }
        private void ListarClientes()
        {
            dgvClientes.DataSource = logCliente.Instancia.Listar();

            dgvClientes.Columns["IdCliente"].HeaderText = "ID";
            dgvClientes.Columns["DNI"].HeaderText = "D.N.I";
            dgvClientes.Columns["Nombre"].HeaderText = "Nombre";
            dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
            dgvClientes.Columns["Direccion"].HeaderText = "Dirección";
            dgvClientes.Columns["FechaRegistro"].HeaderText = "Fecha de Registro";
            dgvClientes.Columns["Estado"].HeaderText = "Activo";

            dgvClientes.AutoResizeColumns();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            gbDatosCliente.Enabled = true;
            txtCliente.Enabled = false;
            dtpFechaCliente.Enabled = false;
            cbEstado.Enabled = false;
            btnAgregar.Enabled = true;
            btnModificar.Enabled = false;
            Limpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            entCliente cli = new entCliente()
            {
                Nombre = txtNombre.Text,
                DNI = txtDNI.Text,
                Telefono = txtTelefono.Text,
                Direccion = txtDireccion.Text,
                FechaRegistro = dtpFechaCliente.Value,
                Estado = cbEstado.Checked
            };

            if (logCliente.Instancia.Registrar(cli))
            {
                MessageBox.Show("Cliente registrado correctamente.");
                ListarClientes();
                EstadoInicio();
            }
            else
            {
                MessageBox.Show("Error al registrar.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count > 0)
            {
                gbDatosCliente.Enabled = true;
                btnModificar.Enabled = true;
                btnAgregar.Enabled = false;
                txtCliente.Enabled = false;
                txtDNI.Enabled = false;
                dtpFechaCliente.Enabled = false;
                cbEstado.Enabled = false;

                txtCliente.Text = dgvClientes.CurrentRow.Cells["IdCliente"].Value.ToString();
                txtNombre.Text = dgvClientes.CurrentRow.Cells["Nombre"].Value.ToString();
                txtDNI.Text = dgvClientes.CurrentRow.Cells["DNI"].Value.ToString();
                txtTelefono.Text = dgvClientes.CurrentRow.Cells["Telefono"].Value.ToString();
                txtDireccion.Text = dgvClientes.CurrentRow.Cells["Direccion"].Value.ToString();
                dtpFechaCliente.Value = Convert.ToDateTime(dgvClientes.CurrentRow.Cells["FechaRegistro"].Value);
                cbEstado.Checked = Convert.ToBoolean(dgvClientes.CurrentRow.Cells["Estado"].Value);
            }
            else
            {
                MessageBox.Show("Seleccione un cliente.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            entCliente cli = new entCliente()
            {
                IdCliente = int.Parse(txtCliente.Text),
                Nombre = txtNombre.Text,
                DNI = txtDNI.Text,
                Telefono = txtTelefono.Text,
                Direccion = txtDireccion.Text,
                FechaRegistro = dtpFechaCliente.Value,
                Estado = cbEstado.Checked
            };

            if (logCliente.Instancia.Editar(cli))
            {
                MessageBox.Show("Cliente actualizado.");
                ListarClientes();
                EstadoInicio();
            }
            else
            {
                MessageBox.Show("Error al actualizar.");
            }
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            int id = Convert.ToInt32(dgvClientes.CurrentRow.Cells["IdCliente"].Value);

            if (logCliente.Instancia.Eliminar(id))
            {
                MessageBox.Show("Cliente eliminado.");
                ListarClientes();
            }
            else
            {
                MessageBox.Show("Error al eliminar.");
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            EstadoInicio();

            txtCliente.Enabled = false;
            dtpFechaCliente.Enabled = false;
            cbEstado.Enabled = false;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();

            var lista = logCliente.Instancia.Listar()
                .Where(x => x.Nombre.ToLower().Contains(filtro) ||
                            x.DNI.Contains(filtro))
                .ToList();

            dgvClientes.DataSource = lista;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
