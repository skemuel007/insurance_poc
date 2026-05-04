namespace InsuranceApp.Domain.Exceptions;

public class DomainException(string message) : Exception(message);

public class NotFoundException(string name, object key)
    : DomainException($"Entity '{name}' with key '{key}' was not found.");

public class ValidationException(string message) : DomainException(message);
