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

report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = First;

        trigger OnOpenPage()
        var
            SecondRecord: Record Second;
        begin
            Rec.[|SetRange|](Name);
            if Rec.[|FindSet|]() then
                Rec.[|Modify|]();
            Rec.[|Modify|];
            if not Rec.[|FindFirst|]() then
                exit;
            if not Rec.[|FindLast|] then
                exit;
        end;
    }
}
