codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyItem: Record MyItem;
    begin
        [|MyItem.SetLoadFields(Description)|];
        MyItem.Get('A');
        Message(MyItem.Description);
    end;
}

table 50100 MyItem
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "No.") { }
    }
}