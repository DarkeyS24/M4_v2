using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using M4_v2.Context;

namespace M4_v2
{
    public partial class Login : Form
    {
        private readonly Sessao4 context;

        public Login()
        {
            InitializeComponent();
            context = Sessao4.GetInstance();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Email invalido");
                return;
            }else if (string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Senha invalida");
                return;
            }
            else
            {
                try
                {
                    var user = context.Usuario.FirstOrDefault(u => u.Email == textBox1.Text && u.Senha == double.Parse(textBox2.Text));
                    if (user != null)
                    {
                        if (user.TipoUsuario == "Administrador")
                        {
                            Form1 form = new Form1();
                            form.SetPrevForm(this);
                            form.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Usuario não tem permisão de acesso");
                        }
                    }
                }
                catch(Exception ex) 
                {
                    MessageBox.Show("Senha invalida");
                }
            }
        }
    }
}
