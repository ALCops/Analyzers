report 50100 MyReport
{
    dataset
    {
        dataitem(OuterItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                [|FindFirst|];
                if [|IsEmpty|] then
                    exit;
                [|Modify|];
            end;
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
