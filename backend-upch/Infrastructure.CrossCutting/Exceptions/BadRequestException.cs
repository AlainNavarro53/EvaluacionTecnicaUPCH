namespace Infrastructure.CrossCutting.Exceptions;

public class BadRequestException(string message) : Exception(message);