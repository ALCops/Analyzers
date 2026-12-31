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
            this.Rec.[|setrange|](Name);
            if this.Rec.[|findset|]() then
                this.Rec.[|modify|]();
            this.Rec.[|modify|];
            if not this.Rec.[|findfirst|]() then
                exit;
            if not this.Rec.[|findlast|] then
                exit;
        end;
    }
}
