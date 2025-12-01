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
    public partial class Ventas : Form
    {
        DataTable dtCarrito;
        DataTable dtHistorial;
        public Ventas()
        {
            InitializeComponent();
            CrearCarrito();
            CargarClientes();
            CargarMetodosPago();
            CargarProductos();
            CargarHistorialVentas();

            txtIGV.Text = "18%";
        }

        // ================================
        // CREAR CARRITO
        // ================================
        private void CrearCarrito()
        {
            dtCarrito = new DataTable();
            dtCarrito.Columns.Add("idProducto", typeof(int));
            dtCarrito.Columns.Add("nombre", typeof(string));
            dtCarrito.Columns.Add("precioUnitario", typeof(decimal));
            dtCarrito.Columns.Add("cantidad", typeof(int));
            dtCarrito.Columns.Add("subtotal", typeof(decimal));

            dgvVentas.DataSource = dtCarrito;
        }

        // ================================
        // CARGAR CLIENTES
        // ================================
        private void CargarClientes()
        {
            cmbCliente.DataSource = logCliente.Instancia.Listar();
            cmbCliente.DisplayMember = "nombre";
            cmbCliente.ValueMember = "idCliente";
        }

        // ================================
        // CARGAR MÉTODOS DE PAGO
        // ================================
        private void CargarMetodosPago()
        {
            cmbMetodoPago.Items.Clear();
            cmbMetodoPago.Items.Add("Efectivo");
            cmbMetodoPago.Items.Add("Tarjeta");
            cmbMetodoPago.Items.Add("Yape");
            cmbMetodoPago.Items.Add("Plin");
            cmbMetodoPago.SelectedIndex = 0;
        }

        // ================================
        // CARGAR PRODUCTOS
        // ================================
        private void CargarProductos()
        {
            dgvProductos.DataSource = logProducto.Instancia.Listar(txtBuscarProductos.Text.Trim());
        }

        private void txtBuscarProductos_TextChanged(object sender, EventArgs e)
        {
            CargarProductos();
        }

        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (dtCarrito.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en el carrito.");
                return;
            }

            int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            decimal total = Convert.ToDecimal(txtTotal.Text);
            string metodo = cmbMetodoPago.Text;

            int idVenta = logVenta.Instancia.RegistrarVenta(idCliente, total, metodo);

            foreach (DataRow row in dtCarrito.Rows)
            {
                logVenta.Instancia.RegistrarDetalle(
                    idVenta,
                    Convert.ToInt32(row["idProducto"]),
                    Convert.ToInt32(row["cantidad"]),
                    Convert.ToDecimal(row["precioUnitario"]),
                    Convert.ToDecimal(row["subtotal"])
                );
            }

            MessageBox.Show("Venta registrada correctamente.");

            dtCarrito.Rows.Clear();
            CalcularTotales();
            CargarHistorialVentas();

            tabControl1.SelectedTab = tabPageHistorial;
        }

        private void CargarHistorialVentas()
        {
            dtHistorial = logVenta.Instancia.ListarVentas();
            dgvVentas.DataSource = dtHistorial;
        }

        private void btnSiguienteDetalle_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (cmbMetodoPago.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un método de pago.");
                return;
            }

            tabControl1.SelectedTab = tabPageProductos;
        }

        private void btnSiguienteProducto_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.");
                return;
            }

            DataGridViewRow fila = dgvProductos.SelectedRows[0];

            int idProducto = Convert.ToInt32(fila.Cells["idProducto"].Value);
            string nombre = fila.Cells["nombre"].Value.ToString();
            decimal precio = Convert.ToDecimal(fila.Cells["precioUnitario"].Value);
            int stock = Convert.ToInt32(fila.Cells["stock"].Value);

            if (cantidad > stock)
            {
                MessageBox.Show("La cantidad supera el stock disponible.");
                return;
            }

            decimal subtotal = cantidad * precio;

            dtCarrito.Rows.Add(idProducto, nombre, precio, cantidad, subtotal);
            CalcularTotales();

            tabControl1.SelectedTab = tabPageFactura;
        }
        private void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataRow row in dtCarrito.Rows)
                subtotal += Convert.ToDecimal(row["subtotal"]);

            decimal igv = subtotal * 0.18m;
            decimal total = subtotal + igv;

            txtSubtotal.Text = subtotal.ToString("0.00");
            txtIGV.Text = igv.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }

        private void btnNuevaVenta_Click(object sender, EventArgs e)
        {
            dtCarrito.Rows.Clear();
            CalcularTotales();
            tabControl1.SelectedTab = tabPageDetalle;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            dtCarrito.Rows.Clear();
            CalcularTotales();
            tabControl1.SelectedTab = tabPageDetalle;
        }

        private void txtBuscarVentas_TextChanged(object sender, EventArgs e)
        {
            FiltrarVentas();
        }
        private void FiltrarVentas()
        {
            if (dtHistorial == null) return;

            string filtro = txtBuscarVentas.Text.Trim().Replace("'", "");

            DataView dv = dtHistorial.DefaultView;

            dv.RowFilter =
                $"Convert(idVenta, 'System.String') LIKE '%{filtro}%' OR " +
                $"Cliente LIKE '%{filtro}%' OR " +
                $"MetodoPago LIKE '%{filtro}%' OR " +
                $"Convert(Fecha, 'System.String') LIKE '%{filtro}%'";

            dgvVentas.DataSource = dv;
        }

    }
}
