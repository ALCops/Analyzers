codeunit 50000 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|Rec.FindFirst();|]
        [|Rec.Insert();|]
        [|Rec.Modify();|]
        [|Rec.Delete();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
