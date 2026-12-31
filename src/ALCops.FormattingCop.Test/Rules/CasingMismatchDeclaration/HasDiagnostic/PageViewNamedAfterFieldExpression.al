table 50100 MyTable
{
    fields
    {
        field(1; MyKey; Integer) { }
    }
}

page 50100 MyPage
{
    PageType = List;
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            field(MyField; [|quantity|]) { }
        }
    }

    views
    {
        view(quantity) { }
    }

    var
        Quantity: Decimal;
}
