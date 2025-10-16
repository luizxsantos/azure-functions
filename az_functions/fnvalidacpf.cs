using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace az_functions
{
    public static class fnvalidacpf
    {
        [FunctionName("fnvalidacpf")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("Inicializando a validação de CPF.");

            string name = req.Query["name"];

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            dynamic data = JsonConvert.DeserializeObject(requestBody);
            name = name ?? data?.name;
            if (data == null || data.cpf == null)
            {
                return new BadRequestObjectResult("Por favor, passe um CPF no corpo da requisição.");
            }
            var cpf = (string)data.cpf;

            if (ValidaCpf(cpf) == false)
            {
                return new BadRequestObjectResult($"CPF {cpf} é inválido.");
            }


            string responseMessage = "O cpf não consta na base de débitos ou fraudes.";
            return new OkObjectResult(responseMessage);
        }

        public static bool ValidaCpf(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            // Remove caracteres não numéricos
            var digitsOnly = System.Text.RegularExpressions.Regex.Replace(cpf, @"\D", "");

            if (digitsOnly.Length != 11)
                return false;

            // Rejeita CPFs com todos os dígitos iguais (ex.: 00000000000, 11111111111, ...)
            bool allEqual = true;
            for (int i = 1; i < digitsOnly.Length; i++)
            {
                if (digitsOnly[i] != digitsOnly[0])
                {
                    allEqual = false;
                    break;
                }
            }
            if (allEqual)
                return false;

            // Calcula primeiro dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (digitsOnly[i] - '0') * (10 - i);

            int resto = soma % 11;
            int dig1 = (resto < 2) ? 0 : 11 - resto;

            if (dig1 != (digitsOnly[9] - '0'))
                return false;

            // Calcula segundo dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (digitsOnly[i] - '0') * (11 - i);

            resto = soma % 11;
            int dig2 = (resto < 2) ? 0 : 11 - resto;

            return dig2 == (digitsOnly[10] - '0');
        }
    }
}
