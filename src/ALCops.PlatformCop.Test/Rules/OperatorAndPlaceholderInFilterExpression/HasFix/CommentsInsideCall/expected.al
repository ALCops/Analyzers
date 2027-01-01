codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(/* a */ MyField /* b */, /* c */ StrSubstNo('*%1*' /* d */, /* e */ MyValue) /* f */) /* g */; // h
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}