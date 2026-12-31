table 50000 MyTable
{
    Caption = 'My Table';
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    begin
        [|this.Modify();|]
    end;
}
