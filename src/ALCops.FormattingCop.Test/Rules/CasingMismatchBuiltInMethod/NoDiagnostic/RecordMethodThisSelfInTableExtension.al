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
        this.[|SetRange|](Name);
        if this.[|FindSet|]() then
            this.[|Modify|]();
        this.[|Modify|];
        if not this.[|FindFirst|]() then
            exit;
        if not this.[|FindLast|] then
            exit;
    end;
}
