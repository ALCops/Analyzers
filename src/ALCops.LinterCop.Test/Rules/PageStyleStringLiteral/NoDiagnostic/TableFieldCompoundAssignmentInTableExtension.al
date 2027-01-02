tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }

    procedure MyProcedure()
    begin
        Rec.MyField += [|'Standard'|];
        MyField += [|'Standard'|];
        this.MyField += [|'Standard'|];
        Rec.MyExtField += [|'Standard'|];
        MyExtField += [|'Standard'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
