codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(
            MyField,
            /* a */ (/* b */ StrSubstNo('*%1*' /* c */, /* e */
            MyValue)) /* d */ // f
        );
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}