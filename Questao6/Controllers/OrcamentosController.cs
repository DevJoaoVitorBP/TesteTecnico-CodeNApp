using Microsoft.AspNetCore.Mvc;
using Questao6.Dtos;

namespace Questao6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrcamentosController : ControllerBase
{
    [HttpPost]
    public IActionResult Cadastrar([FromBody] OrcamentoRequest request)
    {
        List<string> errors = new List<string>();

        if (request.ClienteId <= 0)
        {
            errors.Add("clienteId é obrigatório.");
        }

        if (request.VeiculoId <= 0)
        {
            errors.Add("veiculoId é obrigatório.");
        }

        if (request.Itens is null || request.Itens.Count == 0)
        {
            errors.Add("Deve existir pelo menos 1 item.");
        }
        else
        {
            for (int i = 0; i < request.Itens.Count; i++)
            {
                OrcamentoItemRequest item = request.Itens[i];

                if (string.IsNullOrWhiteSpace(item.Descricao))
                {
                    errors.Add($"Item {i + 1}: descrição é obrigatória.");
                }

                if (item.Quantidade <= 0)
                {
                    errors.Add($"Item {i + 1}: quantidade deve ser maior que zero.");
                }

                if (item.ValorUnitario <= 0)
                {
                    errors.Add($"Item {i + 1}: valor unitário deve ser maior que zero.");
                }
            }
        }

        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        decimal total = request.Itens!.Sum(item => item.Quantidade * item.ValorUnitario);

        OrcamentoResponse response = new OrcamentoResponse(
            request.ClienteId,
            request.VeiculoId,
            total,
            request.Itens!.Select(item => new OrcamentoItemResponse(
                item.Descricao,
                item.Quantidade,
                item.ValorUnitario,
                item.Quantidade * item.ValorUnitario)).ToList());

        return Ok(response);
    }
}
