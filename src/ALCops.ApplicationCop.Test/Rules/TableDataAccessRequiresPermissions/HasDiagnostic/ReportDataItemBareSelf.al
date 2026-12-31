report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                [|FindFirst();|]
                [|Insert();|]
                [|Modify();|]
                [|Delete();|]
            end;
        }
    }
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
