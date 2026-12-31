report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;
        SourceTableTemporary = true;

        trigger OnOpenPage()
        begin
            if [|Rec.Count() = 1|] then;
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
