page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        if [|this.Rec.Count() = 0|] then;
    end;
}

table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
