page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        this.Rec.[|"My Filter"|] := '1';
    end;
}

table 50100 MyTable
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
