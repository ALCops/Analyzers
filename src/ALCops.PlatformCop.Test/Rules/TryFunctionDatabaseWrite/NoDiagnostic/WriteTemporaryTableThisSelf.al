table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; MyField; Integer) { }
    }

    [TryFunction]
    procedure TryWork()
    begin
        [|this.Insert()|];
        [|this.Modify|];
    end;
}
