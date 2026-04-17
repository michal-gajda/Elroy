namespace Elroy.Infrastructure.Mvvm.Messages;

using Elroy.Contracts;

public sealed class NameChangedMessage : ValueChangedMessage<NameChanged>
{
    public NameChangedMessage(NameChanged value) : base(value)
    {
    }
}
