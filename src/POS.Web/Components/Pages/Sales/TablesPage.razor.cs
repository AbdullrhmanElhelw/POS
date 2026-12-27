using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Restaurant;
using POS.Domain.Common;
using POS.Web.Components.Pages.Sales.Tables;

namespace POS.Web.Components.Pages.Sales;

public partial class TablesPage : IAsyncDisposable
{
    [Inject] private IExtendedPosService ExtendedPos { get; set; } = default!;
    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;
    [Inject] private POS.Web.Realtime.PosLiveSyncService LiveSync { get; set; } = default!;

    private enum PanelMode { None, Section, Bulk, Table }

    private CancellationTokenSource? _pollCts;

    private IReadOnlyList<TableSectionDto>? _sections;
    private IReadOnlyList<RestaurantTableDto>? _tables;
    private IReadOnlyList<string> _errors = [];

    private SectionFilterMode _filterMode = SectionFilterMode.Section;
    private int? _selectedSectionId;
    private PanelMode _activePanel = PanelMode.None;

    private int? _editSectionId;
    private string _sectionName = string.Empty;
    private int _sectionOrder = 1;
    private bool _sectionActive = true;

    private int? _editTableId;
    private int? _tableSectionId;
    private string _name = string.Empty;
    private string _code = string.Empty;
    private int _capacity = 4;
    private bool _isActive = true;
    private bool _saving;

    private int AvailableCount => _tables?.Count(t => t.IsActive && t.OpenOrderId is null) ?? 0;
    private int OccupiedCount => _tables?.Count(t => t.OpenOrderId is not null) ?? 0;
    private int UnassignedCount => _tables?.Count(t => t.SectionId is null) ?? 0;

    private TableSectionDto? CurrentSection =>
        _filterMode == SectionFilterMode.Section && _selectedSectionId is { } sid
            ? _sections?.FirstOrDefault(s => s.Id == sid)
            : null;

    private IReadOnlyList<RestaurantTableDto> VisibleTables => _tables is null
        ? []
        : _filterMode switch
        {
            SectionFilterMode.All => _tables,
            SectionFilterMode.Unassigned => _tables.Where(t => t.SectionId is null).ToList(),
            _ => _tables.Where(t => t.SectionId == _selectedSectionId).ToList()
        };

    protected override async Task InitializeAsync()
    {
        await LoadAllAsync(selectFirst: true);
        LiveSync.TablesChanged += OnLiveTablesChangedAsync;
        StartPolling();
    }

    private Task OnLiveTablesChangedAsync() => InvokeAsync(async () =>
    {
        await LoadAllAsync();
        StateHasChanged();
    });

