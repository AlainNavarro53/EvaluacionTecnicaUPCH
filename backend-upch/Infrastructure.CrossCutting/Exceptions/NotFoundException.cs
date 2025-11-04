namespace Infrastructure.CrossCutting.Exceptions;

public class NotFoundException(string message) : Exception(message);