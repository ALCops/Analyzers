table 50100 MyTable
{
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
