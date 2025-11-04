namespace Infrastructure.CrossCutting.Exceptions;

public class WarningException(string message) : Exception(message);