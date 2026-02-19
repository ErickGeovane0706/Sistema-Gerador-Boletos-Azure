using Azure.Messaging.ServiceBus;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SkiaSharp;
using BarcodeStandard;

namespace FnGeradorBoletos;

public class GeradorCodigoBarras
{
    private readonly ILogger<GeradorCodigoBarras> _logger;
    private readonly string _queueName = "gerador-codigo-barras";

    public GeradorCodigoBarras(ILogger<GeradorCodigoBarras> logger)
    {
        _logger = logger;
    }

    [Function("barcode-generate")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("Processando geração de código de barras...");

        string connectionString = Environment.GetEnvironmentVariable("ServiceBusConnectionString");

        if (string.IsNullOrEmpty(connectionString))
        {
            _logger.LogError("ERRO: A Connection String não foi encontrada.");
            return new StatusCodeResult(StatusCodes.Status500InternalServerError);
        }

        try
        {
            // LEITURA DOS DADOS
            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);

            string valor = data?.valor;
            string dataVencimento = data?.dataVencimento;

            if (string.IsNullOrEmpty(valor) || string.IsNullOrEmpty(dataVencimento))
            {
                return new BadRequestObjectResult("Os campos 'valor' e 'dataVencimento' são obrigatórios.");
            }

            // TRATAMENTO DA DATA
            if (!DateTime.TryParse(dataVencimento, out DateTime dateObj))
            {
                return new BadRequestObjectResult("Data de Vencimento Inválida.");
            }
            string dateStr = dateObj.ToString("yyyyMMdd");

            // TRATAMENTO DO VALOR
            if (!decimal.TryParse(valor, out decimal valorDecimal))
            {
                return new BadRequestObjectResult("Valor Inválido.");
            }

            // CORREÇÃO AQUI: Multiplicar por 100 para ter os centavos corretos (Ex: 100.50 vira 10050)
            int valorCentavos = (int)(valorDecimal * 100);
            string valorStr = valorCentavos.ToString("D8");

            // MONTAGEM DO CÓDIGO
            string bankCode = "008";
            string baseCode = string.Concat(bankCode, dateStr, valorStr);
            string barcodeData = baseCode.Length < 44 ? baseCode.PadRight(44, '0') : baseCode.Substring(0, 44);

            _logger.LogInformation($"Código numérico gerado: {barcodeData}");

            // GERAÇÃO DA IMAGEM BASE64 (USANDO SkiaSharp)
            string base64String = "";
            try
            {
                Barcode barcodeLib = new Barcode();
                barcodeLib.IncludeLabel = true;

                // Usar SKColorF em vez de System.Drawing.Color
                var fore = new SKColorF(0f, 0f, 0f, 1f); // preto
                var back = new SKColorF(1f, 1f, 1f, 1f); // branco

                // Gera SKImage
                using (var skImage = barcodeLib.Encode(BarcodeStandard.Type.Code128, barcodeData, fore, back, 400, 100))
                {
                    // Converte SKImage para PNG bytes
                    using (var skData = skImage.Encode(SKEncodedImageFormat.Png, 100))
                    {
                        byte[] imageBytes = skData.ToArray();
                        base64String = Convert.ToBase64String(imageBytes);
                    }
                }
            }
            catch (Exception exImg)
            {
                _logger.LogError($"Erro ao gerar imagem: {exImg.Message}");
                // Dica: Se a imagem falhar, talvez você queira continuar sem ela em vez de travar tudo?
                // Se quiser continuar, apenas remova o 'return' abaixo.
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }

            // CRIAÇÃO DO RETORNO (Aqui garantimos que os dados corretos vão pro JSON)
            var resultObject = new
            {
                barcode = barcodeData,          // O número do código de barras
                valorOriginal = valorDecimal,   // O valor numérico (ex: 100.10)
                DataVencimento = dateObj,       // A data
                ImagemBase64 = base64String     // A string gigante da imagem
            };

            // Envia para o Service Bus
            await SendFileFallback(resultObject, connectionString, _queueName);

            // Retorna para o Postman/Front-end
            return new OkObjectResult(resultObject);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erro geral ao processar: {ex.Message}");
            return new StatusCodeResult(StatusCodes.Status500InternalServerError);
        }
    }

    private async Task SendFileFallback(object resultObject, string connectionString, string queueName)
    {
        await using var client = new ServiceBusClient(connectionString);
        ServiceBusSender sender = client.CreateSender(queueName);

        // Serializa usando System.Text.Json
        string messageBody = System.Text.Json.JsonSerializer.Serialize(resultObject);
        ServiceBusMessage message = new ServiceBusMessage(messageBody);

        _logger.LogInformation("Enviando mensagem para o Service Bus...");
        await sender.SendMessageAsync(message);
    }
}