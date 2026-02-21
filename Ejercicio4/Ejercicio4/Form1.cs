using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio4
{
    public partial class Form1 : Form
    {
        // Definí el máximo de contactos que se pueden guardar
        const int MAX = 5;

        // Estos arreglos son para guardar los datos personales de cada contacto
        string[] nombres = new string[MAX];
        string[] apellidos = new string[MAX];
        string[] direcciones = new string[MAX];
        string[] correos = new string[MAX];

        // Aquí guardo hasta 5 teléfonos y 5 palabras clave por cada contacto
        string[,] telefonos = new string[MAX, 5];
        string[,] palabrasClave = new string[MAX, 5];

        // i me sirve como contador de contactos
        int i = 0;

        // Esta variable la uso para saber qué contacto estoy seleccionando
        int posicionActual = -1;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregarTelefono_Click(object sender, EventArgs e)
        {
            // Verifico que el campo no esté vacío
            if (txtTelefono.Text != "")
            {
                // Solo permito máximo 5 teléfonos por contacto
                if (lstTelefonos.Items.Count < 5)
                {
                    lstTelefonos.Items.Add(txtTelefono.Text);
                    txtTelefono.Clear();
                }
                else
                {
                    MessageBox.Show("Maximo 5 telefonos por contacto");
                }
            }
        }

        private void btnEliminarTelefono_Click(object sender, EventArgs e)
        {
            // Elimino el teléfono que esté seleccionado
            if (lstTelefonos.SelectedIndex != -1)
            {
                lstTelefonos.Items.RemoveAt(lstTelefonos.SelectedIndex);
            }
        }

        private void btnAgregarPalabra_Click(object sender, EventArgs e)
        {
            // Verifico que sí haya una palabra escrita
            if (txtPalabra.Text != "")
            {
                // Solo dejo agregar 5 palabras clave
                if (lstPalabras.Items.Count < 5)
                {
                    lstPalabras.Items.Add(txtPalabra.Text);
                    txtPalabra.Clear();
                }
                else
                {
                    MessageBox.Show("Maximo 5 palabras clave");
                }
            }
        }

        private void btnEliminarPalabra_Click(object sender, EventArgs e)
        {
            // Elimino la palabra clave seleccionada
            if (lstPalabras.SelectedIndex != -1)
            {
                lstPalabras.Items.RemoveAt(lstPalabras.SelectedIndex);
            }
        }

        private void btnAgregarContacto_Click(object sender, EventArgs e)
        {
            // Verifico que no se pase del límite de contactos
            if (i >= MAX)
            {
                MessageBox.Show("Limite maximo alcanzado");
                return;
            }

            // Quito espacios extras del nombre y apellido
            string nuevoNombre = txtNombre.Text.Trim();
            string nuevoApellido = txtApellido.Text.Trim();

            // Aquí valido que no exista otro contacto con el mismo nombre y apellido
            for (int c = 0;c < i; c++)
            {
                if (nombres[c].ToLower() == nuevoNombre.ToLower() && apellidos[c].ToLower() == nuevoApellido.ToLower())
                {
                    MessageBox.Show("Ese contacto ya existe.");
                    return;
                }
            }

            // Guardo los datos del nuevo contacto
            nombres[i] = nuevoNombre;
            apellidos[i] = nuevoApellido;
            direcciones[i] = txtDireccion.Text;
            correos[i] = txtCorreo.Text;

            // Limpio primero los teléfonos y palabras que hubiera en esa posición
            for (int c = 0; c < 5; c++)
            {
                telefonos[i, c] = null;
                palabrasClave[i, c] = null;
            }

            // Guardo los teléfonos del ListBox
            for (int c = 0; c < lstTelefonos.Items.Count; c++)
            {
                telefonos[i, c] = lstTelefonos.Items[c].ToString();
            }

            // Guardo las palabras clave del ListBox
            for (int c = 0; c < lstPalabras.Items.Count; c++)
            {
                palabrasClave[i,c] = lstPalabras.Items[c].ToString();
            }

            // Muestro el contacto en la lista
            lstContactos.Items.Add(nombres[i] + " " + apellidos[i]);

            // Aumento el contador
            i++;

            // Limpio los campos
            LimpiarCampos();
        }

        private void btnModificarContacto_Click(object sender, EventArgs e)
        {
            // Si no hay contacto seleccionado no hace nada
            if (posicionActual == -1) return;

            string nuevoNombre = txtNombre.Text.Trim();
            string nuevoApellido = txtApellido.Text.Trim();

            // Valido que no exista otro contacto con ese nombre
            for (int c = 0; c < i; c++)
            {
                if(c != posicionActual)
                {
                    if (nombres[c].ToLower() == nuevoNombre.ToLower() && apellidos[c].ToLower() == nuevoApellido.ToLower())
                    {
                        MessageBox.Show("Ya existe otro contacto con ese nombre.");
                        return;
                    }
                }
            }

            // Modifico los datos
            nombres[posicionActual] = nuevoNombre;
            apellidos[posicionActual] = nuevoApellido;
            direcciones[posicionActual] = txtDireccion.Text;
            correos[posicionActual] = txtCorreo.Text;

            // Limpio teléfonos y palabras anteriores
            for (int c = 0; c < 5; c++)
            {
                telefonos[posicionActual, c] = null;
                palabrasClave[posicionActual, c] = null;
            }

            // Guardo los nuevos teléfonos
            for (int c = 0; c < lstTelefonos.Items.Count; c++)
            {
                telefonos[posicionActual,c] = lstTelefonos.Items[c].ToString();
            }

            // Guardo las nuevas palabras clave
            for (int c = 0; c < lstPalabras.Items.Count; c++)
            {
                palabrasClave[posicionActual,c] = lstPalabras.Items[c].ToString();
            }

            // Actualizo el nombre en la lista
            lstContactos.Items[posicionActual] = nuevoNombre + " " + nuevoApellido;

            MessageBox.Show("Contacto Modificado.");
        }

        private void btnEliminarLista_Click(object sender, EventArgs e)
        {
            // Verifico que haya algo seleccionado
            if (lstContactos.SelectedIndex != -1)
            {
                int pos = lstContactos.SelectedIndex;

                // Corro todos los datos una posición hacia arriba
                for (int c = pos; c < i -1; c++)
                {
                    nombres[c] = nombres[c + 1];
                    apellidos[c] = apellidos[c + 1];
                    direcciones[c] = direcciones[c + 1];
                    correos[c] = correos[c + 1];

                    for (int s = 0; s < 5; s++)
                    {
                        telefonos[c,s] = telefonos[c + 1,s];
                        palabrasClave[c,s] = palabrasClave[c + 1,s];
                    }
                }

                i--;
                btnVerTodos_Click(null, null);
                LimpiarCampos();
            }
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            // Limpio la lista
            lstContactos.Items.Clear();

            // Muestro todos los contactos guardados
            for (int c = 0; c < i; c++)
            {
                lstContactos.Items.Add(nombres[c] + " " + apellidos[c]);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Verifico que se haya seleccionado algo para buscar
            if (lstPalabras.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una palabra clave para buscar");
                return;
            }

            string buscar = lstPalabras.SelectedItem.ToString().Trim().ToLower();

            lstContactos.Items.Clear();

            bool encontrado = false;

            // Busco por nombre, apellido o palabra clave
            for (int c = 0; c < i; c++)
            {
                if (nombres[c].ToLower() == buscar || apellidos[c].ToLower() == buscar)
                {
                    lstContactos.Items.Add(nombres[c] + " " + apellidos[c]);
                    encontrado = true;
                    continue;
                }

                for (int s = 0; s < 5; s++)
                {
                    if (palabrasClave[c, s] != null)
                    {

                        if (palabrasClave[c, s].ToLower() == buscar)
                        {
                            lstContactos.Items.Add(nombres[c] + " " + apellidos[c]);
                            encontrado = true;
                            break;
                        }
                    }
                }
            }
            if (!encontrado)
            {
                MessageBox.Show("No se encontraron contactos con esa palabra.");
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            // Limpio todos los TextBox
            txtNombre.Clear();
            txtApellido.Clear();
            txtDireccion.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtPalabra.Clear();

            // Limpio las listas
            lstTelefonos.Items.Clear();  
            lstPalabras.Items.Clear();    


            posicionActual = -1;
        }

        private void lstContactos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Cuando selecciono un contacto cargo sus datos
            if (lstContactos.SelectedIndex != -1)
            {
                string nombreCompleto = lstContactos.SelectedItem.ToString();

                // Busco la posición del contacto
                for (int c= 0; c < i; c++)
                {
                    if (nombres[c] + " " + apellidos[c] == nombreCompleto)
                    {
                        posicionActual = c;
                        break;
                    }
                }


                lstTelefonos.Items.Clear();
                lstPalabras.Items.Clear();

                txtNombre.Text = nombres[posicionActual];
                txtApellido.Text = apellidos[posicionActual];
                txtDireccion.Text = direcciones[posicionActual];
                txtCorreo.Text = correos[posicionActual];

                // Cargo teléfonos y palabras guardadas
                for (int c = 0; c < 5; c++)
                {
                    if (telefonos[posicionActual,c] != null)
                    {
                        if (!lstTelefonos.Items.Contains(telefonos[posicionActual, c]))
                        {
                            lstTelefonos.Items.Add(telefonos[posicionActual, c]);
                        }
                    }

                    if (palabrasClave[posicionActual,c] != null)
                    {
                        if (!lstPalabras.Items.Contains(palabrasClave[posicionActual, c]))
                        {
                            lstPalabras.Items.Add(palabrasClave[posicionActual, c]);
                        }
                    }
                 
                }
            }
        }
    }
}
