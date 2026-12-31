table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }
}


codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        FirstRecord: Record First;
        SecondRecord: Record Second;
    begin
        FirstRecord.[|Name|] := SecondRecord.Name;
    end;
}
