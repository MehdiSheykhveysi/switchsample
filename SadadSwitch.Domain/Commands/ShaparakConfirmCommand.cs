using Sharedkernel.Common.Models.SadaSwitchs;

namespace SadadSwitch.Domain.Commands;

public class ShaparakConfirmCommand<SadadSwitchRequest>(SadadSwitchRequest data) where SadadSwitchRequest : ISadadSwitchRequest
{
    public SadadSwitchRequest Data { get; } = data;
}
