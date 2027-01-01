codeunit 50100 MyCodeunit
{
    procedure MyProcedure(): Integer
    var
        Currency: Record Currency;
    begin
        [|Currency.SetLoadFields(Description)|];
        Currency.Get('EUR');
        Message(Currency.Description);
        exit(Enum::Currency::Euro.AsInteger());
    end;
}

enum 50100 Currency
{
    value(0; Euro) { }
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