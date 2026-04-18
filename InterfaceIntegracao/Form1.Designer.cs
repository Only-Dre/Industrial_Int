namespace InterfaceIntegracao
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTitle = new System.Windows.Forms.Panel();
            this.panelConfigs = new System.Windows.Forms.Panel();
            this.lblTopico = new System.Windows.Forms.Label();
            this.lblPorta = new System.Windows.Forms.Label();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.lblBroker = new System.Windows.Forms.Label();
            this.btnConectar = new System.Windows.Forms.Button();
            this.txtTopico = new System.Windows.Forms.TextBox();
            this.txtPorta = new System.Windows.Forms.TextBox();
            this.txtBroker = new System.Windows.Forms.TextBox();
            this.panelDadosR = new System.Windows.Forms.Panel();
            this.lblTXTTemp = new System.Windows.Forms.Label();
            this.lblTXTCont = new System.Windows.Forms.Label();
            this.lblDadosR = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.lblContador = new System.Windows.Forms.Label();
            this.lblVolt = new System.Windows.Forms.Label();
            this.lblTXTVolt = new System.Windows.Forms.Label();
            this.panelConfigs.SuspendLayout();
            this.panelDadosR.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTitle
            // 
            this.panelTitle.BackColor = System.Drawing.Color.PaleTurquoise;
            this.panelTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTitle.Location = new System.Drawing.Point(12, 12);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(776, 65);
            this.panelTitle.TabIndex = 0;
            // 
            // panelConfigs
            // 
            this.panelConfigs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelConfigs.Controls.Add(this.lblTopico);
            this.panelConfigs.Controls.Add(this.lblPorta);
            this.panelConfigs.Controls.Add(this.btnDesconectar);
            this.panelConfigs.Controls.Add(this.lblBroker);
            this.panelConfigs.Controls.Add(this.btnConectar);
            this.panelConfigs.Controls.Add(this.txtTopico);
            this.panelConfigs.Controls.Add(this.txtPorta);
            this.panelConfigs.Controls.Add(this.txtBroker);
            this.panelConfigs.Location = new System.Drawing.Point(12, 107);
            this.panelConfigs.Name = "panelConfigs";
            this.panelConfigs.Size = new System.Drawing.Size(776, 145);
            this.panelConfigs.TabIndex = 1;
            // 
            // lblTopico
            // 
            this.lblTopico.AutoSize = true;
            this.lblTopico.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTopico.Location = new System.Drawing.Point(389, 45);
            this.lblTopico.Name = "lblTopico";
            this.lblTopico.Size = new System.Drawing.Size(51, 17);
            this.lblTopico.TabIndex = 8;
            this.lblTopico.Text = "Tópico";
            // 
            // lblPorta
            // 
            this.lblPorta.AutoSize = true;
            this.lblPorta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblPorta.Location = new System.Drawing.Point(263, 45);
            this.lblPorta.Name = "lblPorta";
            this.lblPorta.Size = new System.Drawing.Size(42, 17);
            this.lblPorta.TabIndex = 7;
            this.lblPorta.Text = "Porta";
            // 
            // btnDesconectar
            // 
            this.btnDesconectar.Location = new System.Drawing.Point(630, 83);
            this.btnDesconectar.Name = "btnDesconectar";
            this.btnDesconectar.Size = new System.Drawing.Size(89, 43);
            this.btnDesconectar.TabIndex = 7;
            this.btnDesconectar.Text = "Desconectar";
            this.btnDesconectar.UseVisualStyleBackColor = true;
            // 
            // lblBroker
            // 
            this.lblBroker.AutoSize = true;
            this.lblBroker.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBroker.Location = new System.Drawing.Point(35, 45);
            this.lblBroker.Name = "lblBroker";
            this.lblBroker.Size = new System.Drawing.Size(50, 17);
            this.lblBroker.TabIndex = 6;
            this.lblBroker.Text = "Broker";
            // 
            // btnConectar
            // 
            this.btnConectar.Location = new System.Drawing.Point(630, 19);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(89, 43);
            this.btnConectar.TabIndex = 6;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = true;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            // 
            // txtTopico
            // 
            this.txtTopico.Location = new System.Drawing.Point(383, 65);
            this.txtTopico.Name = "txtTopico";
            this.txtTopico.Size = new System.Drawing.Size(100, 20);
            this.txtTopico.TabIndex = 5;
            // 
            // txtPorta
            // 
            this.txtPorta.Location = new System.Drawing.Point(257, 65);
            this.txtPorta.Name = "txtPorta";
            this.txtPorta.Size = new System.Drawing.Size(100, 20);
            this.txtPorta.TabIndex = 4;
            // 
            // txtBroker
            // 
            this.txtBroker.Location = new System.Drawing.Point(26, 65);
            this.txtBroker.Name = "txtBroker";
            this.txtBroker.Size = new System.Drawing.Size(204, 20);
            this.txtBroker.TabIndex = 3;
            // 
            // panelDadosR
            // 
            this.panelDadosR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDadosR.Controls.Add(this.lblTXTVolt);
            this.panelDadosR.Controls.Add(this.lblVolt);
            this.panelDadosR.Controls.Add(this.lblTXTTemp);
            this.panelDadosR.Controls.Add(this.lblTXTCont);
            this.panelDadosR.Controls.Add(this.lblDadosR);
            this.panelDadosR.Controls.Add(this.lblTemperatura);
            this.panelDadosR.Controls.Add(this.lblContador);
            this.panelDadosR.Location = new System.Drawing.Point(12, 258);
            this.panelDadosR.Name = "panelDadosR";
            this.panelDadosR.Size = new System.Drawing.Size(776, 145);
            this.panelDadosR.TabIndex = 2;
            // 
            // lblTXTTemp
            // 
            this.lblTXTTemp.AutoSize = true;
            this.lblTXTTemp.Location = new System.Drawing.Point(353, 28);
            this.lblTXTTemp.Name = "lblTXTTemp";
            this.lblTXTTemp.Size = new System.Drawing.Size(67, 13);
            this.lblTXTTemp.TabIndex = 12;
            this.lblTXTTemp.Text = "Temperatura";
            // 
            // lblTXTCont
            // 
            this.lblTXTCont.AutoSize = true;
            this.lblTXTCont.Location = new System.Drawing.Point(254, 28);
            this.lblTXTCont.Name = "lblTXTCont";
            this.lblTXTCont.Size = new System.Drawing.Size(50, 13);
            this.lblTXTCont.TabIndex = 11;
            this.lblTXTCont.Text = "Contador";
            // 
            // lblDadosR
            // 
            this.lblDadosR.AutoSize = true;
            this.lblDadosR.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblDadosR.Location = new System.Drawing.Point(35, 13);
            this.lblDadosR.Name = "lblDadosR";
            this.lblDadosR.Size = new System.Drawing.Size(120, 17);
            this.lblDadosR.TabIndex = 10;
            this.lblDadosR.Text = "Dados Recebidos";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.5F);
            this.lblTemperatura.Location = new System.Drawing.Point(378, 67);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(27, 29);
            this.lblTemperatura.TabIndex = 9;
            this.lblTemperatura.Text = "0";
            // 
            // lblContador
            // 
            this.lblContador.AutoSize = true;
            this.lblContador.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.5F);
            this.lblContador.Location = new System.Drawing.Point(252, 67);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(27, 29);
            this.lblContador.TabIndex = 8;
            this.lblContador.Text = "0";
            // 
            // lblVolt
            // 
            this.lblVolt.AutoSize = true;
            this.lblVolt.Font = new System.Drawing.Font("Microsoft Sans Serif", 18.5F);
            this.lblVolt.Location = new System.Drawing.Point(481, 67);
            this.lblVolt.Name = "lblVolt";
            this.lblVolt.Size = new System.Drawing.Size(27, 29);
            this.lblVolt.TabIndex = 13;
            this.lblVolt.Text = "0";
            // 
            // lblTXTVolt
            // 
            this.lblTXTVolt.AutoSize = true;
            this.lblTXTVolt.Location = new System.Drawing.Point(457, 28);
            this.lblTXTVolt.Name = "lblTXTVolt";
            this.lblTXTVolt.Size = new System.Drawing.Size(51, 13);
            this.lblTXTVolt.TabIndex = 14;
            this.lblTXTVolt.Text = "Voltagem";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelDadosR);
            this.Controls.Add(this.panelConfigs);
            this.Controls.Add(this.panelTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panelConfigs.ResumeLayout(false);
            this.panelConfigs.PerformLayout();
            this.panelDadosR.ResumeLayout(false);
            this.panelDadosR.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Panel panelConfigs;
        private System.Windows.Forms.TextBox txtTopico;
        private System.Windows.Forms.TextBox txtPorta;
        private System.Windows.Forms.TextBox txtBroker;
        private System.Windows.Forms.Panel panelDadosR;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lblTopico;
        private System.Windows.Forms.Label lblPorta;
        private System.Windows.Forms.Label lblBroker;
        private System.Windows.Forms.Label lblTXTTemp;
        private System.Windows.Forms.Label lblTXTCont;
        private System.Windows.Forms.Label lblDadosR;
        private System.Windows.Forms.Label lblTXTVolt;
        private System.Windows.Forms.Label lblVolt;
    }
}

