table 50000 MyTable
{
    Caption = 'My Table';
    Permissions = tabledata MyTable = m;
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure DoSomething()
    begin
        this.Modify();
    end;
}
