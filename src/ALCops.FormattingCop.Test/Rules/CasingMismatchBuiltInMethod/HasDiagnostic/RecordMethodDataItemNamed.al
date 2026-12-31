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

    dataset
    {
        dataitem(FirstItem; First)
        {
            trigger OnAfterGetRecord()
            var
                SecondRecord: Record Second;
            begin
                FirstItem.[|setrange|](Name);
                if FirstItem.[|findset|]() then
                    FirstItem.[|modify|]();
                FirstItem.[|modify|];
                if not FirstItem.[|findfirst|]() then
                    exit;
                if not FirstItem.[|findlast|] then
                    exit;
            end;
        }
    }
}
