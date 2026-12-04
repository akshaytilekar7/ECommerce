
namespace EC.Message.Events;

public enum ScreeningOutcome
{
    Clear = 1,
    PotentialMatch = 2,   // a human must review
    ConfirmedHit = 3
}
