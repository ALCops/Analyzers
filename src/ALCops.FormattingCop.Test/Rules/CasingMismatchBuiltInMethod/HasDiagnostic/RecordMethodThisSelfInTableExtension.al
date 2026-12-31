table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }

    procedure SetValue(NewValue: Text[50])
    begin
    end;
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }

    procedure setvalue(NewValue: Text[50])
    begin
    end;
}

tableextension 50100 MyTableExtension extends First
{
    procedure MyProcedure()
    var
        SecondRecord: Record Second;
    begin
        this.[|setrange|](Name);
        if this.[|findset|]() then
            this.[|modify|]();
        this.[|modify|];
        if not this.[|findfirst|]() then
            exit;
        if not this.[|findlast|] then
            exit;
    end;
}
