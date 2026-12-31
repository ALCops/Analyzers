table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Insert|]('MyValue');
    end;

    procedure Insert(MyParameter: Text)
    begin
    end;
}
