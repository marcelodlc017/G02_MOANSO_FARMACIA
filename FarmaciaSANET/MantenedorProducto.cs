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
    public partial class MantenedorProducto : Form
    {
        public MantenedorProducto()
        {
            InitializeComponent();
            dgvM.Refresh();
            EstadoInicioMedicamento();
            ListarMedicamento();
            CargarComboProveedorMedicamento();

            dgvPG.Refresh();
            EstadoInicioProductoGeneral();
            ListarProductoGeneral();
            CargarComboProveedorPG();

            ListarProductos();
        }
        #region Funciones de inicio y limpieza
        private void EstadoInicioMedicamento()
        {
            gbDatosM.Enabled = false;
            btnAgregarM.Enabled = false;
            btnModificarM.Enabled = false;

            txtProductoM.Enabled = false;
            cmbProveedorM.Enabled = false;
            txtNombreM.Enabled = false;
            txtPrecioM.Enabled = false;
            txtStockM.Enabled = false;
            cbRequiereRecetaM.Enabled = false;
            txtComposicionM.Enabled = false;
            txtPresentacionM.Enabled = false;
            txtLoteM.Enabled = false;
            dtpFechaVencimientoM.Enabled = false;
            dtpFechaRegistroM.Enabled = false;
            cbEstadoM.Enabled = false;

            LimpiarMedicamento();
        }
        private void HabilitarMedicamento(bool estado)
        {
            txtNombreM.Enabled = estado;
            cmbProveedorM.Enabled = estado;
            txtPrecioM.Enabled = estado;
            txtStockM.Enabled = estado;
            cbRequiereRecetaM.Enabled = estado;
            txtComposicionM.Enabled = estado;
            txtPresentacionM.Enabled = estado;
            txtLoteM.Enabled = estado;
            dtpFechaVencimientoM.Enabled = estado;
        }
        private void LimpiarMedicamento()
        {
            txtProductoM.Clear();
            cmbProveedorM.SelectedIndex = -1;
            txtNombreM.Clear();
            txtPrecioM.Clear();
            txtStockM.Clear();
            cbRequiereRecetaM.Checked = false;
            txtComposicionM.Clear();
            txtPresentacionM.Clear();
            txtLoteM.Clear();
            dtpFechaVencimientoM.Value = DateTime.Now;
            dtpFechaRegistroM.Value = DateTime.Now;
            cbEstadoM.Checked = true;
            txtBuscarM.Clear();
        }
        private void EstadoInicioProductoGeneral()
        {
            gbDatosPG.Enabled = false;
            btnAgregarPG.Enabled = false;
            btnModificarPG.Enabled = false;

            txtProductoPG.Enabled = false;
            cmbProveedorPG.Enabled = false;
            txtNombrePG.Enabled = false;
            txtPrecioPG.Enabled = false;
            txtStockPG.Enabled = false;
            txtCategoriaPG.Enabled = false;
            txtDescripcionPG.Enabled = false;
            dtpFechaRegistroPG.Enabled = false;
            cbEstadoPG.Enabled = false;

            LimpiarProductoGeneral();
        }
        private void HabilitarProductoGeneral(bool estado)
        {
            txtNombrePG.Enabled = estado;
            cmbProveedorPG.Enabled = estado;
            txtPrecioPG.Enabled = estado;
            txtStockPG.Enabled = estado;
            txtCategoriaPG.Enabled = estado;
            txtDescripcionPG.Enabled = estado;
        }
        private void LimpiarProductoGeneral()
        {
            txtProductoPG.Clear();
            cmbProveedorPG.SelectedIndex = -1;
            txtNombrePG.Clear();
            txtPrecioPG.Clear();
            txtStockPG.Clear();
            txtCategoriaPG.Clear();
            txtDescripcionPG.Clear();
            dtpFechaRegistroPG.Value = DateTime.Now;
            cbEstadoPG.Checked = true;
            txtBuscarPG.Clear();
        }
        #endregion

        #region Listar y cargar combos
        private void ListarProductos()
        {
            dgvProductos.DataSource = logProducto.Instancia.Listar(txtBuscarProductos.Text.Trim());
        }
        private void ListarMedicamento()
        {
            var lista = logMedicamento.Instancia.Listar();
            dgvM.DataSource = lista;

            dgvM.Columns["IdProducto"].HeaderText = "ID Producto";
            dgvM.Columns["IdMedicamento"].HeaderText = "ID Medicamento";
            dgvM.Columns["ProductoNombre"].HeaderText = "Producto";
            dgvM.Columns["Proveedor"].HeaderText = "Proveedor";
            dgvM.Columns["Stock"].HeaderText = "Stock";
            dgvM.Columns["PrecioUnitario"].HeaderText = "Precio";
            dgvM.Columns["Composicion"].HeaderText = "Composición";
            dgvM.Columns["Presentacion"].HeaderText = "Presentación";
            dgvM.Columns["FechaVencimiento"].HeaderText = "Fecha de Vencimiento";
            dgvM.Columns["Lote"].HeaderText = "Lote";
            dgvM.Columns["RequiereReceta"].HeaderText = "Receta";
            dgvM.Columns["Tipo"].HeaderText = "Tipo";
            dgvM.Columns["FechaRegistro"].HeaderText = "Fecha de Registro";
            dgvM.Columns["Estado"].HeaderText = "Estado";
        }
        private void CargarComboProveedorMedicamento()
        {
            cmbProveedorM.DataSource = logProveedor.Instancia.Listar();
            cmbProveedorM.DisplayMember = "RazonSocial";
            cmbProveedorM.ValueMember = "IdProveedor";
            cmbProveedorM.SelectedIndex = -1;
        }
        private void ListarProductoGeneral()
        {
            var lista = logProductoGeneral.Instancia.Listar()
                        .Where(p => p.Estado)
                        .ToList();

            dgvPG.DataSource = lista;

            dgvPG.Columns["IdProductoGeneral"].HeaderText = "ID Producto General";
            dgvPG.Columns["IdProducto"].HeaderText = "ID Producto";
            dgvPG.Columns["Proveedor"].HeaderText = "Proveedor";
            dgvPG.Columns["NombreProducto"].HeaderText = "Producto";
            dgvPG.Columns["PrecioUnitario"].HeaderText = "Precio";
            dgvPG.Columns["Stock"].HeaderText = "Stock";
            dgvPG.Columns["Categoria"].HeaderText = "Categoría";
            dgvPG.Columns["Descripcion"].HeaderText = "Descripción";
            dgvPG.Columns["FechaRegistro"].HeaderText = "Fecha de Registro";
            dgvPG.Columns["Estado"].HeaderText = "Estado";
            dgvPG.Columns["Tipo"].HeaderText = "Tipo";

            dgvPG.Columns["IdProductoGeneral"].Width = 80;
            dgvPG.Columns["IdProducto"].Width = 70;
            dgvPG.Columns["Proveedor"].Width = 120;
            dgvPG.Columns["NombreProducto"].Width = 150;
            dgvPG.Columns["PrecioUnitario"].Width = 80;
            dgvPG.Columns["Stock"].Width = 60;
            dgvPG.Columns["Categoria"].Width = 100;
            dgvPG.Columns["Descripcion"].Width = 150;
            dgvPG.Columns["FechaRegistro"].Width = 120;
            dgvPG.Columns["Estado"].Width = 60;
            dgvPG.Columns["Tipo"].Width = 80;
        }
        private void CargarComboProveedorPG()
        {
            cmbProveedorPG.DataSource = logProveedor.Instancia.Listar();
            cmbProveedorPG.DisplayMember = "RazonSocial";
            cmbProveedorPG.ValueMember = "IdProveedor";
            cmbProveedorPG.SelectedIndex = -1;
        }
        #endregion

        #region Botones
        private void btnNuevoM_Click(object sender, EventArgs e)
        {
            gbDatosM.Enabled = true;
            btnAgregarM.Enabled = true;
            btnModificarM.Enabled = false;

            LimpiarMedicamento();
            HabilitarMedicamento(true);

            cbEstadoM.Enabled = false;
        }
        private void btnAgregarM_Click(object sender, EventArgs e)
        {
            try
            {
                entMedicamento med = new entMedicamento()
                {
                    IdProveedor = Convert.ToInt32(cmbProveedorM.SelectedValue),
                    ProductoNombre = txtNombreM.Text,
                    PrecioUnitario = Convert.ToDecimal(txtPrecioM.Text),
                    Stock = Convert.ToInt32(txtStockM.Text),
                    RequiereReceta = cbRequiereRecetaM.Checked,
                    Composicion = txtComposicionM.Text,
                    Presentacion = txtPresentacionM.Text,
                    Lote = txtLoteM.Text,
                    FechaVencimiento = dtpFechaVencimientoM.Value
                };

                if (logMedicamento.Instancia.Registrar(med))
                {
                    MessageBox.Show("Medicamento registrado correctamente.");
                    ListarMedicamento();
                    EstadoInicioMedicamento();
                }
                else
                {
                    MessageBox.Show("Error al registrar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnEditarM_Click(object sender, EventArgs e)
        {
            if (dgvM.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un medicamento.");
                return;
            }

            gbDatosM.Enabled = true;
            btnModificarM.Enabled = true;
            btnAgregarM.Enabled = false;

            HabilitarMedicamento(true);

            txtProductoM.Text = dgvM.CurrentRow.Cells["IdMedicamento"].Value.ToString();
            cmbProveedorM.Enabled = true;
            cmbProveedorM.SelectedValue = dgvM.CurrentRow.Cells["IdProveedor"].Value;
            txtNombreM.Text = dgvM.CurrentRow.Cells["ProductoNombre"].Value.ToString();
            txtPrecioM.Text = dgvM.CurrentRow.Cells["PrecioUnitario"].Value.ToString();
            txtStockM.Text = dgvM.CurrentRow.Cells["Stock"].Value.ToString();
            cbRequiereRecetaM.Checked = Convert.ToBoolean(dgvM.CurrentRow.Cells["RequiereReceta"].Value);
            txtComposicionM.Text = dgvM.CurrentRow.Cells["Composicion"].Value.ToString();
            txtPresentacionM.Text = dgvM.CurrentRow.Cells["Presentacion"].Value.ToString();
            txtLoteM.Text = dgvM.CurrentRow.Cells["Lote"].Value.ToString();
            dtpFechaVencimientoM.Value = Convert.ToDateTime(dgvM.CurrentRow.Cells["FechaVencimiento"].Value);
            cbEstadoM.Checked = Convert.ToBoolean(dgvM.CurrentRow.Cells["Estado"].Value);
        }
        private void btnModificarM_Click(object sender, EventArgs e)
        {
            try
            {
                entMedicamento med = new entMedicamento()
                {
                    IdMedicamento = int.Parse(txtProductoM.Text),
                    IdProveedor = Convert.ToInt32(cmbProveedorM.SelectedValue),
                    ProductoNombre = txtNombreM.Text,
                    PrecioUnitario = Convert.ToDecimal(txtPrecioM.Text),
                    Stock = Convert.ToInt32(txtStockM.Text),
                    RequiereReceta = cbRequiereRecetaM.Checked,
                    Composicion = txtComposicionM.Text,
                    Presentacion = txtPresentacionM.Text,
                    Lote = txtLoteM.Text,
                    FechaVencimiento = dtpFechaVencimientoM.Value
                };

                if (logMedicamento.Instancia.Editar(med))
                {
                    MessageBox.Show("Medicamento actualizado correctamente.");
                    ListarMedicamento();
                    EstadoInicioMedicamento();
                }
                else
                {
                    MessageBox.Show("Error al actualizar.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnDeshabilitarM_Click(object sender, EventArgs e)
        {
            if (dgvM.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvM.CurrentRow.Cells["IdMedicamento"].Value);
                if (logMedicamento.Instancia.Eliminar(id))
                {
                    MessageBox.Show("Medicamento deshabilitado.");
                    ListarMedicamento();
                }
                else
                {
                    MessageBox.Show("Error al deshabilitar.");
                }
            }
            else
            {
                MessageBox.Show("Seleccione un medicamento.");
            }
        }
        private void btnCancelarM_Click_1(object sender, EventArgs e)
        {
            EstadoInicioMedicamento();
        }

        private void btnSalirM_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNuevoPG_Click(object sender, EventArgs e)
        {
            gbDatosPG.Enabled = true;
            btnAgregarPG.Enabled = true;
            btnModificarPG.Enabled = false;

            LimpiarProductoGeneral();
            HabilitarProductoGeneral(true);

            cbEstadoPG.Enabled = false;
        }
        private void btnAgregarPG_Click(object sender, EventArgs e)
        {
            try
            {
                entProductoGeneral pg = new entProductoGeneral()
                {
                    IdProveedor = Convert.ToInt32(cmbProveedorPG.SelectedValue),
                    NombreProducto = txtNombrePG.Text,
                    PrecioUnitario = Convert.ToDecimal(txtPrecioPG.Text),
                    Stock = Convert.ToInt32(txtStockPG.Text),
                    Categoria = txtCategoriaPG.Text,
                    Descripcion = txtDescripcionPG.Text,
                    Tipo = "ProductoGeneral",
                    FechaRegistro = dtpFechaRegistroPG.Value
                };

                if (logProductoGeneral.Instancia.Registrar(pg))
                {
                    MessageBox.Show("Producto general registrado correctamente.");
                    ListarProductoGeneral();
                    EstadoInicioProductoGeneral();
                }
                else
                {
                    MessageBox.Show("Error al registrar producto general.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnEditarPG_Click(object sender, EventArgs e)
        {
            if (dgvPG.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto general.");
                return;
            }

            gbDatosPG.Enabled = true;
            btnModificarPG.Enabled = true;
            btnAgregarPG.Enabled = false;

            HabilitarProductoGeneral(true);

            txtProductoPG.Text = dgvPG.CurrentRow.Cells["IdProductoGeneral"].Value.ToString();
            cmbProveedorPG.SelectedValue = dgvPG.CurrentRow.Cells["IdProveedor"].Value;
            txtNombrePG.Text = dgvPG.CurrentRow.Cells["NombreProducto"].Value.ToString();
            txtPrecioPG.Text = dgvPG.CurrentRow.Cells["PrecioUnitario"].Value.ToString();
            txtStockPG.Text = dgvPG.CurrentRow.Cells["Stock"].Value.ToString();
            txtCategoriaPG.Text = dgvPG.CurrentRow.Cells["Categoria"].Value.ToString();
            txtDescripcionPG.Text = dgvPG.CurrentRow.Cells["Descripcion"].Value.ToString();
            cbEstadoPG.Checked = Convert.ToBoolean(dgvPG.CurrentRow.Cells["Estado"].Value);
        }
        private void btnModificarPG_Click(object sender, EventArgs e)
        {
            try
            {
                entProductoGeneral pg = new entProductoGeneral()
                {
                    IdProductoGeneral = int.Parse(txtProductoPG.Text),
                    IdProveedor = Convert.ToInt32(cmbProveedorPG.SelectedValue),
                    NombreProducto = txtNombrePG.Text,
                    PrecioUnitario = Convert.ToDecimal(txtPrecioPG.Text),
                    Stock = Convert.ToInt32(txtStockPG.Text),
                    Categoria = txtCategoriaPG.Text,
                    Descripcion = txtDescripcionPG.Text
                };
                try
                {
                    logProductoGeneral.Instancia.Editar(pg);
                    MessageBox.Show("Producto general actualizado correctamente.");
                    ListarProductoGeneral();
                    EstadoInicioProductoGeneral();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar producto general: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnDeshabilitarPG_Click(object sender, EventArgs e)
        {
            if (dgvPG.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto general.");
                return;
            }

            int id = Convert.ToInt32(dgvPG.CurrentRow.Cells["IdProductoGeneral"].Value);
            if (logProductoGeneral.Instancia.Eliminar(id))
            {
                MessageBox.Show("Producto general deshabilitado.");
                ListarProductoGeneral();
            }
            else
            {
                MessageBox.Show("Error al deshabilitar producto general.");
            }
        }
        private void btnCancelarPG_Click(object sender, EventArgs e)
        {
            EstadoInicioProductoGeneral();
        }

        private void btnSalirPG_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region Buscar
        private void txtBuscarPG_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscarPG.Text.ToLower();
            var lista = logProductoGeneral.Instancia.Listar()
                        .Where(p => p.NombreProducto.ToLower().Contains(filtro) ||
                                    p.Categoria.ToLower().Contains(filtro) ||
                                    p.Descripcion.ToLower().Contains(filtro))
                        .ToList();

            dgvPG.DataSource = lista;
        }
        private void txtBuscarM_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscarM.Text.ToLower();
            var lista = logMedicamento.Instancia.Listar()
                .Where(x => x.Composicion.ToLower().Contains(filtro) ||
                            x.Presentacion.ToLower().Contains(filtro) ||
                            x.Lote.ToLower().Contains(filtro) ||
                            x.ProductoNombre.ToLower().Contains(filtro))
                .ToList();
            dgvM.DataSource = lista;
        }
        private void txtBuscarProductos_TextChanged(object sender, EventArgs e)
        {
            ListarProductos();
        }
        #endregion
    }
}
