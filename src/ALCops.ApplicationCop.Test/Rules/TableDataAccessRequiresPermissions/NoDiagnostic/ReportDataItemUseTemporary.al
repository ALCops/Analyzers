report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        [|dataitem(MyDataItem; MyTable)|]
        {
            UseTemporary = true;

            trigger OnAfterGetRecord()
            begin
                [|MyDataItem.FindFirst();|]
                [|MyDataItem.Insert();|]
                [|MyDataItem.Modify();|]
                [|MyDataItem.Delete();|]
                [|FindFirst();|]
                [|Insert();|]
                [|Modify();|]
                [|Delete();|]
                [|FindFirst;|]
                [|Insert;|]
                [|Modify;|]
                [|Delete;|]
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
