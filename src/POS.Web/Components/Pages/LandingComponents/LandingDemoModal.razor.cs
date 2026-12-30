using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Common.Messaging;
using POS.Application.Modules.Leads.Commands.SubmitDemoRequest;
using POS.Web.Components.Shared;

namespace POS.Web.Components.Pages.LandingComponents;

public partial class LandingDemoModal
{
    [Inject] private ISender Sender { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private ToastService Toasts { get; set; } = default!;

    [Parameter] public bool Open { get; set; }
    [Parameter] public EventCallback OnClose { get; set; }

    private string _contactName = string.Empty;
    private string _phone = string.Empty;
    private string _businessName = string.Empty;
    private int _branchCount = 1;
    private string? _notes;
    private bool _submitting;
    private bool _submitted;
    private IReadOnlyList<string> _errors = [];

    private async Task SubmitAsync()
    {
        if (_submitting)
        {
            return;
        }

        _errors = [];
        _submitting = true;
        try
        {
            var result = await Sender.Send(new SubmitDemoRequestCommand(
                _contactName,
                _phone,
                _businessName,
                _branchCount,
                _notes));

            if (result.IsSuccess)
            {
                _submitted = true;
                Toasts.Success(L["Landing.Demo.SuccessTitle"]);
            }
            else
            {
                _errors = result.Errors.Select(e => L[e].Value).ToArray();
            }
        }
        finally
        {
            _submitting = false;
        }
    }

    private async Task CloseAsync()
    {
        _errors = [];
        if (_submitted)
        {
            _contactName = string.Empty;
            _phone = string.Empty;
            _businessName = string.Empty;
            _branchCount = 1;
            _notes = null;
            _submitted = false;
        }

        await OnClose.InvokeAsync();
    }
}
