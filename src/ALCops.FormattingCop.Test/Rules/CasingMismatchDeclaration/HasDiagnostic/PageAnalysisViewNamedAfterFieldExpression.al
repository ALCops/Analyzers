page 50100 MyPage
{
    PageType = List;

    layout
    {
        area(Content)
        {
            field(MyField; [|quantity|]) { }
        }
    }

    analysisviews
    {
        analysisview(quantity)
        {
            DefinitionFile = 'MyView.analysis.json';
        }
    }

    var
        Quantity: Decimal;
}