    private void StartPolling()
    {
        _pollCts?.Cancel();
        _pollCts?.Dispose();
        _pollCts = new CancellationTokenSource();
        var token = _pollCts.Token;

        _ = Task.Run(async () =>
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
            try
            {
                while (await timer.WaitForNextTickAsync(token))
                {
                    if (_saving || _activePanel != PanelMode.None) continue;
                    await InvokeAsync(async () =>
                    {
                        await LoadAllAsync();
                        StateHasChanged();
                    });
                }
            }
            catch (OperationCanceledException)
            {
            }
        }, token);
    }

    public ValueTask DisposeAsync()
    {
        LiveSync.TablesChanged -= OnLiveTablesChangedAsync;
        _pollCts?.Cancel();
        _pollCts?.Dispose();
        return ValueTask.CompletedTask;
    }

    private async Task LoadAllAsync(bool selectFirst = false)
    {
        _sections = await ExtendedPos.GetSectionsAsync();
        _tables = await ExtendedPos.GetTablesAsync();

        if (selectFirst)
        {
            if (_sections.Count > 0)
            {
                _filterMode = SectionFilterMode.Section;
                _selectedSectionId = _sections[0].Id;
                _tableSectionId = _selectedSectionId;
            }
            else
            {
                _filterMode = SectionFilterMode.All;
                _selectedSectionId = null;
            }
        }
    }

    private void SelectSection(int sectionId)
    {
        _filterMode = SectionFilterMode.Section;
        _selectedSectionId = sectionId;
        if (_editTableId is null)
        {
            _tableSectionId = sectionId;
        }
    }

    private void SelectUnassigned()
    {
        _filterMode = SectionFilterMode.Unassigned;
        _selectedSectionId = null;
        if (_editTableId is null)
        {
            _tableSectionId = null;
        }
    }

    private void SelectAll()
    {
        _filterMode = SectionFilterMode.All;
        _selectedSectionId = null;
    }

    private void OpenAddSection()
    {
        if (_activePanel == PanelMode.Section && _editSectionId is null)
        {
            ClosePanel();
            return;
        }

        _editSectionId = null;
        _sectionName = string.Empty;
        _sectionOrder = (_sections?.Count ?? 0) + 1;
        _sectionActive = true;
        _activePanel = PanelMode.Section;
    }

    private void OpenEditSection(TableSectionDto sec)
    {
        _editSectionId = sec.Id;
        _sectionName = sec.Name;
        _sectionOrder = sec.DisplayOrder;
        _sectionActive = sec.IsActive;
        _activePanel = PanelMode.Section;
    }

    private void OpenBulkCreate()
    {
        _activePanel = _activePanel == PanelMode.Bulk ? PanelMode.None : PanelMode.Bulk;
    }

    private void OpenAddTable()
    {
        if (_activePanel == PanelMode.Table && _editTableId is null)
        {
            ClosePanel();
            return;
        }

        _editTableId = null;
        _tableSectionId = _filterMode == SectionFilterMode.Section ? _selectedSectionId : null;
        _name = string.Empty;
        _code = string.Empty;
        _capacity = 4;
        _isActive = true;
        _activePanel = PanelMode.Table;
    }

    private void OpenEditTable(RestaurantTableDto t)
    {
        _editTableId = t.Id;
        _tableSectionId = t.SectionId;
        _name = t.Name;
        _code = t.Code;
        _capacity = t.Capacity;
        _isActive = t.IsActive;
        _activePanel = PanelMode.Table;
    }

    private void ClosePanel()
    {
        _activePanel = PanelMode.None;
        _editSectionId = null;
        _editTableId = null;
    }

    private async Task SaveSectionAsync((string Name, int DisplayOrder, bool IsActive) form)
    {
        _saving = true;
        _errors = [];
        try
        {
            await ExtendedPos.SaveSectionAsync(_editSectionId, form.Name, form.DisplayOrder, form.IsActive);
            Toasts.Success(L["Common.Saved"]);
            ClosePanel();
            await LoadAllAsync(selectFirst: _selectedSectionId is null);
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task CreateBulkAsync((int SectionId, int Count, string Prefix, int Capacity) form)
    {
        _saving = true;
        _errors = [];
        try
        {
            await ExtendedPos.CreateBulkTablesAsync(form.SectionId, form.Count, form.Prefix, form.Capacity);
            Toasts.Success(L["Common.Saved"]);
            _filterMode = SectionFilterMode.Section;
            _selectedSectionId = form.SectionId;
            ClosePanel();
            await LoadAllAsync();
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _saving = false;
        }
    }

    private async Task SaveTableAsync((int? SectionId, string Name, string Code, int Capacity, bool IsActive) form)
    {
        _saving = true;
        _errors = [];
        try
        {
            await ExtendedPos.SaveTableAsync(_editTableId, form.Name, form.Code, form.Capacity, form.IsActive, form.SectionId);
            Toasts.Success(L["Common.Saved"]);
            ClosePanel();
            await LoadAllAsync();
        }
        catch (DomainException ex)
        {
            _errors = [L[ex.Message].Value];
        }
        finally
        {
            _saving = false;
        }
    }
}
