using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsColegio
{
    public partial class FormColegio : Form
    {
        List<int> listaalunos = new List<int>();

        public FormColegio()
        {
            InitializeComponent();
        }
        int[] salas;
        int[] alunos;
        int[] excesso;
        string texto;
        
        //listaalunos.AddRange(alunos);

        private void lblQtd_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnList_Click(object sender, EventArgs e)
        {
            // if(int.TryParse(tbxQtd.Text, out int alunos[i]))
            texto = tbxQtd.Text;
            List<int> listaalunos = texto.Split(',');
            alunos = listaalunos.ToArray();
            for (int i = 0; i < listaalunos.Length; i++)
            {
                if (alunos[i] > 20)
                {
                    excesso[i] = alunos.ToArray()[i];
                    lbxSalas.Items.Add(i);
                }
            }

        }

        private void tbxQtd_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Enter)
            {
                btnList.PerformClick();
            }
        }
    }
}
