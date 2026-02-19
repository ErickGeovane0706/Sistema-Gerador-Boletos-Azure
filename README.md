# 💳 Sistema de Geração e Validação de Boletos (Azure Cloud)

![Azure](https://img.shields.io/badge/azure-%230072C6.svg?style=for-the-badge&logo=microsoftazure&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=.net&logoColor=white)
![JavaScript](https://img.shields.io/badge/javascript-%23323330.svg?style=for-the-badge&logo=javascript&logoColor=%23F7DF1E)

Este projeto é uma solução de ponta a ponta para o ecossistema de pagamentos, desenvolvida como desafio final na **DIO**. Ele integra uma interface web intuitiva com um back-end robusto baseado em **Azure Functions** e mensageria assíncrona com **Service Bus**.

---

## 🚀 Fluxo do Sistema

O sistema opera em uma arquitetura distribuída e escalonável:
1. **Geração**: O usuário informa valor e data. A API gera o código de 44 dígitos e a imagem **Base64** via **SkiaSharp**.
2. **Mensageria**: Os dados são disparados para o **Azure Service Bus**, garantindo que a informação do boleto chegue com segurança ao barramento de serviços.
3. **Validação**: Uma função secundária valida a integridade do código, fornecendo feedback visual imediato (Verde para sucesso / Vermelho para erro).

---

## 🛠️ Tecnologias e Bibliotecas

### **Back-end (C# / .NET 9)**
* **Azure Functions**: Gatilhos HTTP em modelo isolado.
* **Azure Service Bus**: Gerenciamento de filas para integração assíncrona.
* **SkiaSharp**: Motor gráfico para geração do código de barras.

### **Front-end (Web)**
* **HTML5 / CSS3 (Bootstrap)**: Design moderno e responsivo.
* **Vanilla JavaScript**: Integração direta com as APIs via Fetch.

---

## 📁 Estrutura do Repositório

```text
├── FnGeradorBoletos/   # Processamento e envio ao Service Bus
├── FnValidaBoleto/     # Lógica de validação de boletos
├── Front/              # Interface do usuário (HTML/JS/CSS)
├── Infra/              # Templates ARM (Infraestrutura como Código)
└── README.md
```
## ⚙️ Como Executar o Projeto

### 1. Configuração Local
Como os arquivos de chaves são ignorados por segurança (via `.gitignore`), você deve criar manualmente um arquivo `local.settings.json` dentro das pastas `FnGeradorBoletos` e `FnValidaBoleto` com a seguinte estrutura:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "ServiceBusConnectionString": "SUA_CHAVE_DO_AZURE_AQUI"
  },
  "Host": {
    "CORS": "*"
  }
}
```
### 2. Execução
* **Back-end**: No **Visual Studio**, abra a solução do projeto e pressione `F5` para iniciar a execução das Azure Functions localmente.
* **Front-end**: No **VS Code**, utilize a extensão **Live Server** para rodar o arquivo `index.html` localizado na pasta `Front`.

---

## 📊 Resultados Alcançados
* **Conectividade**: Integração total e funcional estabelecida entre o Front-end (JavaScript) e o ambiente Cloud (Azure Functions).
* **Mensageria**: Fluxo de mensagens validado com sucesso através do **Service Bus Explorer**, garantindo a persistência e o rastreio dos dados.
* **Infraestrutura**: Projeto devidamente documentado com **ARM Templates** na pasta `Infra`, permitindo a replicação simplificada de todo o ambiente de nuvem.

---

> Desenvolvido com dedicação por **Erick Geovane Silvestre da Silva**.

