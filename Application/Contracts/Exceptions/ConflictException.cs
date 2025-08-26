namespace Application.Contracts.Exceptions;

public class ConflictException(string message) : Exception(message);