tableextension 50001 MyTableExtension extends MyTable
{
    procedure DoSomething()
    begin
        [|this.FindFirst();|]
        [|this.Insert();|]
        [|this.Modify();|]
        [|this.Delete();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
