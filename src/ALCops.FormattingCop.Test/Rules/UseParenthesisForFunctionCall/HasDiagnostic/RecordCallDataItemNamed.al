report 50100 MyReport
{
    dataset
    {
        dataitem(OuterItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                [|OuterItem.FindFirst|];
                if [|OuterItem.IsEmpty|] then
                    exit;
                [|OuterItem.Modify|];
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
