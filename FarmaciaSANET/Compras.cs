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
    public partial class Compras : Form
    {
        DataTable detalleTemp = new DataTable();
        public Compras()
        {
            InitializeComponent();
            CrearTablaTemporal();
            CargarCombos();
            EstadoInicio();
            ListarPedidos();
        }

        private void CrearTablaTemporal()
        {
            detalleTemp.Columns.Add("IdProducto", typeof(int));
            detalleTemp.Columns.Add("Producto", typeof(string));
            detalleTemp.Columns.Add("Cantidad", typeof(int));

            dgvDetallePedido.DataSource = detalleTemp;
        }

        private void CargarCombos()
        {
            // Proveedor
            cmbProveedor.DataSource = logProveedor.Instancia.Listar();
            cmbProveedor.DisplayMember = "RazonSocial";
            cmbProveedor.ValueMember = "IdProveedor";

            // Producto
            DataTable prod = logProducto.Instancia.Listar("");

            // Detectar si existe 'NombreProducto' o 'Nombre'
            string display = prod.Columns.Contains("NombreProducto")
                             ? "NombreProducto"
                             : prod.Columns.Contains("Nombre")
                               ? "Nombre"
                               : prod.Columns[1].ColumnName;   // fallback automático

            cmbProducto.DataSource = prod;
            cmbProducto.DisplayMember = display;
            cmbProducto.ValueMember = "IdProducto";
        }

        private void EstadoInicio()
        {
            gbDatosPedido.Enabled = false;

            btnAgregarPedido.Enabled = false;
            btnCancelar.Enabled = false;

            btnAgregarProducto.Enabled = false;
            btnMas.Enabled = false;
            btnMenos.Enabled = false;

            detalleTemp.Rows.Clear();
            dtpFechaPedido.Value = DateTime.Now;
            cbEstadoPedido.Checked = true;
        }

        private void EstadoEdicion()
        {
            gbDatosPedido.Enabled = true;

            btnNuevo.Enabled = false;
            btnAgregarPedido.Enabled = true;
            btnCancelar.Enabled = true;

            btnAgregarProducto.Enabled = true;
            btnMas.Enabled = true;
            btnMenos.Enabled = true;

            numericUpDown1.Enabled = true;
        }
        private void ListarPedidos()
        {
            var pedidos = logPedido.Instancia.Listar();
            var proveedores = logProveedor.Instancia.Listar();

            var lista = (from p in pedidos
                         join prov in proveedores
                         on p.IdProveedor equals prov.IdProveedor
                         select new
                         {
                             p.IdPedido,
                             p.Fecha,
                             Proveedor = prov.RazonSocial,
                             p.Estado
                         }).ToList();

            dgvPedidos.DataSource = lista;
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            EstadoInicio();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            int idProd = Convert.ToInt32(cmbProducto.SelectedValue);
            string nombre = cmbProducto.Text;
            int cantidad = (int)numericUpDown1.Value;

            // Validar si ya existe
            DataRow filaExistente = detalleTemp.AsEnumerable()
                .FirstOrDefault(row => row.Field<int>("IdProducto") == idProd);

            if (filaExistente != null)
            {
                filaExistente["Cantidad"] = Convert.ToInt32(filaExistente["Cantidad"]) + cantidad;
            }
            else
            {
                detalleTemp.Rows.Add(idProd, nombre, cantidad);
            }
        }

        private void btnMas_Click(object sender, EventArgs e)
        {
            if (dgvDetallePedido.CurrentRow == null) return;

            dgvDetallePedido.CurrentRow.Cells["Cantidad"].Value =
                Convert.ToInt32(dgvDetallePedido.CurrentRow.Cells["Cantidad"].Value) + 1;
        }

        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (dgvDetallePedido.CurrentRow == null) return;

            int cantidad = Convert.ToInt32(dgvDetallePedido.CurrentRow.Cells["Cantidad"].Value);

            if (cantidad > 1)
                dgvDetallePedido.CurrentRow.Cells["Cantidad"].Value = cantidad - 1;
            else
                detalleTemp.Rows.RemoveAt(dgvDetallePedido.CurrentRow.Index);
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscarDetallePedido.Text.ToLower();

            var filtrado = detalleTemp.AsEnumerable()
                .Where(r => r.Field<string>("Producto").ToLower().Contains(filtro));

            if (filtrado.Any())
                dgvDetallePedido.DataSource = filtrado.CopyToDataTable();
            else
                dgvDetallePedido.DataSource = detalleTemp;
        }

        private void btnAgregarPedido_Click(object sender, EventArgs e)
        {
            if (detalleTemp.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto.");
                return;
            }

            entPedido pedido = new entPedido()
            {
                Fecha = dtpFechaPedido.Value,
                IdProveedor = Convert.ToInt32(cmbProveedor.SelectedValue),
                Estado = cbEstadoPedido.Checked ? "Activo" : "Inactivo"
            };

            int idGenerado = logPedido.Instancia.Registrar(pedido);

            if (idGenerado <= 0)
            {
                MessageBox.Show("Error al registrar el pedido.");
                return;
            }

            // Guardar detalles
            foreach (DataRow fila in detalleTemp.Rows)
            {
                entDetallePedido d = new entDetallePedido()
                {
                    IdPedido = idGenerado,
                    IdProducto = Convert.ToInt32(fila["IdProducto"]),
                    Cantidad = fila["Cantidad"].ToString()
                };

                logDetallePedido.Instancia.Registrar(d);
            }

            MessageBox.Show("Pedido registrado correctamente.");
            EstadoInicio();
            ListarPedidos();
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            {
                if (dgvPedidos.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Seleccione un pedido.");
                    return;
                }

                int id = Convert.ToInt32(dgvPedidos.CurrentRow.Cells["IdPedido"].Value);

                if (logPedido.Instancia.Deshabilitar(id))
                {
                    MessageBox.Show("Pedido deshabilitado.");
                    ListarPedidos();
                }
                else
                {
                    MessageBox.Show("Error al deshabilitar.");
                }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            EstadoEdicion();
            detalleTemp.Rows.Clear();
            numericUpDown1.Value = 1;
            dgvDetallePedido.DataSource = detalleTemp;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            string busqueda = txtBuscarPedido.Text.ToLower();

            var lista = logPedido.Instancia.Listar()
                .Where(p => p.IdPedido.ToString().Contains(busqueda) ||
                            p.Estado.ToLower().Contains(busqueda))
                .ToList();

            dgvPedidos.DataSource = lista;
        }
    }
}
