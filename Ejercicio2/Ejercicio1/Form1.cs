using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1
{
    public partial class Form1 : Form
    {
        // Aquí creé un arreglo para guardar cada letra que el usuario ingrese
        string[] letras = new string[32];

        // En este arreglo voy a guardar el valor ASCII ya encriptado
        int[] asciiEncriptado = new int[32];
        
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEncriptar_Click(object sender, EventArgs e)
        {
            // Primero limpio la lista para que no se junten resultados anteriores
            lstResultado.Items.Clear();

            // Aquí guardo lo que el usuario escribió en el TextBox
            string name = txtCadena.Text;
            // Variable donde voy a ir guardando el resultado final
            string resultado = " ";

            // Recorro toda la cadena que el usuario ingresó
            for (int i = 0; i < name.Length; i++)
            {
                // Guardo cada letra por separado dentro del arreglo
                letras[i] = name[i].ToString();
                // Convierto cada letra a su valor ASCII y le sumo 3 para encriptarlo
                asciiEncriptado[i] = (int)name[i]+3;

                // Voy agregando cada valor ASCII encriptado al resultado
                resultado = resultado + asciiEncriptado[i] + " ";
            }

            // Finalmente muestro el resultado en el ListBox
            lstResultado.Items.Add(resultado);
        }
    }
}
