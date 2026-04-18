import paho.mqtt.client as mqtt # App para contato via MQTT
import json                     # Conversão -> Python para JSON
import random                   # Valores simulados
import time                     # Tempo

## Config - Broker

# IP
broker = "10.110.18.11"
# Porta Padrão
porta = 1883
# Topico para envio de dados
topico = "aula2/mqtt"

## MQTT Client

# Objeto de Conexão (cliente)
cliente = mqtt.Client()
# Conexão -> Broker, Porta, Tempo de conexão (Keep Alive)
cliente.connect(broker, porta, 60)

## Variables

# Contador
contador = 0

## User Info

# Atualização sobre atividade de envio
print("Enviando dados para o Broker MQTT...")
# Finalização de programa MANUAL
print("Pressione Ctrl + C para encerrar o programa.\n")

## Loop

# Try Catch
try:
    # Exec Contínua até finalização
    while True:
        # Incremento de valor de ciclo
        contador += 1
        # Valores randomicos de Temperatura
        temperatura = random.randint(20, 35) # Entre 20 a 35
        # Valores randomicos de Voltagem
        voltagem = random.randint(100, 230)
        # Dicionário de Dados
        dados = {
            "contador":contador,
            "temperatura":temperatura,
            "voltagem":voltagem
        }

        # Conversão para JSON
        mensagem = json.dumps(dados)

        # Publish para MQTT
        # Envia o topico com a versão JSON de contador e temperatura
        cliente.publish(topico, mensagem)

        # Variáveis direto na string
        print(f"Mensagem enviada: {mensagem}")

        # Await de 2 segundos para próximo envio
        time.sleep(2)
# Encerramento
except KeyboardInterrupt:
    # Msg de encerramento
    print("\nPrograma encerrado pelo usuário.")

    # Desconecta o cliente do Broker MQTT
    cliente.disconnect()
