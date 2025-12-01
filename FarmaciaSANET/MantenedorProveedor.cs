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
    public partial class MantenedorProveedor : Form
    {
        public MantenedorProveedor()
        {
            InitializeComponent();
            ListarProveedores();
            EstadoInicio();
        }
        private void EstadoInicio()
        {
            btnAgregar.Enabled = false;
            btnModificar.Enabled = false;
            gbDatosProveedor.Enabled = false;
            txtProveedor.Enabled = false;
            dtpFechaProveedor.Enabled = false;
            cbEstadoProveedor.Enabled = false;
            Limpiar();
        }
        private void Limpiar()
        {
            txtProveedor.Clear();
            txtRUC.Clear();
            txtRazonSocial.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtCorreo.Clear();
            cmbRubro.SelectedIndex = -1;
            cmbCiudad.SelectedIndex = -1;
            dtpFechaProveedor.Value = DateTime.Now;
            cbEstadoProveedor.Checked = true;
        }
        private void ListarProveedores()
        {
            dgvProveedores.DataSource = logProveedor.Instancia.Listar();

            dgvProveedores.Columns["IdCiudad"].Visible = false;
            dgvProveedores.Columns["IdRubro"].Visible = false;

            dgvProveedores.Columns["IdProveedor"].HeaderText = "ID";
            dgvProveedores.Columns["FechaRegistro"].HeaderText = "Fecha de Registro";
            dgvProveedores.Columns["CiudadNombre"].HeaderText = "Ciudad";
            dgvProveedores.Columns["RubroNombre"].HeaderText = "Rubro";
            dgvProveedores.Columns["RazonSocial"].HeaderText = "Razón Social";
            dgvProveedores.Columns["RUC"].HeaderText = "RUC";
            dgvProveedores.Columns["Direccion"].HeaderText = "Dirección";
            dgvProveedores.Columns["Telefono"].HeaderText = "Teléfono";
            dgvProveedores.Columns["Correo"].HeaderText = "Correo";
            dgvProveedores.Columns["Estado"].HeaderText = "Activo";

            dgvProveedores.AutoResizeColumns();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            gbDatosProveedor.Enabled = true;
            txtProveedor.Enabled = false;
            dtpFechaProveedor.Enabled = false;
            cbEstadoProveedor.Enabled = false;
            txtRUC.Enabled = true;
            txtRazonSocial.Enabled = true;
            txtTelefono.Enabled = true;
            txtDireccion.Enabled = true;
            txtCorreo.Enabled = true;
            cmbCiudad.Enabled = true;
            cmbRubro.Enabled = true;
            btnAgregar.Enabled = true;
            btnModificar.Enabled = false;
            Limpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            entProveedor p = new entProveedor()
            {
                IdCiudad = Convert.ToInt32(cmbCiudad.SelectedValue),
                IdRubro = Convert.ToInt32(cmbRubro.SelectedValue),
                RazonSocial = txtRazonSocial.Text,
                RUC = txtRUC.Text,
                Direccion = txtDireccion.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                FechaRegistro = DateTime.Now,
                Estado = true
            };

            if (logProveedor.Instancia.Registrar(p))
            {
                MessageBox.Show("Proveedor registrado.");
                ListarProveedores();
                EstadoInicio();
            }
            else
            {
                MessageBox.Show("Error al registrar.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count > 0)
            {
                gbDatosProveedor.Enabled = true;

                txtProveedor.Enabled = false;
                txtRUC.Enabled = false;
                dtpFechaProveedor.Enabled = false;
                cbEstadoProveedor.Enabled = false;

                txtRazonSocial.Enabled = true;
                txtTelefono.Enabled = true;
                txtDireccion.Enabled = true;
                txtCorreo.Enabled = true;
                cmbCiudad.Enabled = true;
                cmbRubro.Enabled = true;

                btnModificar.Enabled = true;
                btnAgregar.Enabled = false;

                txtProveedor.Text = dgvProveedores.CurrentRow.Cells["IdProveedor"].Value.ToString();
                txtRazonSocial.Text = dgvProveedores.CurrentRow.Cells["RazonSocial"].Value.ToString();
                txtRUC.Text = dgvProveedores.CurrentRow.Cells["RUC"].Value.ToString();
                txtDireccion.Text = dgvProveedores.CurrentRow.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = dgvProveedores.CurrentRow.Cells["Telefono"].Value.ToString();
                txtCorreo.Text = dgvProveedores.CurrentRow.Cells["Correo"].Value.ToString();

                cmbCiudad.SelectedValue = dgvProveedores.CurrentRow.Cells["IdCiudad"].Value;
                cmbRubro.SelectedValue = dgvProveedores.CurrentRow.Cells["IdRubro"].Value;

                dtpFechaProveedor.Value = Convert.ToDateTime(dgvProveedores.CurrentRow.Cells["FechaRegistro"].Value);
                cbEstadoProveedor.Checked = Convert.ToBoolean(dgvProveedores.CurrentRow.Cells["Estado"].Value);
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor.");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            entProveedor p = new entProveedor()
            {
                IdProveedor = int.Parse(txtProveedor.Text),
                IdCiudad = Convert.ToInt32(cmbCiudad.SelectedValue),
                IdRubro = Convert.ToInt32(cmbRubro.SelectedValue),
                RazonSocial = txtRazonSocial.Text,
                RUC = txtRUC.Text,
                Direccion = txtDireccion.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                FechaRegistro = dtpFechaProveedor.Value,
                Estado = cbEstadoProveedor.Checked
            };

            if (logProveedor.Instancia.Editar(p))
            {
                MessageBox.Show("Proveedor actualizado.");
                ListarProveedores();
                EstadoInicio();
            }
            else
            {
                MessageBox.Show("Error al actualizar.");
            }
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un proveedor.");
                return;
            }

            int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["IdProveedor"].Value);

            if (logProveedor.Instancia.Eliminar(id))
            {
                MessageBox.Show("Proveedor deshabilitado.");
                ListarProveedores();
            }
            else
            {
                MessageBox.Show("Error al deshabilitar.");
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.ToLower();

            var lista = logProveedor.Instancia.Listar()
                .Where(x => x.RazonSocial.ToLower().Contains(filtro) ||
                            x.RUC.Contains(filtro))
                .ToList();

            dgvProveedores.DataSource = lista;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            EstadoInicio();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MantenedorProveedor_Load(object sender, EventArgs e)
        {
            CargarCiudad();
            CargarRubro();
        }
        private void CargarCiudad()
        {
            cmbCiudad.DataSource = logCombos.Instancia.ListarCiudad();
            cmbCiudad.DisplayMember = "Nombre";
            cmbCiudad.ValueMember = "IdCiudad";
            cmbCiudad.SelectedIndex = -1;
        }

        private void CargarRubro()
        {
            cmbRubro.DataSource = logCombos.Instancia.ListarRubro();
            cmbRubro.DisplayMember = "Nombre";
            cmbRubro.ValueMember = "IdRubro";
            cmbRubro.SelectedIndex = -1;
        }

    }
}
