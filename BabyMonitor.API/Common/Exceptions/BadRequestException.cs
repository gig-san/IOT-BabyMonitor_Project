namespace BabyMonitor.API.Common.Exceptions;

public class BadRequestException(string message)
    : Exception(message)
{
}