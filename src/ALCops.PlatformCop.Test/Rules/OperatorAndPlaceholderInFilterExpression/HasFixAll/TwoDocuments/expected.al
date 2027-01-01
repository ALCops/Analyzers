codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(MyField, StrSubstNo('*%1*', MyValue));
        MyRecord.SetFilter(MyField, StrSubstNo('*%1*', MyValue));
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
/*EOD*/
codeunit 50101 MyOtherCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    var
        MyValue: Text;
    begin
        SetFilter(MyField, StrSubstNo('*%1*', MyValue));
    end;
}