namespace BabyMonitor.API.Common.Exceptions;

public class NotFoundException(string message)
    : Exception(message)
{
}