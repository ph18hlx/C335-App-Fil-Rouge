namespace app_fil_rouge.Controls;

/// <summary>
/// Disposition responsive des écrans de séance :
/// - portrait : progression en haut, carte au milieu, boutons en bas (une colonne),
/// - paysage  : progression en haut, carte à gauche, boutons à droite (deux colonnes).
/// </summary>
public static class SessionLayout
{
    public static void Apply(Grid root, View header, View card, View actions, bool landscape)
    {
        root.RowDefinitions.Clear();
        root.ColumnDefinitions.Clear();

        if (landscape)
        {
            root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            root.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            root.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            root.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            Place(header, row: 0, column: 0, columnSpan: 2);
            Place(card, row: 1, column: 0);
            Place(actions, row: 1, column: 1);
            actions.VerticalOptions = LayoutOptions.Center;
        }
        else
        {
            root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            root.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            root.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            root.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            Place(header, row: 0, column: 0);
            Place(card, row: 1, column: 0);
            Place(actions, row: 2, column: 0);
            actions.VerticalOptions = LayoutOptions.End;
        }
    }

    private static void Place(View view, int row, int column, int columnSpan = 1)
    {
        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
        Grid.SetColumnSpan(view, columnSpan);
    }
}
