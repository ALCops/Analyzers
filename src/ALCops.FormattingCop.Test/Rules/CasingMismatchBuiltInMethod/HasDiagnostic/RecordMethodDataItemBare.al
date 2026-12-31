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
                [|setrange|](Name);
                if [|findset|]() then
                    [|modify|]();
                [|modify|];
                if not [|findfirst|]() then
                    exit;
            end;
        }
    }
}
