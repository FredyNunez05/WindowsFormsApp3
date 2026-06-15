using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clases;

namespace SistemaParqueo
{
    public partial class FrmsPrincipal : Form
    {
        public ListaDoble estacionamiento;
        public Cola filaEspera;
        public ArbolABB buscador;

        public FrmsPrincipal()
        {
            InitializeComponent();

            estacionamiento = new ListaDoble(10);
            filaEspera = new Cola();
            buscador = new ArbolABB();
        }

        private void FrmsPrincipal_Load(object sender, EventArgs e)
        {
            OcultarPaneles();
        }

        private void OcultarPaneles()
        {
            panelIngreso.Visible = false;
            panelSalida.Visible = false;
            panelBuscar.Visible = false;
            panelEstado.Visible = false;
        }
        private void ActualizarCola()
        {
            lstCola.Items.Clear();

            Nodo temp = filaEspera.frente;

            while (temp != null)
            {
                lstCola.Items.Add(temp.dato.placa);

                temp = temp.sig;
            }
        }
        private void ActualizarEstado()
        {

            lstEstado.Items.Clear();

            NodoDoble temp = estacionamiento.primero;

            while (temp != null)
            {
                if (temp.dato == null)
                {
                    lstEstado.Items.Add(
                        " > Espacio " + temp.nroEspacio + " : LIBRE");
                }
                else
                {
                    lstEstado.Items.Add(
                        "Espacio " + temp.nroEspacio +
                        " : OCUPADO - " +
                        temp.dato.placa);
                }

                temp = temp.sig;
            }
        }

        private void btnEstado_Click(object sender, EventArgs e)
        {
            OcultarPaneles();

            panelEstado.Visible = true;
            panelEstado.BringToFront();

            ActualizarEstado();
        }

        private void panelEstado_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstEstado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnIngreso_Click(object sender, EventArgs e)
        {
            OcultarPaneles();

            panelIngreso.Visible = true;
            panelIngreso.BringToFront();
        }

        private void btnRegistrarIngreso_Click(object sender, EventArgs e)
        {
            if (txtPlaca.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese una placa.");
                txtPlaca.Focus();
                return;
            }

            NodoDoble espacioLibre = estacionamiento.BuscarEspacioLibre();

            if (espacioLibre != null)
            {
                Vehiculo nuevo = new Vehiculo(txtPlaca.Text.Trim());

                espacioLibre.dato = nuevo;
                buscador.Insertar(nuevo.placa,espacioLibre.nroEspacio);
                ActualizarEstado();
                ActualizarCola();

                MessageBox.Show(
                    "Vehículo registrado en el espacio " +
                    espacioLibre.nroEspacio);

                ActualizarEstado();
            }
            else
            {
                Vehiculo nuevo = new Vehiculo(txtPlaca.Text.Trim());

                filaEspera.Encolar(nuevo);

                MessageBox.Show(
                    "Estacionamiento lleno.\n" +
                    "Vehículo agregado a la cola de espera.");

                ActualizarCola();

                txtPlaca.Clear();
                txtPlaca.Focus();

                return;
            }

            txtPlaca.Clear();
            txtPlaca.Focus();
        }

        private void btnRegistrarSalida_Click(object sender, EventArgs e)
        {
            int nroEspacio;

            if (!int.TryParse(txtEspacioSalida.Text, out nroEspacio))
            {
                MessageBox.Show("Ingrese un número de espacio válido.");
                txtEspacioSalida.Focus();
                return;
            }

            Vehiculo retirado = estacionamiento.LiberarEspacio(nroEspacio);

            if (retirado == null)
            {
                MessageBox.Show("El espacio está libre o no existe.");
                return;
            }
            buscador.Eliminar(retirado.placa);
            MessageBox.Show(
                "Vehículo retirado: " +
                retirado.placa);

            if (!filaEspera.EstaVacia())
            {
                Vehiculo siguiente = filaEspera.Desencolar();

                NodoDoble espacioLibre = estacionamiento.BuscarEspacioLibre();

                if (espacioLibre != null)
                {
                    espacioLibre.dato = siguiente;
                    buscador.Insertar(siguiente.placa,espacioLibre.nroEspacio);

                    MessageBox.Show(
                        "Ingresó desde cola: " +
                        siguiente.placa +
                        "\nEspacio asignado: " +
                        espacioLibre.nroEspacio);
                }
            }

            ActualizarEstado();
            ActualizarCola();

            txtEspacioSalida.Clear();
            txtEspacioSalida.Focus();
        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            OcultarPaneles();

            panelSalida.Visible = true;
            panelSalida.BringToFront();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            OcultarPaneles();

            panelBuscar.Visible = true;
            panelBuscar.BringToFront();
        }

        private void btnBuscarVehiculo_Click(object sender, EventArgs e)
        {
            if (txtBuscarPlaca.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese una placa.");
                return;
            }

            int espacio =
                buscador.BuscarEspacio(
                    txtBuscarPlaca.Text.Trim());

            if (espacio == -1)
            {
                lblResultadoBusqueda.Text =
                    "Vehículo no encontrado";
            }
            else
            {
                lblResultadoBusqueda.Text =
                    "Vehículo ubicado en el espacio " +
                    espacio;
            }
        }
    }
}
