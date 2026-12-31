report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                Message('Start');
                [|FieldError|]("No.");
            end;
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}
