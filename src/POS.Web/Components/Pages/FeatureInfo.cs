namespace POS.Web.Components.Pages;

/// <summary>A landing page feature: the localization keys of its title and text, and whether it is not built yet.</summary>
public sealed record FeatureInfo(string TitleKey, string TextKey, bool Soon);
