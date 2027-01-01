report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTableB)
        {
            dataitem(MyNestedDataItem; MyTableC)
            {
                trigger OnAfterGetRecord()
                var
                    FromRec: Record MyTableA;
                begin
                    [|TransferFields(FromRec)|];
                end;
            }
        }
    }
}

table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyFieldA; Integer) { }
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyFieldB; Integer) { }
    }
}

table 50102 MyTableC
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyFieldA; Integer) { }
    }
}
