using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace GPSFA_WinForms
{
    partial class frmLogin
    {
        private IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.pcbLogo = new System.Windows.Forms.PictureBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblSenha = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtSenha = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.pnlPlanoDeFundo = new System.Windows.Forms.Panel();
            this.pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogo)).BeginInit();
            this.pnlPlanoDeFundo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCabecalho
            // 
            this.pnlCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(112)))), ((int)(((byte)(99)))));
            this.pnlCabecalho.Controls.Add(this.pcbLogo);
            this.pnlCabecalho.Location = new System.Drawing.Point(-1, -38);
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Size = new System.Drawing.Size(1791, 210);
            this.pnlCabecalho.TabIndex = 0;
            this.pnlCabecalho.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCabecalho_Paint);
            // 
            // pcbLogo
            // 
            this.pcbLogo.Image = ((System.Drawing.Image)(resources.GetObject("pcbLogo.Image")));
            this.pcbLogo.Location = new System.Drawing.Point(352, 47);
            this.pcbLogo.Name = "pcbLogo";
            this.pcbLogo.Size = new System.Drawing.Size(439, 163);
            this.pcbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbLogo.TabIndex = 1;
            this.pcbLogo.TabStop = false;
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F);
            this.lblUsuario.Location = new System.Drawing.Point(386, 105);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(114, 35);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Usuário";
            // 
            // lblSenha
            // 
            this.lblSenha.AutoSize = true;
            this.lblSenha.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F);
            this.lblSenha.Location = new System.Drawing.Point(386, 193);
            this.lblSenha.Name = "lblSenha";
            this.lblSenha.Size = new System.Drawing.Size(95, 35);
            this.lblSenha.TabIndex = 2;
            this.lblSenha.Text = "Senha";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F);
            this.txtUsuario.Location = new System.Drawing.Point(386, 136);
            this.txtUsuario.MaxLength = 100;
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(382, 42);
            this.txtUsuario.TabIndex = 1;
            // 
            // txtSenha
            // 
            this.txtSenha.Font = new System.Drawing.Font("Wingdings", 15.75F);
            this.txtSenha.Location = new System.Drawing.Point(386, 224);
            this.txtSenha.MaxLength = 100;
            this.txtSenha.Name = "txtSenha";
            this.txtSenha.PasswordChar = 'l';
            this.txtSenha.Size = new System.Drawing.Size(382, 37);
            this.txtSenha.TabIndex = 2;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(112)))), ((int)(((byte)(99)))));
            this.btnLogin.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F);
            this.btnLogin.ForeColor = System.Drawing.SystemColors.Control;
            this.btnLogin.Location = new System.Drawing.Point(386, 280);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(152, 65);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "&Entrar";
            this.btnLogin.UseVisualStyleBackColor = false;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(116)))), ((int)(((byte)(11)))), ((int)(((byte)(13)))));
            this.btnSair.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F);
            this.btnSair.ForeColor = System.Drawing.SystemColors.Control;
            this.btnSair.Location = new System.Drawing.Point(616, 280);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(152, 65);
            this.btnSair.TabIndex = 4;
            this.btnSair.Text = "&Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            // 
            // pnlPlanoDeFundo
            // 
            this.pnlPlanoDeFundo.Controls.Add(this.btnSair);
            this.pnlPlanoDeFundo.Controls.Add(this.btnLogin);
            this.pnlPlanoDeFundo.Controls.Add(this.txtSenha);
            this.pnlPlanoDeFundo.Controls.Add(this.txtUsuario);
            this.pnlPlanoDeFundo.Controls.Add(this.lblSenha);
            this.pnlPlanoDeFundo.Controls.Add(this.lblUsuario);
            this.pnlPlanoDeFundo.Location = new System.Drawing.Point(-10, 178);
            this.pnlPlanoDeFundo.Name = "pnlPlanoDeFundo";
            this.pnlPlanoDeFundo.Size = new System.Drawing.Size(1908, 743);
            this.pnlPlanoDeFundo.TabIndex = 7;
            // 
            // frmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 27F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(237)))), ((int)(((byte)(228)))));
            this.ClientSize = new System.Drawing.Size(1159, 704);
            this.Controls.Add(this.pnlPlanoDeFundo);
            this.Controls.Add(this.pnlCabecalho);
            this.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grupo Socorrista São Francisco de Assis - Login";
            this.pnlCabecalho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogo)).EndInit();
            this.pnlPlanoDeFundo.ResumeLayout(false);
            this.pnlPlanoDeFundo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblUsuario;
        private Label lblSenha;
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Button btnLogin;
        private Button btnSair;
        private Panel pnlPlanoDeFundo;
        private PictureBox pcbLogo;
    }
}
