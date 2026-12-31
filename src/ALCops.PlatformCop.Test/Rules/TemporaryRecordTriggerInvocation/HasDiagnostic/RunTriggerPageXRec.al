page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;

    trigger OnOpenPage()
    begin
        [|xRec.Validate(MyField, 1)|];
        [|xRec.Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
