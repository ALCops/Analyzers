page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        if [|this.Rec.Count() = 1|] then;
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
