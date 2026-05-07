namespace Questao6.Dtos;

public record OrcamentoResponse(int ClienteId, int VeiculoId, decimal ValorTotal, List<OrcamentoItemResponse> Itens);
