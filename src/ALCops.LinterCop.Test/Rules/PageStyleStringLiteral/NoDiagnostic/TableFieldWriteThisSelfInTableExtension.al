tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }

    procedure MyProcedure()
    begin
        this.MyField := [|'Standard'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
