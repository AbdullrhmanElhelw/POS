using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using POS.Application.Modules.Catalog.Products;
using POS.Application.Modules.Catalog.Products.Recipes;

namespace POS.Web.Components.Pages.Products.Components;

public partial class ProductRecipeCard
{
    private int _selectedIngredientId;
    private decimal _newQty = 1m;
    private bool _updateCost = true;

    [Inject] private IStringLocalizer<SharedResource> L { get; set; } = default!;

    [Parameter] public int ProductId { get; set; }
    [Parameter] public decimal SellingPrice { get; set; }
    [Parameter] public List<RecipeItemDto> Lines { get; set; } = [];
    [Parameter] public IReadOnlyList<ProductDto> Candidates { get; set; } = [];
    [Parameter] public IReadOnlyList<string> Errors { get; set; } = [];
    [Parameter] public bool Saving { get; set; }
    [Parameter] public EventCallback<(IReadOnlyList<RecipeLineInput> Items, bool UpdateProductCost)> OnSave { get; set; }

    private IEnumerable<ProductDto> AvailableIngredients =>
        Candidates.Where(c => c.Id != ProductId && Lines.All(l => l.IngredientProductId != c.Id));

    private decimal CalculatedCost => decimal.Round(Lines.Sum(l => l.LineCost), 4, MidpointRounding.AwayFromZero);

    private decimal ProfitMargin => SellingPrice - CalculatedCost;

    private decimal ProfitMarginPercent => SellingPrice > 0m
        ? decimal.Round((SellingPrice - CalculatedCost) / SellingPrice * 100m, 1, MidpointRounding.AwayFromZero)
        : 0m;

    private void AddIngredient()
    {
        if (_selectedIngredientId <= 0 || _newQty <= 0)
        {
            return;
        }

        var candidate = Candidates.FirstOrDefault(c => c.Id == _selectedIngredientId);
        if (candidate is null)
        {
            return;
        }

        Lines.Add(new RecipeItemDto(
            candidate.Id,
            candidate.Name,
            candidate.UnitSymbol,
            candidate.PurchaseCost,
            _newQty));

        _selectedIngredientId = 0;
        _newQty = 1m;
    }

    private void UpdateQuantity(RecipeItemDto line, ChangeEventArgs e)
    {
        if (!decimal.TryParse(e.Value?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var qty) || qty <= 0)
        {
            return;
        }

        var index = Lines.FindIndex(l => l.IngredientProductId == line.IngredientProductId);
        if (index >= 0)
        {
            Lines[index] = line with { Quantity = qty };
        }
    }

    private void RemoveIngredient(int ingredientId) =>
        Lines.RemoveAll(l => l.IngredientProductId == ingredientId);

    private Task SaveAsync()
    {
        var inputs = Lines.Select(l => new RecipeLineInput(l.IngredientProductId, l.Quantity)).ToList();
        return OnSave.InvokeAsync((inputs, _updateCost));
    }
}
