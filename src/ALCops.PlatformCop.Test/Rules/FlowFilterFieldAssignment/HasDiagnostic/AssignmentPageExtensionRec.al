pageextension 50101 MyPageExtension extends MyPage
{
    procedure MyProcedure()
    begin
        Rec.[|"My Filter"|] := '1';
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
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
