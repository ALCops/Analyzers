page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;

    trigger OnOpenPage()
    begin
        [|Rec.Validate(MyField, 1)|];
        [|Rec.Insert(true)|];
    end;
}

table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; MyField; Integer) { }
    }
}
