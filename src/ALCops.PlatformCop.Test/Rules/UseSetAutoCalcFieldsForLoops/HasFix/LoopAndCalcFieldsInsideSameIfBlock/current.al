codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        Total: Integer;
    begin
#if not CLEAN25
        MyTable.SetRange(Id, 1);
        if MyTable.FindSet() then
            repeat
                Total += 1;
                [|MyTable.CalcFields(MyFlowField)|];
            until MyTable.Next() = 0;
#endif
        exit;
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
