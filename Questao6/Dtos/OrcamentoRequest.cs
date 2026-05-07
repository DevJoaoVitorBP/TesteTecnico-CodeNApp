namespace Questao6.Dtos;

public record OrcamentoRequest(int ClienteId, int VeiculoId, List<OrcamentoItemRequest> Itens);
