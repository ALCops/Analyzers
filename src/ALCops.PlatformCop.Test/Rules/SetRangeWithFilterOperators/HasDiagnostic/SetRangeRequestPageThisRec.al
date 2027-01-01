report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|this.Rec.SetRange(MyField, '<>%1', 'test')|];
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
