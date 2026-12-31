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

tableextension 50100 MyTableExtension extends First
{
    procedure MyProcedure()
    var
        SecondRecord: Record Second;
    begin
        Rec.[|Name|] := SecondRecord.Name;
    end;
}
