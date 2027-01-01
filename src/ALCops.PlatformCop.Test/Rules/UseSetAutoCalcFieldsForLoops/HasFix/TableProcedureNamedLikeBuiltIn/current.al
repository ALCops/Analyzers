codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.FindSet();
        MyRecord.FindFirst(1);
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

    procedure FindFirst(FromId: Integer)
    begin
        SetFilter(Id, '%1..', FromId);
    end;
}
