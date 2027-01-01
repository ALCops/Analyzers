page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure(MyValue: Text)
    begin
        SetFilter(MyField, StrSubstNo('*%1*', MyValue));
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}