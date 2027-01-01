page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    var
        OtherRecord: Record OtherTable;
    begin
        Rec.[|"My Filter"|] := '1';
        [|"My Filter"|] := '1';
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Code[10]) { }
    }
}

table 50101 OtherTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; "My Filter"; Code[10])
        {
            FieldClass = FlowFilter;
        }
    }
}
