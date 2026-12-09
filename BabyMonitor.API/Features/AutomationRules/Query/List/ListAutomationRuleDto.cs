using BabyMonitor.API.Enums;
namespace BabyMonitor.API.Features.AutomationRules.Query.List;

public record ListAutomationRuleDto(int Id, 
    int SensorId, 
    string SensorName,
    int ActuatorId,
    string ActuatorName, 
    double Threshold,
    ComparisonType ComparisonType,
    bool DesiredState, 
    bool IsEnabled);
