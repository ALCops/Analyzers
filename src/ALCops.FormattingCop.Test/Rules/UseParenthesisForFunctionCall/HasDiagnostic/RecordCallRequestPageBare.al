report 50100 MyReport
{
    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|FindFirst|];
            if [|IsEmpty|] then
                exit;
            [|Modify|];
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
