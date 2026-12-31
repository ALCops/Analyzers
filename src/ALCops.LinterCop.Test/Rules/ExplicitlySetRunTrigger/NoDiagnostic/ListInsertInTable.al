table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    var
        MyList: List of [Integer];
    begin
        MyList.[|Insert|](1, 42);
    end;
}
