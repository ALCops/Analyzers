codeunit 50000 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|FindFirst();|]
        [|Insert();|]
        [|Modify();|]
        [|Delete();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
