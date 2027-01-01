codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecords: array[2] of Record MyTable;
    begin
        if MyRecords[1].FindSet() then
            repeat
                [|MyRecords[1].CalcFields(MyFlowField)|];
            until MyRecords[1].Next() = 0;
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
