using System.Collections.Generic;

namespace ResourceReadoutPlus.Ui;

public sealed class MenuSection
{
    public string? title;
    public List<MenuItem> items = new List<MenuItem>();
}
