report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            var
                MyRecord: Record MyTable;
            begin
                [|MyRecord.SetLoadFields(MyRecord.Description)|];
                MyRecord.FindFirst();
                MyRecord.Delete();
            end;
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
