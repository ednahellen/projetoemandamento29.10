using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Runtime.ConstrainedExecution;
using Org.BouncyCastle.Asn1.Cms;
using MosaicoSolutions.ViaCep;
using System.Xml.Linq;
using Image = System.Drawing.Image;
using System.IO;
using MosaicoSolutions.ViaCep.Modelos;
using static QRCoder.PayloadGenerator;

namespace GPSFA_WinForms
{
    public partial class frmLogin : Form
    {
        const int MF_BYCOMMAND = 0X400;
        [DllImport("user32")]
        static extern int RemoveMenu(IntPtr hMenu, int nPosition, int wFlags);
        [DllImport("user32")]
        static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("user32")]
        static extern int GetMenuItemCount(IntPtr hWnd);

        public frmLogin()
        {
            InitializeComponent();
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            int MenuCount = GetMenuItemCount(hMenu) - 1;
            RemoveMenu(hMenu, MenuCount, MF_BYCOMMAND);
        }
        bool resp = false;
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario, senha;
            usuario = txtUsuario.Text;
            senha = txtSenha.Text;

            if (acessaUsuario(usuario, senha))
            {
                frmGestaoDeVoluntarios abrir = new frmGestaoDeVoluntarios();
                abrir.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos",
                    "Mensagem do sistema",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error,
                     MessageBoxDefaultButton.Button1);
                LimparCampos();
            }
        }
        public bool acessaUsuario(string usuario, string senha)
        {
            MySqlCommand comm = new MySqlCommand();
            comm.CommandText = "select usuario,senha from tbUsuarios where usuario=@usuario and senha=@senha;";
            comm.CommandType = CommandType.Text;

            comm.Parameters.Clear();

            comm.Parameters.Add("@usuario", MySqlDbType.VarChar, 100).Value = usuario;
            comm.Parameters.Add("@senha", MySqlDbType.VarChar, 100).Value = senha;

            comm.Connection = DataBaseConnection.OpenConnection();

            MySqlDataReader DR;

            try
            {
                DR = comm.ExecuteReader();

                resp = DR.HasRows;

                DataBaseConnection.CloseConnection();
            }
            catch (Exception)
            {
                MessageBox.Show("Banco de dados não conectado",
                    "Mensagem do sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1);
            }
            return resp;
        }
        public void LimparCampos()
        {
            txtUsuario.Clear();
            txtSenha.Clear();
            txtUsuario.Focus();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void pnlCabecalho_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
