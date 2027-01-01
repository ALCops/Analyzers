codeunit 50100 MyCodeunit
{
    procedure MyProcedure(Force: Boolean)
    var
        MyRecord: Record MyTable;
        Found: Boolean;
    begin
        MyRecord.FindSet();
        Found := Force ? MyRecord.FindLast() : false;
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
