table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure MyProcedure(MyValue: Text)
    begin
        this.SetFilter(MyField, StrSubstNo('*%1*', MyValue));
    end;
}