using MQTTnet.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MQTTnet;
using Newtonsoft.Json;

namespace InterfaceIntegracao
{
    public partial class Form1 : Form
    {
        private IMqttClient clienteMqtt;
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            // Criação da Variável do Cliente MQTT
            var fabrica = new MqttFactory();
            // Aplicação da Var para Criação
            clienteMqtt = fabrica.CreateMqttClient();

            // Evento receptor de mensagens:
            clienteMqtt.ApplicationMessageReceivedAsync += eMensagem =>
            {
                // Mensagem -> Texto
                string mensagem = Encoding.UTF8.GetString(eMensagem.ApplicationMessage.Payload);

                // Conversão JSON para Objeto
                // .Deserialize transforma objetos a partir do .NET propiro
                DadosMqtt dados = JsonConvert.DeserializeObject<DadosMqtt>(mensagem);

                // Update da tela
                Invoke((MethodInvoker)delegate
                {
                    lblContador.Text = dados.contador.ToString();
                    lblTemperatura.Text = dados.temperatura.ToString();
                    lblVolt.Text = dados.voltagem.ToString();
                });

                return System.Threading.Tasks.Task.CompletedTask;
            };

            // Config de Conexão
            var opcoes = new MqttClientOptionsBuilder()
                .WithTcpServer(txtBroker.Text, int.Parse(txtPorta.Text))
                .Build();
            // Conecta
            await clienteMqtt.ConnectAsync(opcoes);

            // Assina o Tópico
            await clienteMqtt.SubscribeAsync(txtTopico.Text);
        }

        public class DadosMqtt
        {
            public int contador { get; set; }
            public int temperatura { get; set; }
            public int voltagem { get; set; }
        }
    }
}
