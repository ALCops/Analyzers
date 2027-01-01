codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
        MyQueries: array[2] of Query MyQuery;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.FindFirst();
        Message(MyQueries[GetIndex(MyReference)].Description);
    end;

    local procedure GetIndex(MyReference: Record MyReference): Integer
    begin
        exit(1);
    end;
}

query 50100 MyQuery
{
    elements
    {
        dataitem(Item; MyReference)
        {
            column(Description; Description) { }
        }
    }
}

table 50100 MyReference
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