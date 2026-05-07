CREATE PROCEDURE sp_FinalizarOrcamento
    @OrcamentoId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Orcamento WHERE Id = @OrcamentoId)
    BEGIN
        SELECT 1 AS Codigo, 'Orçamento não encontrado.' AS Mensagem;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Orcamento WHERE Id = @OrcamentoId AND Status <> 'Aberto')
    BEGIN
        SELECT 2 AS Codigo, 'Orçamento não está aberto.' AS Mensagem;
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM OrcamentoItem WHERE OrcamentoId = @OrcamentoId)
    BEGIN
        SELECT 3 AS Codigo, 'Orçamento sem itens.' AS Mensagem;
        RETURN;
    END

    DECLARE @Total DECIMAL(18,2);

    SELECT @Total = SUM(Quantidade * ValorUnitario)
    FROM OrcamentoItem
    WHERE OrcamentoId = @OrcamentoId;

    UPDATE Orcamento
    SET ValorTotal = @Total,
        Status = 'Finalizado',
        DataFinalizacao = GETDATE()
    WHERE Id = @OrcamentoId;

    SELECT 0 AS Codigo, 'Orçamento finalizado com sucesso.' AS Mensagem;
END;
