page 50100 MyPage
{
    layout
    {
        area(Content)
        {
            field(MyControl; [|quantity|]) { }
        }
    }

    actions
    {
        area(Processing)
        {
            action(quantity) { }
        }
    }

    var
        Quantity: Decimal;
}
