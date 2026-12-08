namespace CampusHub.Common.Validation;

public interface IValidatable
{
    Dictionary<string, string[]> Validate();
}