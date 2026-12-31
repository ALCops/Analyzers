tableextension 50001 MyTableExtension extends MyTable
{
    procedure DoSomething()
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
