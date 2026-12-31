report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTableB)
        {
            trigger OnAfterGetRecord()
            var
                ToRec: Record MyTableA;
            begin
                [|ToRec.TransferFields(MyDataItem)|];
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
