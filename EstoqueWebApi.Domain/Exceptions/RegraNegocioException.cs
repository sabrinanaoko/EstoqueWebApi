namespace EstoqueWebApi.Domain.Exceptions;

public sealed class RegraNegocioException(string message) : Exception(message);
