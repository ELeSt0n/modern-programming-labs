namespace OnlineStore.Domain;

/// <summary>
/// Порушення конкретного бізнес-правила. Код правила дає змогу відрізнити його
/// від інших InvalidOperationException, наприклад під час формування відповіді API.
/// </summary>
public sealed class DomainRuleViolationException(string ruleCode, string message)
    : InvalidOperationException(message)
{
    public string RuleCode { get; } = ruleCode;
}
