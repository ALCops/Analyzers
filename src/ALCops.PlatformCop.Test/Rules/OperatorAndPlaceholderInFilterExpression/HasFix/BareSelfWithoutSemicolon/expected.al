table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }

    procedure MyProcedure(MyValue: Text)
    begin
        if MyValue <> '' then
            SetFilter(MyField, StrSubstNo('*%1*', MyValue))
        else
            SetRange(MyField);
    end;
}