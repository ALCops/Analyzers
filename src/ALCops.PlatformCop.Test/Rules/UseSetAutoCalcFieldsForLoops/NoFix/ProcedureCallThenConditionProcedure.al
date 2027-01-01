codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        FindRecords(MyTable);
        if CheckRecords(MyTable) then
            repeat
                [|MyTable.CalcFields(MyFlowField)|];
            until MyTable.Next() = 0;
    end;

    local procedure FindRecords(var MyTable: Record MyTable): Boolean
    begin
        exit(MyTable.FindSet());
    end;

    local procedure CheckRecords(var MyTable: Record MyTable): Boolean
    begin
        exit(MyTable.FindSet());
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
