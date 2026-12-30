enum 50100 FirstKind
{
    value(0; Open) { }
}

enum 50101 SecondKind
{
    value(0; Open) { }
}

table 50100 First
{
    fields
    {
        field(1; Kind; Enum FirstKind) { }
        field(2; database; Integer) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; kind; Enum SecondKind) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(FirstRecord: Record First)
    var
        i: Integer;
    begin
        // The field reference is wrongly cased on purpose: it must not decide the casing of the keyword.
        i := [|Database|]::First;
        i := FirstRecord.Database;
    end;
}

report 50100 MyReport
{
    dataset
    {
        // The second column is wrongly cased on purpose: it must not decide the casing of the first one.
        dataitem(FirstItem; First)
        {
            column(FirstColumn; Format([|Kind|]::Open)) { }
        }
        dataitem(SecondItem; Second)
        {
            column(SecondColumn; Format(Kind::Open)) { }
        }
    }
}