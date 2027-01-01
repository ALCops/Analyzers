page 50100 MyPage
{
    SourceTable = Currency;

    layout
    {
        area(Content)
        {
            part(Currency; MyPart) { }
        }
    }

    trigger OnOpenPage()
    var
        Currency: Record Currency;
    begin
        [|Currency.SetLoadFields(Description)|];
        Currency.Get('EUR');
        Message(Currency.Description);
        CurrPage.Currency.Page.Update();
    end;
}

page 50101 MyPart
{
    PageType = ListPart;
    SourceTable = Currency;
}

table 50100 Currency
{
    fields
    {
        field(1; "Code"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Code") { }
    }
}