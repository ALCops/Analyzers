tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }

    procedure MyProcedure()
    begin
        Rec.SetRange(MyField, [|'Standard'|]);
        Rec.SetStyle([|'Standard'|]);
        SetRange(MyField, [|'Standard'|]);
        SetStyle([|'Standard'|]);
        this.SetRange(MyField, [|'Standard'|]);
        this.SetStyle([|'Standard'|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure SetStyle(NewStyle: Text)
    begin
    end;
}
