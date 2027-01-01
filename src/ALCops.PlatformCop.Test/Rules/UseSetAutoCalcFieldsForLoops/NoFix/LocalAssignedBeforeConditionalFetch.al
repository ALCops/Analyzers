codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var MyParameter: Record MyTable)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord := MyParameter;
        if MyRecord.Id = 0 then
            MyRecord.FindFirst();
        repeat
            [|MyRecord.CalcFields(MyFlowField)|];
        until MyRecord.Next() = 0;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; Id; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
            CalcFormula = count(MyTable);
        }
    }

    keys
    {
        key(PK; Id) { Clustered = true; }
    }
}
