report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTableA)
        {
            trigger OnAfterGetRecord()
            var
                FromRec: Record MyTableB;
            begin
                [|MyDataItem.TransferFields(FromRec)|];
            end;
        }
    }
}

table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyFieldA; Integer) { }|]
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyFieldB; Integer) { }|]
    }
}
