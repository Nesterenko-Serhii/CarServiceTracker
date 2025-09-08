namespace CarServiceTracker.Exceptions;

public class EntityNotFoundExeption<T>(T? entity) : Exception("Entity not found" + entity?.GetType().Name);