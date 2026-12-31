table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }

    procedure MyProcedure()
    var
        SecondRecord: Record Second;
    begin
        this.[|name|] := SecondRecord.name;
    end;
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }
}
