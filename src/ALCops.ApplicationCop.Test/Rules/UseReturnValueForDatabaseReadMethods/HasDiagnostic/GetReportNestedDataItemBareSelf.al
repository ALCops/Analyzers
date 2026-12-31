report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyOuterDataItem; MyOuterTable)
        {
            dataitem(MyDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|Get|]();
                    [|FindFirst|];
                end;
            }
        }
    }
}

table 50101 MyOuterTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
